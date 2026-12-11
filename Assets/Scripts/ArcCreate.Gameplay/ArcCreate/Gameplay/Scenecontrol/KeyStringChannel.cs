using System;
using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 1)]
	[EmmyDoc("Channel whose string value is defined by keyframes")]
	[MoonSharpUserData]
	public class KeyStringChannel : StringChannel, IComparer<StringKey>
	{
		/// <summary>Keyframes sorted by timing; later keys share the same timing with increasing override index.</summary>
		private readonly List<StringKey> keys;
	
		/// <summary>Binary-search cache over the keyframe list, ordered by timing then override index.</summary>
		private readonly CachedBinarySearch<StringKey, int> keySearch;
	
		public int KeyCount => keys.Count;
	
		public KeyStringChannel()
		{
			List<StringKey> keyList = new List<StringKey>();
			keySearch = new CachedBinarySearch<StringKey, int>(keyList, k => k.Timing, this);
			keys = keySearch.List;
		}
	
		public override string ValueAt(int timing)
		{
			if (keys.Count == 0)
			{
				return "";
			}
	
			int index;
			if (keys.Count == 1)
			{
				index = 0;
			}
			else if (timing <= keys[0].Timing)
			{
				index = 0;
			}
			else if (timing >= keys[keys.Count - 1].Timing)
			{
				index = keys.Count - 1;
			}
			else
			{
				index = keySearch.Search(timing);
			}
	
			return keys[index].Value;
		}
	
		/// <summary>Inserts a keyframe, tagging it with OverrideIndex 1 when it replaces an existing key at the same timing.</summary>
		[EmmyDoc("Add a keyframe to this channel")]
		public KeyStringChannel AddKey(int timing, string value)
		{
			bool hasKeyAtTiming = false;
			if (keys.Count > 0)
			{
				int index = keySearch.Search(timing);
				hasKeyAtTiming = keys[index].Timing == timing;
			}
	
			StringKey key = new StringKey
			{
				Timing = timing,
				Value = value,
				OverrideIndex = hasKeyAtTiming ? 1 : 0,
			};
			keys.Add(key);
			CachedBisect<StringKey, int> bisect = (object)keySearch as CachedBisect<StringKey, int>;
			if (bisect != null)
			{
				bisect.Sort();
			}
			else
			{
				keySearch.Sort();
			}
			return this;
		}
	
		[EmmyDoc("Remove the first key that has matching timing value")]
		public KeyStringChannel RemoveKeyAtTiming(int timing)
		{
			int index = keySearch.Search(timing);
			if (keys[index].Timing == timing)
			{
				keys.RemoveAt(index);
			}
			keySearch.Sort();
			return this;
		}
	
		[MoonSharpHidden]
		public int Compare(StringKey x, StringKey y)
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
			foreach (StringKey key in keys)
			{
				result.Add(string.Format("{0},{1}", key.Timing, key.Value));
			}
			return result;
		}
	
		/// <summary>Parses each "timing,value" entry, rounding timing to the nearest integer keyframe time.</summary>
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			keys.Clear();
			for (int i = 0; i < properties.Count; i++)
			{
				string serializedKey = properties[i] as string;
				StringKey key = new StringKey();
				int commaIndex = serializedKey.IndexOf(',');
				string timingText = serializedKey.Substring(0, commaIndex);
				string value = serializedKey.Substring(commaIndex + 1);
				float parsedTiming = float.Parse(timingText);
				key.Value = value;
				key.Timing = (int)Math.Round((double)parsedTiming);
				keys.Add(key);
			}
			keySearch.Sort();
		}
	}
	
}