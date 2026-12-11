using System;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>A single keyframe consumed by KeyChannel, holding a timing, value, and easing used for interpolation.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class Key
	{
		public int Timing { get; set; }
	
		public float Value { get; set; }
	
		/// <summary>Interpolation function taking (lower value, upper value, normalized time).</summary>
		public Func<float, float, float, float> Easing { get; set; }
	
		/// <summary>Easing name persisted in keyframe serialization, resolved back into Easing on deserialize.</summary>
		public string EasingString { get; set; }
	
		/// <summary>Tie-breaker ordering keys sharing the same timing; later-added keys win (1 beats 0).</summary>
		public int OverrideIndex { get; set; }
	
		public string Serialize()
		{
			return string.Format("{0},{1},{2}", Timing, Value, EasingString);
		}
	
		/// <summary>Parses a comma-separated "timing,value,easing" keyframe string; timing is rounded to the nearest millisecond.</summary>
		public void Deserialize(string serialized)
		{
			string[] tokens = serialized.Split(',');
			Timing = (int)Math.Round((double)float.Parse(tokens[0]));
			Value = float.Parse(tokens[1]);
			EasingString = tokens[2];
		}
	}
	
}