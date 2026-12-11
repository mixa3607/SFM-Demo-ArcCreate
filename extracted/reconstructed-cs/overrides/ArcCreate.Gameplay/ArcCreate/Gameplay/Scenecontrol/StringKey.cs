using System;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class StringKey
{
	public int Timing { get; set; }

	public string Value { get; set; }

	public int OverrideIndex { get; set; }

	public void Deserialize(string str)
	{
		int num = str.IndexOf(',');
		string s = str.Substring(0, num);
		int startIndex = num + 1;
		string text = str.Substring(startIndex);
		float num2 = float.Parse(s);
		double a = num2;
		double num3 = Math.Round(a);
		int num4 = (int)num3;
		Value = text;
		Timing = num4;
	}

	public object Serialize()
	{
		return string.Format("{0},{1}", Timing, Value);
	}
}
