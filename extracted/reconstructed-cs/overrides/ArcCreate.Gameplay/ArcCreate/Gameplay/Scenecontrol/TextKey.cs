using System;
using System.Text;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class TextKey
{
	public int Timing { get; set; }

	public char[] Value { get; set; }

	public string EasingString { get; set; }

	public Func<float, float, float, float> Easing { get; set; }

	public int TransitionFrom { get; set; }

	public int OverrideIndex { get; set; }

	public void Deserialize(string str)
	{
		int num = str.IndexOf(',');
		int num2 = str.LastIndexOf(',');
		int num3 = str.LastIndexOf(',', num2 - 1);
		string s = str.Substring(0, num);
		string text = str.Substring(num + 1, num3 - num - 1);
		string s2 = str.Substring(num3 + 1, num2 - num3 - 1);
		string text2 = str.Substring(num2 + 1);
		Timing = (int)Math.Round((double)float.Parse(s));
		Value = text.ToCharArray();
		TransitionFrom = (int)Math.Round((double)float.Parse(s2));
		EasingString = text2;
	}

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
