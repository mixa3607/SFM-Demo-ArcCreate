using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua
{
	/// <summary>Static color-conversion helpers exposed to Lua, bridging RGBA/HSVA structs and #RRGGBBAA hex strings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[MoonSharpUserData]
	[EmmySingleton]
	[EmmyDoc("Utility class for converting between types")]
	public class Convert
	{
		[EmmyAlias("RGBAToHex")]
		public static string RGBAToHex(float r, float g, float b, float a)
		{
			int channelValue = 0;
			float redScaled = r * 255f;
			int redByte = (int)redScaled;
			channelValue = redByte;
			string redHex = channelValue.ToString("X2");
			float greenScaled = g * 255f;
			int greenByte = (int)greenScaled;
			channelValue = greenByte;
			string greenHex = channelValue.ToString("X2");
			float blueScaled = b * 255f;
			int blueByte = (int)blueScaled;
			channelValue = blueByte;
			string blueHex = channelValue.ToString("X2");
			float alphaScaled = a * 255f;
			int alphaByte = (int)alphaScaled;
			channelValue = alphaByte;
			string alphaHex = channelValue.ToString("X2");
			return "#" + redHex + greenHex + blueHex + alphaHex;
		}
	
		[EmmyAlias("RGBAToHex")]
		public static string RGBAToHex(RGBA rgba)
		{
			int channelValue = 0;
			float r = rgba.R;
			float redScaled = r * 255f;
			int redByte = (int)redScaled;
			channelValue = redByte;
			string redHex = channelValue.ToString("X2");
			float g = rgba.G;
			float greenScaled = g * 255f;
			int greenByte = (int)greenScaled;
			channelValue = greenByte;
			string greenHex = channelValue.ToString("X2");
			float b = rgba.B;
			float blueScaled = b * 255f;
			int blueByte = (int)blueScaled;
			channelValue = blueByte;
			string blueHex = channelValue.ToString("X2");
			float a = rgba.A;
			float alphaScaled = a * 255f;
			int alphaByte = (int)alphaScaled;
			channelValue = alphaByte;
			string alphaHex = channelValue.ToString("X2");
			return "#" + redHex + greenHex + blueHex + alphaHex;
		}
	
		/// <summary>Converts HSVA (hue in degrees) to a hex string using Unity's HDR HSV-to-RGB conversion.</summary>
		[EmmyAlias("HSVAToHex")]
		public static string HSVAToHex(HSVA hsva)
		{
			float normalizedHue = hsva.H / 360f;
			Color color = Color.HSVToRGB(normalizedHue, hsva.S, hsva.V, hdr: true);
			float r = color.r;
			float g = color.g;
			float b = color.b;
			int channelValue = 0;
			float redUnit = r * 255f;
			float redByte = redUnit * 255f;
			int redChannel = (int)redByte;
			channelValue = redChannel;
			string redHex = channelValue.ToString("X2");
			float greenUnit = g * 255f;
			float greenByte = greenUnit * 255f;
			int greenChannel = (int)greenByte;
			channelValue = greenChannel;
			string greenHex = channelValue.ToString("X2");
			float blueUnit = b * 255f;
			float blueByte = blueUnit * 255f;
			int blueChannel = (int)blueByte;
			channelValue = blueChannel;
			string blueHex = channelValue.ToString("X2");
			float a = hsva.A;
			float alphaUnit = a * 255f;
			float alphaByte = alphaUnit * 255f;
			int alphaChannel = (int)alphaByte;
			channelValue = alphaChannel;
			string alphaHex = channelValue.ToString("X2");
			return "#" + redHex + greenHex + blueHex + alphaHex;
		}
	
		[EmmyAlias("HexToRGBA")]
		public static RGBA HexToRGBA(string hex)
		{
			if (ColorUtility.TryParseHtmlString(hex, out var color))
			{
				RGBA result = default;
				result.R = color.r * 255f;
				result.G = color.g * 255f;
				result.B = color.b * 255f;
				result.A = color.a * 255f;
				return result;
			}
			return default;
		}
	
		/// <summary>Parses a Unity hex string, returning a fully transparent black HSVA when parsing fails.</summary>
		[EmmyAlias("HexToHSVA")]
		public static HSVA HexToHSVA(string hex)
		{
			float r;
			float g;
			float b;
			float a;
			if (ColorUtility.TryParseHtmlString(hex, out var color))
			{
				r = color.r * 255f;
				g = color.g * 255f;
				b = color.b * 255f;
				a = color.a * 255f;
			}
			else
			{
				r = 0f;
				g = 0f;
				b = 0f;
				a = 0f;
			}
			Color.RGBToHSV(new Color
			{
				r = r / 255f,
				g = g / 255f,
				b = b / 255f,
				a = a / 255f
			}, out var H, out var S, out var V);
			HSVA result = default;
			result.H = H * 360f;
			result.S = S;
			result.V = V;
			result.A = a / 255f;
			return result;
		}
	
		/// <summary>Treats input channels as 0-255 values and returns HSVA with hue expressed in degrees.</summary>
		[EmmyAlias("RGBAToHSVA")]
		public static HSVA RGBAToHSVA(float r, float g, float b, float a)
		{
			float normalizedAlpha = a / 255f;
			float normalizedRed = r / 255f;
			float normalizedGreen = g / 255f;
			float normalizedBlue = b / 255f;
			Color.RGBToHSV(new Color
			{
				a = normalizedAlpha,
				r = normalizedRed,
				g = normalizedGreen,
				b = normalizedBlue
			}, out var H, out var S, out var V);
			float hueDegrees = H * 360f;
			float resultAlpha = a / 255f;
			HSVA result = default;
			result.H = hueDegrees;
			result.A = resultAlpha;
			result.S = S;
			result.V = V;
			return result;
		}
	
		[EmmyAlias("RGBAToHSVA")]
		public static HSVA RGBAToHSVA(RGBA rgba)
		{
			float b = rgba.B;
			float r = rgba.R / 255f;
			float a = rgba.A;
			Color rgbColor = new Color
			{
				r = r
			};
			float g = rgba.G / 255f;
			float normalizedBlue = b / 255f;
			rgbColor.g = g;
			float normalizedAlpha = a / 255f;
			rgbColor.b = normalizedBlue;
			rgbColor.a = normalizedAlpha;
			Color.RGBToHSV(rgbColor, out var H, out var S, out var V);
			float hueDegrees = H * 360f;
			float resultAlpha = a / 255f;
			HSVA result = default;
			result.A = resultAlpha;
			result.H = hueDegrees;
			result.S = S;
			result.V = V;
			return result;
		}
	
		/// <summary>Converts HSVA (hue in degrees, S/V/A in 0-1) to RGBA with channels scaled to 0-255.</summary>
		[EmmyAlias("HSVAToRGBA")]
		public static RGBA HSVAToRGBA(float h, float s, float v, float a)
		{
			Color color = Color.HSVToRGB(h / 360f, s, v, hdr: true);
			RGBA result = default;
			result.R = color.r * 255f;
			result.G = color.g * 255f;
			result.B = color.b * 255f;
			result.A = a * 255f;
			return result;
		}
	
		[EmmyAlias("HSVAToRGBA")]
		public static RGBA HSVAToRGBA(HSVA hsva)
		{
			Color color = Color.HSVToRGB(hsva.H / 360f, hsva.S, hsva.V, hdr: true);
			RGBA result = default;
			result.R = color.r * 255f;
			result.G = color.g * 255f;
			result.B = color.b * 255f;
			result.A = hsva.A * 255f;
			return result;
		}
	}
	
}