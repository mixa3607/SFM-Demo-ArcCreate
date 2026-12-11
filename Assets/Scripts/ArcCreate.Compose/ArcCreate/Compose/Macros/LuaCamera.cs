using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Lua;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing camera event macro that produces a CameraEvent through CreateInstance.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	[EmmyGroup("Macros")]
	public class LuaCamera : LuaChartEvent
	{
		public XYZ Move { get; set; }
	
		public XYZ Rotate { get; set; }
	
		public float X
		{
			get => Move.X;
			set => Move = new XYZ(value, Move.Y, Move.Z);
		}
	
		public float Y
		{
			get => Move.Y;
			set => Move = new XYZ(Move.X, value, Move.Z);
		}
	
		public float Z
		{
			get => Move.Z;
			set => Move = new XYZ(Move.X, Move.Y, value);
		}
	
		public float Rx
		{
			get => Rotate.X;
			set => Rotate = new XYZ(value, Rotate.Y, Rotate.Z);
		}
	
		public float Ry
		{
			get => Rotate.Y;
			set => Rotate = new XYZ(Rotate.X, value, Rotate.Z);
		}
	
		public float Rz
		{
			get => Rotate.Z;
			set => Rotate = new XYZ(Rotate.X, Rotate.Y, value);
		}
	
		[MoonSharpHidden]
		public ArcCreate.Gameplay.Data.CameraType CameraType { get; set; }
	
		public int Duration { get; set; }
	
		/// <summary>Lua-visible string form of CameraType, mapped via the camera type string converters.</summary>
		public string Type
		{
			get => CameraType.ToCameraString();
			set => CameraType = value.ToCameraType();
		}
	
		public override LuaChartEvent Copy()
		{
			return new LuaCamera
			{
				Move = Move,
				Rotate = Rotate,
				CameraType = CameraType,
				Duration = Duration,
				TimingGroup = TimingGroup,
			};
		}
	
		[MoonSharpHidden]
		public override ArcEvent CreateInstance()
		{
			return new CameraEvent
			{
				Timing = Mathf.RoundToInt(Timing),
				Duration = Duration,
				CameraType = CameraType,
				Move = Move.ToVector(),
				Rotate = Rotate.ToVector(),
				TimingGroup = TimingGroup,
			};
		}
	}
	
}