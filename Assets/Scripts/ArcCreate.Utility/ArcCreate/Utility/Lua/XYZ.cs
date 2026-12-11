using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility.Lua
{
	/// <summary>Mutable-friendly 3D float vector exposed to Lua scripts as the global `xyz(x, y, z)` constructor via MoonSharp user data.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[MoonSharpUserData]
	public struct XYZ
	{
		public float X;
	
		public float Y;
	
		public float Z;
	
		public XYZ(Vector3 unityVector)
		{
			X = unityVector.x;
			Y = unityVector.y;
			Z = unityVector.z;
		}
	
		public XYZ(float x, float y, float z)
		{
			X = x;
			Y = y;
			Z = z;
		}
	
		public static XYZ operator +(XYZ xyz1, XYZ xyz2)
		{
			float x = xyz1.X + xyz2.X;
			float y = xyz1.Y + xyz2.Y;
			XYZ result = default;
			result.X = x;
			float z = xyz1.Z + xyz2.Z;
			result.Y = y;
			result.Z = z;
			return result;
		}
	
		public static XYZ operator -(XYZ xyz1, XYZ xyz2)
		{
			float x = xyz1.X - xyz2.X;
			float y = xyz1.Y - xyz2.Y;
			XYZ result = default;
			result.X = x;
			float z = xyz1.Z - xyz2.Z;
			result.Y = y;
			result.Z = z;
			return result;
		}
	
		public static XYZ operator +(XYZ xyz)
		{
			XYZ result = default;
			result.X = xyz.X;
			result.Y = xyz.Y;
			result.Z = xyz.Z;
			return result;
		}
	
		public static XYZ operator -(XYZ xyz)
		{
			float x = xyz.X * -1f;
			float z = xyz.Z * -1f;
			XYZ result = default;
			result.X = x;
			float y = xyz.Y * -1f;
			result.Z = z;
			result.Y = y;
			return result;
		}
	
		public static XYZ operator *(XYZ xyz, float scale)
		{
			float x = scale * xyz.X;
			float y = scale * xyz.Y;
			float z = scale * xyz.Z;
			XYZ result = default;
			result.X = x;
			result.Y = y;
			result.Z = z;
			return result;
		}
	
		public static XYZ operator *(float scale, XYZ xyz)
		{
			float x = scale * xyz.X;
			float y = scale * xyz.Y;
			float z = scale * xyz.Z;
			XYZ result = default;
			result.X = x;
			result.Y = y;
			result.Z = z;
			return result;
		}
	
		public static XYZ operator /(XYZ xyz, float divisor)
		{
			float x = xyz.X / divisor;
			float y = xyz.Y / divisor;
			XYZ result = default;
			result.X = x;
			float z = xyz.Z / divisor;
			result.Y = y;
			result.Z = z;
			return result;
		}
	
		/// <summary>Reflects X across the plane at the given axis coordinate (X becomes 2*axis - X), leaving Y and Z unchanged.</summary>
		public XYZ MirrorX(float axis = 0f)
		{
			float doubleAxis = axis + axis;
			XYZ result = default;
			result.Y = Y;
			result.Z = Z;
			float x = doubleAxis - X;
			result.X = x;
			return result;
		}
	
		/// <summary>Reflects Y across the plane at the given axis coordinate (Y becomes 2*axis - Y), leaving X and Z unchanged.</summary>
		public XYZ MirrorY(float axis = 0f)
		{
			float doubleAxis = axis + axis;
			XYZ result = default;
			result.X = X;
			result.Z = Z;
			float y = doubleAxis - Y;
			result.Y = y;
			return result;
		}
	
		/// <summary>Reflects Z across the plane at the given axis coordinate (Z becomes 2*axis - Z), leaving X and Y unchanged.</summary>
		public XYZ MirrorZ(float axis = 0f)
		{
			float doubleAxis = axis + axis;
			XYZ result = default;
			result.X = X;
			result.Y = Y;
			float z = doubleAxis - Z;
			result.Z = z;
			return result;
		}
	
		public override string ToString()
		{
			return string.Format("({0:f2}:{1:f2}:{2:f2})", X, Y, Z);
		}
	
		/// <summary>Converts to a Unity Vector3 component-wise; hidden from MoonSharp so scripts only see the Lua-friendly members.</summary>
		[MoonSharpHidden]
		public Vector3 ToVector()
		{
			Vector3 result = default;
			result.x = X;
			result.y = Y;
			result.z = Z;
			return result;
		}
	}
	
}