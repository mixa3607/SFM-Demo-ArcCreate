using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua;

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

	public XY(Vector2 v)
	{
		X = v.x;
		Y = v.y;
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

	public static XY operator *(XY xy, float num)
	{
		return new XY(xy.X * num, xy.Y * num);
	}

	public static XY operator *(float num, XY xy)
	{
		return new XY(xy.X * num, xy.Y * num);
	}

	public static XY operator /(XY xy, float num)
	{
		return new XY(xy.X / num, xy.Y / num);
	}

	public XY MirrorX(float axis = 0.5f)
	{
		return new XY(axis + axis - X, Y);
	}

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
