using System;
using System.Collections.Generic;
using ArcCreate.Utility;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	[MoonSharpUserData]
	[EmmyDoc("Channel whose text value is defined by interpolating between keyframes")]
	public class KeyTextChannel : TextChannel, IComparer<TextKey>
	{
		private readonly List<TextKey> keys;
	
		private readonly CachedBinarySearch<TextKey, int> keySearch;
	
		private Func<float, float, float, float> defaultEasing;
	
		private string defaultEasingString;
	
		/// <summary>When true, a newly added key only blends the characters that differ from the previous key's value.</summary>
		private bool transitionFromFirstDifference = true;
	
		private char[] charArray;
	
		private int prevIndex = int.MinValue;
	
		/// <summary>Blend amount produced by the last ValueAt call, used to report whether the rendered text actually changed.</summary>
		private int prevStringBlend;
	
		private bool readOnce;
	
		public int KeyCount => keys.Count;
	
		public override int MaxLength => charArray?.Length ?? 0;
	
		public KeyTextChannel()
		{
			keySearch = new CachedBinarySearch<TextKey, int>(new List<TextKey>(), (TextKey k) => k.Timing, this);
			keys = keySearch.List;
		}
	
		/// <summary>Lua `..` metamethod that wraps this key channel and another text channel into a single concatenated channel.</summary>
		[MoonSharpUserDataMetamethod("__concat")]
		public static ConcatTextChannel Concat(KeyTextChannel keyChannel, TextChannel otherChannel)
		{
			return new ConcatTextChannel(keyChannel, otherChannel);
		}
	
		[EmmyDoc("Sets the default easing to assign to keyframe for any subsequent keys added to this channel that does not have any easing defined")]
		public KeyTextChannel SetDefaultEasing([EmmyChoice(new string[]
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
	
		[EmmyDoc("Sets subsequently added key to transition from the beginning of the text")]
		public KeyTextChannel TransitionFromStart()
		{
			transitionFromFirstDifference = false;
			return this;
		}
	
		[EmmyDoc("Sets subsequently added key to transition from first difference to the previous key's content")]
		public KeyTextChannel TransitionFromFirstDifference()
		{
			transitionFromFirstDifference = true;
			return this;
		}
	
		public override char[] ValueAt(int timing, out int length, out bool hasChanged)
		{
			if (keys.Count == 0)
			{
				length = 0;
				hasChanged = !readOnce;
				readOnce = true;
				return charArray;
			}
	
			if (keys.Count != 1)
			{
				TextKey firstKey = keys[0];
				if (timing > firstKey.Timing)
				{
					TextKey lastKey = keys[keys.Count - 1];
					if (timing < lastKey.Timing)
					{
						int index = keySearch.Search(timing);
						TextKey prevKey = keys[index];
						TextKey nextKey = keys[index + 1];
						if (prevKey.Timing != nextKey.Timing)
						{
							int blend = (int)Math.Round(prevKey.Easing(
								prevKey.Value.Length - nextKey.TransitionFrom,
								nextKey.TransitionFrom - nextKey.Value.Length,
								(float)(timing - prevKey.Timing) / (nextKey.Timing - prevKey.Timing)));
							Array.Copy(prevKey.Value, 0, charArray, 0, nextKey.TransitionFrom);
							if (blend > 0)
							{
								Array.Copy(prevKey.Value, nextKey.TransitionFrom, charArray, nextKey.TransitionFrom, blend);
								length = nextKey.TransitionFrom + blend;
							}
							else
							{
								Array.Copy(nextKey.Value, nextKey.TransitionFrom, charArray, nextKey.TransitionFrom, -blend);
								length = nextKey.TransitionFrom - blend;
							}
							hasChanged = blend == prevStringBlend && index == prevIndex;
							prevIndex = index;
							prevStringBlend = blend;
							return charArray;
						}
	
						TextKey overriddenKey = (prevKey.OverrideIndex > nextKey.OverrideIndex) ? prevKey : nextKey;
						length = overriddenKey.Value.Length;
						hasChanged = prevIndex == keys.Count - 1 && prevStringBlend == 0;
						prevIndex = keys.Count - 1;
						prevStringBlend = 0;
						return overriddenKey.Value;
					}
	
					TextKey finalKey = keys[keys.Count - 1];
					length = finalKey.Value.Length;
					hasChanged = prevIndex == keys.Count - 1 && prevStringBlend == 0;
					prevIndex = keys.Count - 1;
					prevStringBlend = 0;
					return finalKey.Value;
				}
			}
	
			TextKey key = keys[0];
			length = key.Value.Length;
			hasChanged = prevIndex == 0 && prevStringBlend == 0;
			prevIndex = 0;
			prevStringBlend = 0;
			return key.Value;
		}
	
		[EmmyDoc("Add a keyframe to this channel")]
		public KeyTextChannel AddKey(int timing, string value, [EmmyChoice(new string[]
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
			Func<float, float, float, float> easingFunc;
			string easingString;
			if (easing != null)
			{
				easingFunc = Easing.FromString(easing);
				easingString = easing;
			}
			else
			{
				easingFunc = defaultEasing ?? Easing.Linear;
				easingString = defaultEasingString ?? "s";
			}
	
			bool isOverride = false;
			if (keys.Count > 0)
			{
				int existingIndex = keySearch.Search(timing);
				isOverride = keys[existingIndex].Timing == timing;
			}
	
			int transitionFrom = 0;
			if (transitionFromFirstDifference && keys.Count > 0)
			{
				char[] prevValue = keys[keys.Count - 1].Value;
				while (transitionFrom < value.Length && transitionFrom < prevValue.Length)
				{
					if (value[transitionFrom] != prevValue[transitionFrom])
					{
						break;
					}
	
					transitionFrom++;
				}
			}
	
			TextKey key = new TextKey();
			key.Timing = timing;
			key.Value = value?.ToCharArray() ?? new char[0];
			key.EasingString = easingString;
			key.Easing = easingFunc;
			key.OverrideIndex = (isOverride ? 1 : 0);
			key.TransitionFrom = transitionFrom;
			keys.Add(key);
			// The native AddKey sorts through the shared CachedBisect<T, R>.Sort implementation.
			CachedBisect<TextKey, int> unusedSortProbe = null;
			unusedSortProbe?.Sort();
			keySearch.Sort();
			EnsureArraySize(value?.Length ?? 0);
			return this;
		}
	
		[EmmyDoc("Remove the first key that has matching timing value")]
		public KeyTextChannel RemoveKeyAtTiming(int timing)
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
		public int Compare(TextKey x, TextKey y)
		{
			if (x.Timing != y.Timing)
			{
				return x.Timing.CompareTo(y.Timing);
			}
	
			return x.OverrideIndex.CompareTo(y.OverrideIndex);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> serializedKeys = new List<object>(keys.Count);
			foreach (TextKey key in keys)
			{
				serializedKeys.Add(key.Serialize());
			}
	
			return serializedKeys;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			keys.Clear();
			for (int i = 0; i < properties.Count; i++)
			{
				string serializedKey = properties[i] as string;
				TextKey key = new TextKey();
				key.Deserialize(serializedKey);
				key.Easing = Easing.FromString(key.EasingString);
				keys.Add(key);
				EnsureArraySize(key.Value?.Length ?? 0);
			}
	
			keySearch.Sort();
		}
	
		private void EnsureArraySize(int length)
		{
			if (charArray != null)
			{
				if (length > charArray.Length)
				{
					Array.Resize(ref charArray, length);
				}
			}
			else
			{
				charArray = new char[length];
			}
		}
	}
	
}