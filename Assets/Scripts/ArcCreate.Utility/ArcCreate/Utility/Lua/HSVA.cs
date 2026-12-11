using MoonSharp.Interpreter;

namespace ArcCreate.Utility.Lua
{
	/// <summary>MoonSharp-exposed HSVA color struct whose arithmetic operators combine components element-wise, with hue in degrees (0-360) and S/V/A in 0-1.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[MoonSharpUserData]
	public struct HSVA
	{
		/// <summary>Hue in degrees, as produced by the Convert helpers (0-360).</summary>
		public float H;
	
		public float S;
	
		public float V;
	
		public float A;
	
		public HSVA(float h, float s, float v, float a)
		{
			H = h;
			S = s;
			V = v;
			A = a;
		}
	
		public static HSVA operator +(HSVA c1, HSVA c2)
		{
			return new HSVA(c1.H + c2.H, c1.S + c2.S, c1.V + c2.V, c1.A + c2.A);
		}
	
		public static HSVA operator -(HSVA c1, HSVA c2)
		{
			return new HSVA(c1.H - c2.H, c1.S - c2.S, c1.V - c2.V, c1.A - c2.A);
		}
	
		public static HSVA operator +(HSVA c)
		{
			return new HSVA(c.H, c.S, c.V, c.A);
		}
	
		public static HSVA operator -(HSVA c)
		{
			return new HSVA(0f - c.H, 0f - c.S, 0f - c.V, 0f - c.A);
		}
	
		public static HSVA operator *(HSVA c, float factor)
		{
			return new HSVA(c.H * factor, c.S * factor, c.V * factor, c.A * factor);
		}
	
		public static HSVA operator *(float factor, HSVA c)
		{
			return new HSVA(c.H * factor, c.S * factor, c.V * factor, c.A * factor);
		}
	
		public static HSVA operator /(HSVA c, float divisor)
		{
			return new HSVA(c.H / divisor, c.S / divisor, c.V / divisor, c.A / divisor);
		}
	
		public override string ToString()
		{
			return string.Format("({0:f2}:{1:f2}:{2:f2}:{3:f2})", H, S, V, A);
		}
	}
	
}