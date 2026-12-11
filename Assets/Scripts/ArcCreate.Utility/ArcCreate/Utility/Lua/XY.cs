using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua
{
	/// <summary>MoonSharp-exposed 2D vector value type registered as the Lua `xy` constructor by LuaRunner.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[MoonSharpUserData]
	public struct XY
	{
		public float X;
	
		public float Y;
	
		public XY(float x, float y)
		{
			X = x;
			Y = y;
		}
	
		public XY(XY xy)
		{
			X = xy.X;
			Y = xy.Y;
		}
	
		public XY(Vector2 vector)
		{
			X = vector.x;
			Y = vector.y;
		}
	
		public static XY operator +(XY xy1, XY xy2)
		{
			return new XY(xy1.X + xy2.X, xy1.Y + xy2.Y);
		}
	
		public static XY operator -(XY xy1, XY xy2)
		{
			return new XY(xy1.X - xy2.X, xy1.Y - xy2.Y);
		}
	
		public static XY operator +(XY xy)
		{
			return xy;
		}
	
		public static XY operator -(XY xy)
		{
			return new XY(xy.X * -1f, xy.Y * -1f);
		}
	
		public static XY operator *(XY xy, float factor)
		{
			return new XY(xy.X * factor, xy.Y * factor);
		}
	
		public static XY operator *(float factor, XY xy)
		{
			return new XY(xy.X * factor, xy.Y * factor);
		}
	
		public static XY operator /(XY xy, float divisor)
		{
			return new XY(xy.X / divisor, xy.Y / divisor);
		}
	
		/// <summary>Reflects X about the given axis coordinate while keeping Y unchanged.</summary>
		public XY MirrorX(float axis = 0.5f)
		{
			return new XY(axis + axis - X, Y);
		}
	
		/// <summary>Reflects Y about the given axis coordinate while keeping X unchanged.</summary>
		public XY MirrorY(float axis = 0.5f)
		{
			return new XY(X, axis + axis - Y);
		}
	
		public override string ToString()
		{
			return string.Format("({0:f2}:{1:f2})", X, Y);
		}
	
		[MoonSharpHidden]
		public Vector2 ToVector()
		{
			return new Vector2(X, Y);
		}
	}
	
}