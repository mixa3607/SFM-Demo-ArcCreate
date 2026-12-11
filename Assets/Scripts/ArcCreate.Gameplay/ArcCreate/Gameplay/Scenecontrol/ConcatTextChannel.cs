using System;
using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Text channel whose value is the ordered concatenation of its child TextChannel values; Lua `..` on channels builds one via the Concat metamethod overloads.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Text channel that's combined from multiple other text channel")]
	[MoonSharpUserData]
	public class ConcatTextChannel : TextChannel
	{
		/// <summary>Child channels concatenated in order; serialized as referenced unit ids so scenecontrol save data can relink them.</summary>
		private List<TextChannel> components;
	
		/// <summary>Reused scratch buffer sized by EnsureArraySize to hold the concatenated output.</summary>
		private char[] charArray;
	
		public override int MaxLength => charArray.Length;
	
		public ConcatTextChannel()
		{
			charArray = new char[0];
		}
	
		public ConcatTextChannel(TextChannel firstChannel, TextChannel secondChannel)
		{
			charArray = new char[0];
			components = new List<TextChannel> { firstChannel, secondChannel };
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
			List<object> serializedComponentIds = new List<object>();
			foreach (TextChannel component in components)
			{
				serializedComponentIds.Add(serialization.AddUnitAndGetId(component));
			}
	
			return serializedComponentIds;
		}
	
		/// <summary>Copies each child's value into the shared buffer, reporting the combined length and whether any child changed.</summary>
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
	
}