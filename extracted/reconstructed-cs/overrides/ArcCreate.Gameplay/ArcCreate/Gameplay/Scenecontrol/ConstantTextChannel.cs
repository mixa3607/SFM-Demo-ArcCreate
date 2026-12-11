using System.Collections.Generic;
using System.Text;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[EmmyDoc("Channel whose text value is unchanged")]
[MoonSharpUserData]
public class ConstantTextChannel : TextChannel
{
	private char[] charArray;

	private bool readOnce;

	public override int MaxLength
	{
		get
		{
			return charArray.Length;
		}
	}

	public ConstantTextChannel()
	{
	}

	public ConstantTextChannel(string str)
	{
		charArray = ((str == null) ? new char[0] : str.ToCharArray());
	}

	[MoonSharpUserDataMetamethod("__concat")]
	public static ConcatTextChannel Concat(ConstantTextChannel a, TextChannel b)
	{
		return new ConcatTextChannel(a, b);
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		charArray = ((string)properties[0]).ToCharArray();
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < charArray.Length; i++)
		{
			stringBuilder.Append(charArray[i]);
		}

		List<object> result = new List<object>();
		result.Add(stringBuilder.ToString());
		return result;
	}

	public override char[] ValueAt(int timing, out int length, out bool hasChanged)
	{
		hasChanged = !readOnce;
		char[] array = charArray;
		readOnce = true;
		length = array.Length;
		return charArray;
	}
}
