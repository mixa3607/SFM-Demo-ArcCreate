using UnityEngine;

namespace ArcCreate.Utility.Extension
{
	/// <summary>Extension helpers that parse Unity colors from HTML hex strings and format them back to "#RRGGBBAA".</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public static class ColorExtension
	{
		/// <summary>Parses an HTML hex color, writing opaque black to the output when the string is invalid.</summary>
		public static bool ConvertHexToColor(this string hexString, out Color color)
		{
			bool parsed = ColorUtility.TryParseHtmlString(hexString, out var parsedColor);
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
	
		/// <summary>Formats the color as a "#RRGGBBAA" hex string.</summary>
		public static string ConvertToHexCode(this Color color)
		{
			string hex = ColorUtility.ToHtmlStringRGBA(color);
			return "#" + hex;
		}
	}
	
}