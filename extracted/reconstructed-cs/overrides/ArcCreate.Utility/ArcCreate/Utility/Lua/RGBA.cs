using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[MoonSharpUserData]
public struct RGBA
{
	public float R;

	public float G;

	public float B;

	public float A;

	public RGBA(Color color)
	{
		R = color.r * 255f;
		G = color.g * 255f;
		B = color.b * 255f;
		A = color.a * 255f;
	}

	public RGBA(float r, float g, float b, float a)
	{
		A = a;
		R = r;
		G = g;
		B = b;
	}

	public static RGBA operator +(RGBA c1, RGBA c2)
	{
		float r = c1.R + c2.R;
		float g = c1.G + c2.G;
		RGBA result = default(RGBA);
		result.R = r;
		float b = c1.B + c2.B;
		result.G = g;
		float a = c1.A + c2.A;
		result.B = b;
		result.A = a;
		return result;
	}

	public static RGBA operator -(RGBA c1, RGBA c2)
	{
		float r = c1.R - c2.R;
		float g = c1.G - c2.G;
		RGBA result = default(RGBA);
		result.R = r;
		float b = c1.B - c2.B;
		result.G = g;
		float a = c1.A - c2.A;
		result.B = b;
		result.A = a;
		return result;
	}

	public static RGBA operator +(RGBA c)
	{
		RGBA result = default(RGBA);
		result.R = c.R;
		result.G = c.G;
		result.B = c.B;
		result.A = c.A;
		return result;
	}

	public static RGBA operator -(RGBA c)
	{
		RGBA result = default(RGBA);
		result.R = c.R * -1f;
		result.G = c.G * -1f;
		result.B = c.B * -1f;
		result.A = c.A * -1f;
		return result;
	}

	public static RGBA operator *(RGBA c, float num)
	{
		RGBA result = default(RGBA);
		result.R = c.R * num;
		result.G = c.G * num;
		result.B = c.B * num;
		result.A = c.A * num;
		return result;
	}

	public static RGBA operator *(float num, RGBA c)
	{
		RGBA result = default(RGBA);
		result.R = c.R * num;
		result.G = c.G * num;
		result.B = c.B * num;
		result.A = c.A * num;
		return result;
	}

	public static RGBA operator /(RGBA c, float num)
	{
		RGBA result = default(RGBA);
		result.R = c.R / num;
		result.G = c.G / num;
		result.B = c.B / num;
		result.A = c.A / num;
		return result;
	}

	public override string ToString()
	{
		object[] values = new object[4] { R, G, B, A };
		return string.Format("({0:f2}:{1:f2}:{2:f2}:{3:f2})", values);
	}

	[MoonSharpHidden]
	public Color ToColor()
	{
		return new Color(R / 255f, G / 255f, B / 255f, A / 255f);
	}
}
