using System;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>A single string keyframe pairing a timing with a value, ordered by KeyStringChannel via Timing then OverrideIndex.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class StringKey
	{
		public int Timing { get; set; }
	
		public string Value { get; set; }
	
		/// <summary>Tie-breaker for keys sharing the same timing; a key added at an existing timing gets a higher index so it sorts after and overrides it.</summary>
		public int OverrideIndex { get; set; }
	
		/// <summary>Parses a "timing,value" pair from a scenecontrol property string, rounding the timing to the nearest integer.</summary>
		public void Deserialize(string serialized)
		{
			int commaIndex = serialized.IndexOf(',');
			string timingText = serialized.Substring(0, commaIndex);
			int startIndex = commaIndex + 1;
			string value = serialized.Substring(startIndex);
			float parsedTiming = float.Parse(timingText);
			double timingAsDouble = parsedTiming;
			double roundedTiming = Math.Round(timingAsDouble);
			int timing = (int)roundedTiming;
			Value = value;
			Timing = timing;
		}
	
		public object Serialize()
		{
			return string.Format("{0},{1}", Timing, Value);
		}
	}
	
}