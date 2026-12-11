using System.Collections.Generic;
using System.Text;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Channel whose text value is unchanged")]
	[MoonSharpUserData]
	public class ConstantTextChannel : TextChannel
	{
		private char[] charArray;
	
		/// <summary>Set after the first ValueAt call so `hasChanged` reports true only once, matching the constant text never mutating.</summary>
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
	
		public ConstantTextChannel(string text)
		{
			charArray = ((text == null) ? new char[0] : text.ToCharArray());
		}
	
		[MoonSharpUserDataMetamethod("__concat")]
		public static ConcatTextChannel Concat(ConstantTextChannel constant, TextChannel other)
		{
			return new ConcatTextChannel(constant, other);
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
	
		/// <summary>Returns the fixed text for any timing, marking it changed only on the first query.</summary>
		public override char[] ValueAt(int timing, out int length, out bool hasChanged)
		{
			hasChanged = !readOnce;
			char[] currentText = charArray;
			readOnce = true;
			length = currentText.Length;
			return charArray;
		}
	}
	
}