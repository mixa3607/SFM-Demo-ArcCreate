using System;
using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 1)]
[EmmyDoc("Channel whose string value is defined by keyframes")]
[MoonSharpUserData]
public class KeyStringChannel : StringChannel, IComparer<StringKey>
{
	private readonly List<StringKey> keys;

	private readonly CachedBinarySearch<StringKey, int> keySearch;

	public int KeyCount => keys.Count;

	public KeyStringChannel()
	{
		List<StringKey> list = new List<StringKey>();
		keySearch = new CachedBinarySearch<StringKey, int>(list, k => k.Timing, this);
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

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		keys.Clear();
		for (int i = 0; i < properties.Count; i++)
		{
			string str = properties[i] as string;
			StringKey key = new StringKey();
			int commaIndex = str.IndexOf(',');
			string timingText = str.Substring(0, commaIndex);
			string value = str.Substring(commaIndex + 1);
			float parsedTiming = float.Parse(timingText);
			key.Value = value;
			key.Timing = (int)Math.Round((double)parsedTiming);
			keys.Add(key);
		}
		keySearch.Sort();
	}
}
