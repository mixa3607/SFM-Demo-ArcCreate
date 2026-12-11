using System;
using System.Text;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>A single keyframe of a KeyTextChannel, holding the text to display, its timing, and the transition easing toward it.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class TextKey
	{
		public int Timing { get; set; }
	
		public char[] Value { get; set; }
	
		/// <summary>Name of the easing curve; stored for serialization while Easing holds the resolved function.</summary>
		public string EasingString { get; set; }
	
		public Func<float, float, float, float> Easing { get; set; }
	
		public int TransitionFrom { get; set; }
	
		public int OverrideIndex { get; set; }
	
		/// <summary>Parses a comma-separated "timing,value,transitionFrom,easing" string produced by Serialize.</summary>
		public void Deserialize(string serialized)
		{
			int firstComma = serialized.IndexOf(',');
			int lastComma = serialized.LastIndexOf(',');
			int secondLastComma = serialized.LastIndexOf(',', lastComma - 1);
			string timingText = serialized.Substring(0, firstComma);
			string valueText = serialized.Substring(firstComma + 1, secondLastComma - firstComma - 1);
			string transitionText = serialized.Substring(secondLastComma + 1, lastComma - secondLastComma - 1);
			string easingText = serialized.Substring(lastComma + 1);
			Timing = (int)Math.Round((double)float.Parse(timingText));
			Value = valueText.ToCharArray();
			TransitionFrom = (int)Math.Round((double)float.Parse(transitionText));
			EasingString = easingText;
		}
	
		/// <summary>Formats this key as "timing,value,transitionFrom,easing" for scenecontrol save data.</summary>
		public object Serialize()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in Value)
			{
				stringBuilder.Append(c);
			}
			return string.Format("{0},{1},{2},{3}", Timing, stringBuilder, TransitionFrom, EasingString);
		}
	}
	
}