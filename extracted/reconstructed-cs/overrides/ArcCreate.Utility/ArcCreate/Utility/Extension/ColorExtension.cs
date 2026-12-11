using UnityEngine;

namespace ArcCreate.Utility.Extension;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public static class ColorExtension
{
	public static bool ConvertHexToColor(this string str, out Color color)
	{
		bool parsed = ColorUtility.TryParseHtmlString(str, out var parsedColor);
		if (!parsed)
		{
			color.r = 0f;
			color.g = 0f;
			color.b = 0f;
			color.a = 1f;
			return parsed;
		}
		color = parsedColor;
		return true;
	}

	public static string ConvertToHexCode(this Color color)
	{
		string hex = ColorUtility.ToHtmlStringRGBA(color);
		return "#" + hex;
	}
}
