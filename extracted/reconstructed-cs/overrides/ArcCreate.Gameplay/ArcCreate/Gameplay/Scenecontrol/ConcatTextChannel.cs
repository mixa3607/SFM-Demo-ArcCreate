using System;
using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[EmmyDoc("Text channel that's combined from multiple other text channel")]
[MoonSharpUserData]
public class ConcatTextChannel : TextChannel
{
	private List<TextChannel> components;

	private char[] charArray;

	public override int MaxLength => charArray.Length;

	public ConcatTextChannel()
	{
		charArray = new char[0];
	}

	public ConcatTextChannel(TextChannel a, TextChannel b)
	{
		charArray = new char[0];
		components = new List<TextChannel> { a, b };
		EnsureArraySize();
	}

	[MoonSharpUserDataMetamethod("__concat")]
	public static ConcatTextChannel Concat(ConcatTextChannel concat, TextChannel channel)
	{
		concat.components.Add(channel);
		concat.EnsureArraySize();
		return concat;
	}

	[MoonSharpUserDataMetamethod("__concat")]
	public static ConcatTextChannel Concat(TextChannel channel, ConcatTextChannel concat)
	{
		concat.components.Add(channel);
		concat.EnsureArraySize();
		return concat;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		components = new List<TextChannel>();
		foreach (object property in properties)
		{
			components.Add(deserialization.GetUnitFromId<TextChannel>(property));
		}

		EnsureArraySize();
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		foreach (TextChannel component in components)
		{
			list.Add(serialization.AddUnitAndGetId(component));
		}

		return list;
	}

	public override char[] ValueAt(int timing, out int length, out bool hasChanged)
	{
		length = 0;
		EnsureArraySize();
		hasChanged = false;
		for (int i = 0; i < components.Count; i++)
		{
			char[] sourceArray = components[i].ValueAt(timing, out int componentLength, out bool componentHasChanged);
			Array.Copy(sourceArray, 0, charArray, length, componentLength);
			length += componentLength;
			hasChanged |= componentHasChanged;
		}

		return charArray;
	}

	private void EnsureArraySize()
	{
		int totalLength = 0;
		foreach (TextChannel component in components)
		{
			totalLength += component.MaxLength;
		}

		if (charArray != null)
		{
			if (totalLength > charArray.Length)
			{
				Array.Resize(ref charArray, totalLength);
			}
		}
		else
		{
			charArray = new char[totalLength];
		}
	}
}
