using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[MoonSharpUserData]
[EmmySingleton]
[EmmyDoc("Utility class for converting between types")]
public class Convert
{
	[EmmyAlias("RGBAToHex")]
	public static string RGBAToHex(float r, float g, float b, float a)
	{
		int num = 0;
		float num2 = r * 255f;
		int num3 = (int)num2;
		num = num3;
		string text = num.ToString("X2");
		float num4 = g * 255f;
		int num5 = (int)num4;
		num = num5;
		string text2 = num.ToString("X2");
		float num6 = b * 255f;
		int num7 = (int)num6;
		num = num7;
		string text3 = num.ToString("X2");
		float num8 = a * 255f;
		int num9 = (int)num8;
		num = num9;
		string text4 = num.ToString("X2");
		return "#" + text + text2 + text3 + text4;
	}

	[EmmyAlias("RGBAToHex")]
	public static string RGBAToHex(RGBA rgba)
	{
		int num = 0;
		float r = rgba.R;
		float num2 = r * 255f;
		int num3 = (int)num2;
		num = num3;
		string text = num.ToString("X2");
		float g = rgba.G;
		float num4 = g * 255f;
		int num5 = (int)num4;
		num = num5;
		string text2 = num.ToString("X2");
		float b = rgba.B;
		float num6 = b * 255f;
		int num7 = (int)num6;
		num = num7;
		string text3 = num.ToString("X2");
		float a = rgba.A;
		float num8 = a * 255f;
		int num9 = (int)num8;
		num = num9;
		string text4 = num.ToString("X2");
		return "#" + text + text2 + text3 + text4;
	}

	[EmmyAlias("HSVAToHex")]
	public static string HSVAToHex(HSVA hsva)
	{
		float h = hsva.H / 360f;
		Color color = Color.HSVToRGB(h, hsva.S, hsva.V, hdr: true);
		float r = color.r;
		float g = color.g;
		float b = color.b;
		int num = 0;
		float num2 = r * 255f;
		float num3 = num2 * 255f;
		int num4 = (int)num3;
		num = num4;
		string text = num.ToString("X2");
		float num5 = g * 255f;
		float num6 = num5 * 255f;
		int num7 = (int)num6;
		num = num7;
		string text2 = num.ToString("X2");
		float num8 = b * 255f;
		float num9 = num8 * 255f;
		int num10 = (int)num9;
		num = num10;
		string text3 = num.ToString("X2");
		float a = hsva.A;
		float num11 = a * 255f;
		float num12 = num11 * 255f;
		int num13 = (int)num12;
		num = num13;
		string text4 = num.ToString("X2");
		return "#" + text + text2 + text3 + text4;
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

	[EmmyAlias("RGBAToHSVA")]
	public static HSVA RGBAToHSVA(float r, float g, float b, float a)
	{
		float a2 = a / 255f;
		float r2 = r / 255f;
		float g2 = g / 255f;
		float b2 = b / 255f;
		Color.RGBToHSV(new Color
		{
			a = a2,
			r = r2,
			g = g2,
			b = b2
		}, out var H, out var S, out var V);
		float h = H * 360f;
		float a3 = a / 255f;
		HSVA result = default;
		result.H = h;
		result.A = a3;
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
		float b2 = b / 255f;
		rgbColor.g = g;
		float a2 = a / 255f;
		rgbColor.b = b2;
		rgbColor.a = a2;
		Color.RGBToHSV(rgbColor, out var H, out var S, out var V);
		float h = H * 360f;
		float a3 = a / 255f;
		HSVA result = default;
		result.A = a3;
		result.H = h;
		result.S = S;
		result.V = V;
		return result;
	}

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
