using System;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class Key
{
	public int Timing { get; set; }

	public float Value { get; set; }

	public Func<float, float, float, float> Easing { get; set; }

	public string EasingString { get; set; }

	public int OverrideIndex { get; set; }

	public string Serialize()
	{
		return string.Format("{0},{1},{2}", Timing, Value, EasingString);
	}

	public void Deserialize(string str)
	{
		string[] tokens = str.Split(',');
		Timing = (int)Math.Round((double)float.Parse(tokens[0]));
		Value = float.Parse(tokens[1]);
		EasingString = tokens[2];
	}
}
