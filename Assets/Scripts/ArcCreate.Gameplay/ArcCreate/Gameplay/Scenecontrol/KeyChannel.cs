using System;
using System.Collections.Generic;
using ArcCreate.Utility;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Piecewise value channel that interpolates between time-sorted keys, serialized as "timing,value,easing" strings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Channel whose value is defined by interpolating between keyframes")]
	[MoonSharpUserData]
	public class KeyChannel : ValueChannel, IComparer<Key>
	{
		/// <summary>Sorted key timeline cache used for binary-search lookups by timing.</summary>
		private readonly CachedBinarySearch<Key, int> keySearch;
	
		/// <summary>Easing assigned to newly added keys that specify none; falls back to Easing.Linear.</summary>
		private Func<float, float, float, float> defaultEasing;
	
		private readonly List<Key> keys;
	
		private string defaultEasingString;
	
		public int KeyCount
		{
			get
			{
				return keys.Count;
			}
		}
	
		public KeyChannel()
		{
			keySearch = new CachedBinarySearch<Key, int>(new List<Key>(), k => k.Timing, this);
			keys = keySearch.List;
		}
	
		[EmmyDoc("Sets the default easing to assign to keyframe for any subsequent keys added to this channel that does not have any easing defined")]
		public KeyChannel SetDefaultEasing([EmmyChoice(new string[]
		{
			"linear", "l", "inconstant", "inconst", "cnsti", "outconstant", "outconst", "cnsto", "inoutconstant", "inoutconst",
			"cnstb", "insine", "si", "outsine", "so", "inoutsine", "b", "inquadratic", "inquad", "2i",
			"outquadratic", "outquad", "2o", "inoutquadratic", "inoutquad", "2b", "incubic", "3i", "outcubic", "outcube",
			"3o", "inoutcubic", "inoutcube", "3b", "inquartic", "inquart", "4i", "outquartic", "outquart", "4o",
			"inoutquartic", "inoutquart", "4b", "inquintic", "inquint", "5i", "outquintic", "outquint", "5o", "inoutquintic",
			"inoutquint", "5b", "inexponential", "inexpo", "exi", "outexponential", "outexpo", "exo", "inoutexponential", "inoutexpo",
			"exb", "incircle", "incirc", "ci", "outcircle", "outcirc", "co", "inoutcircle", "inoutcirc", "cb",
			"inback", "bki", "outback", "bko", "inoutback", "bkb", "inelastic", "eli", "outelastic", "elo",
			"inoutelastic", "elb", "inbounce", "bni", "outbounce", "bno", "inoutbounce", "bnb"
		})] string easing)
		{
			defaultEasing = Easing.FromString(easing);
			defaultEasingString = easing;
			return this;
		}
	
		public override float ValueAt(int timing)
		{
			if (keys.Count == 0)
			{
				return 0f;
			}
	
			if (keys.Count == 1)
			{
				return keys[0].Value;
			}
	
			Key first = keys[0];
			if (timing <= first.Timing)
			{
				return keys[0].Value;
			}
	
			Key last = keys[keys.Count - 1];
			if (timing >= last.Timing)
			{
				return keys[keys.Count - 1].Value;
			}
	
			int index = keySearch.Search(timing);
			Key lower = keys[index];
			Key upper = keys[index + 1];
			if (lower.Timing != upper.Timing)
			{
				float x = (timing - lower.Timing) / (float)(upper.Timing - lower.Timing);
				return lower.Easing(lower.Value, upper.Value, x);
			}
	
			if (lower.OverrideIndex > upper.OverrideIndex)
			{
				return lower.Value;
			}
	
			return upper.Value;
		}
	
		[EmmyDoc("Add a keyframe to this channel")]
		public KeyChannel AddKey(int timing, float value, [EmmyChoice(new string[]
		{
			"linear", "l", "inconstant", "inconst", "cnsti", "outconstant", "outconst", "cnsto", "inoutconstant", "inoutconst",
			"cnstb", "insine", "si", "outsine", "so", "inoutsine", "b", "inquadratic", "inquad", "2i",
			"outquadratic", "outquad", "2o", "inoutquadratic", "inoutquad", "2b", "incubic", "3i", "outcubic", "outcube",
			"3o", "inoutcubic", "inoutcube", "3b", "inquartic", "inquart", "4i", "outquartic", "outquart", "4o",
			"inoutquartic", "inoutquart", "4b", "inquintic", "inquint", "5i", "outquintic", "outquint", "5o", "inoutquintic",
			"inoutquint", "5b", "inexponential", "inexpo", "exi", "outexponential", "outexpo", "exo", "inoutexponential", "inoutexpo",
			"exb", "incircle", "incirc", "ci", "outcircle", "outcirc", "co", "inoutcircle", "inoutcirc", "cb",
			"inback", "bki", "outback", "bko", "inoutback", "bkb", "inelastic", "eli", "outelastic", "elo",
			"inoutelastic", "elb", "inbounce", "bni", "outbounce", "bno", "inoutbounce", "bnb"
		})] string easing = null)
		{
			Func<float, float, float, float> keyEasing;
			string keyEasingString;
			keySearch.Sort();
			if (easing != null)
			{
				keyEasing = Easing.FromString(easing);
				keyEasingString = easing;
			}
			else
			{
				keyEasing = defaultEasing ?? Easing.Linear;
				keyEasingString = defaultEasingString ?? "s";
			}
	
			bool overrides = false;
			if (keys.Count > 0)
			{
				int index = keySearch.Search(timing);
				Key existing = keys[index];
				overrides = existing.Timing == timing;
			}
	
			Key key = new Key();
			key.Value = value;
			key.Timing = timing;
			key.Easing = keyEasing;
			key.EasingString = keyEasingString;
			key.OverrideIndex = (overrides ? 1 : 0);
			keys.Add(key);
			CachedBisect<Key, int> bisect = new CachedBisect<Key, int>(keys, k => k.Timing, this);
			bisect.Sort();
			keySearch.Sort();
			return this;
		}
	
		[EmmyDoc("Remove all keys that has matching timing value")]
		public KeyChannel RemoveKeyAtTiming(int timing)
		{
			int index = keySearch.Search(timing);
			Key key = keys[index];
			if (key.Timing == timing)
			{
				keys.RemoveAt(index);
			}
	
			keySearch.Search(timing);
			return this;
		}
	
		[MoonSharpHidden]
		public int Compare(Key x, Key y)
		{
			if (x.Timing != y.Timing)
			{
				return x.Timing.CompareTo(y.Timing);
			}
	
			return x.OverrideIndex.CompareTo(y.OverrideIndex);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> result = new List<object>(keys.Count);
			foreach (Key key in keys)
			{
				result.Add(string.Format("{0},{1},{2}", key.Timing, key.Value, key.EasingString));
			}
	
			return result;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			keys.Clear();
			for (int i = 0; i < properties.Count; i++)
			{
				string serializedKey = properties[i] as string;
				Key key = new Key();
				string[] keyTokens = serializedKey.Split(',');
				key.Timing = (int)Math.Round(float.Parse(keyTokens[0]));
				key.Value = float.Parse(keyTokens[1]);
				key.EasingString = keyTokens[2];
				key.Easing = Easing.FromString(keyTokens[2]);
				keys.Add(key);
			}
	
			keySearch.Sort();
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}