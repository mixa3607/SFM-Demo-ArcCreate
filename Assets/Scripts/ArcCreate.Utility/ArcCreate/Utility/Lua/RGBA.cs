using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua
{
	/// <summary>Lua-facing RGBA color whose channels are stored in the 0-255 range rather than Unity's 0-1 range; convertible to and from UnityEngine.Color.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[MoonSharpUserData]
	public struct RGBA
	{
		/// <summary>Red channel in the 0-255 range; ToColor normalizes it back to 0-1.</summary>
		public float R;
	
		public float G;
	
		public float B;
	
		public float A;
	
		/// <summary>Scales a Unity 0-1 color up to 0-255 channel values.</summary>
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
	
		public static RGBA operator +(RGBA color)
		{
			RGBA result = default(RGBA);
			result.R = color.R;
			result.G = color.G;
			result.B = color.B;
			result.A = color.A;
			return result;
		}
	
		public static RGBA operator -(RGBA color)
		{
			RGBA result = default(RGBA);
			result.R = color.R * -1f;
			result.G = color.G * -1f;
			result.B = color.B * -1f;
			result.A = color.A * -1f;
			return result;
		}
	
		public static RGBA operator *(RGBA color, float factor)
		{
			RGBA result = default(RGBA);
			result.R = color.R * factor;
			result.G = color.G * factor;
			result.B = color.B * factor;
			result.A = color.A * factor;
			return result;
		}
	
		public static RGBA operator *(float factor, RGBA color)
		{
			RGBA result = default(RGBA);
			result.R = color.R * factor;
			result.G = color.G * factor;
			result.B = color.B * factor;
			result.A = color.A * factor;
			return result;
		}
	
		public static RGBA operator /(RGBA color, float divisor)
		{
			RGBA result = default(RGBA);
			result.R = color.R / divisor;
			result.G = color.G / divisor;
			result.B = color.B / divisor;
			result.A = color.A / divisor;
			return result;
		}
	
		public override string ToString()
		{
			object[] values = new object[4] { R, G, B, A };
			return string.Format("({0:f2}:{1:f2}:{2:f2}:{3:f2})", values);
		}
	
		/// <summary>Converts the 0-255 channels back into a normalized Unity color.</summary>
		[MoonSharpHidden]
		public Color ToColor()
		{
			return new Color(R / 255f, G / 255f, B / 255f, A / 255f);
		}
	}
	
}