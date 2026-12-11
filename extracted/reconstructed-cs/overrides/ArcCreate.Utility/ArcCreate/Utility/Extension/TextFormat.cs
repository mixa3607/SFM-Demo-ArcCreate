using System;

namespace ArcCreate.Utility.Extension;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public static class TextFormat
{
	public static string FormatPlayCount(int count)
	{
		return OrdinalNumber(count) + " PLAY";
	}

	public static string FormatRetryCount(int count)
	{
		return OrdinalNumber(count) + " TRY";
	}

	public static string OrdinalNumber(int number)
	{
		int value = Math.Max(number, 1);
		string suffix = "TH";
		if ((uint)(value - 10) > 9u)
		{
			switch (value % 10)
			{
			case 1:
				suffix = "ST";
				break;
			case 2:
				suffix = "ND";
				break;
			case 3:
				suffix = "RD";
				break;
			}
		}
		return string.Format("{0}{1}", value, suffix);
	}
}
