using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Lua;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing arc event proxy exposing the gameplay Arc's start/end XY, line type, trace flag, and effect parameters to macro scripts.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class LuaArc : LuaChartEvent
	{
		public XY StartXY { get; set; }
	
		public XY EndXY { get; set; }
	
		[MoonSharpHidden]
		public ArcLineType ArcType { get; set; }
	
		public int Color { get; set; }
	
		public bool IsTrace { get; set; }
	
		public float EndTiming { get; set; }
	
		public string Sfx { get; set; }
	
		public float ArcResolutionMultiplier { get; set; }
	
		public float StartX => StartXY.X;
	
		public float StartY => StartXY.Y;
	
		public float EndX => EndXY.X;
	
		public float EndY => EndXY.Y;
	
		public string Type
		{
			get
			{
				return ArcType.ToLineTypeString();
			}
			set
			{
				ArcType = value.ToArcLineType();
			}
		}
	
		public bool IsVoid
		{
			get
			{
				return IsTrace;
			}
			set
			{
				IsTrace = value;
			}
		}
	
		public string Effect
		{
			get
			{
				return Sfx;
			}
			set
			{
				Sfx = value;
			}
		}
	
		public override LuaChartEvent Copy()
		{
			return new LuaArc
			{
				Timing = Timing,
				EndTiming = EndTiming,
				StartXY = StartXY,
				EndXY = EndXY,
				ArcType = ArcType,
				Color = Color,
				TimingGroup = TimingGroup,
				IsTrace = IsTrace,
				Sfx = Sfx,
				ArcResolutionMultiplier = ArcResolutionMultiplier
			};
		}
	
		[MoonSharpHidden]
		public override ArcEvent CreateInstance()
		{
			Arc arc = new Arc
			{
				Timing = Mathf.RoundToInt(Timing),
				EndTiming = Mathf.RoundToInt(EndTiming),
				XStart = StartXY.X,
				XEnd = EndXY.X,
				LineType = ArcType,
				YStart = StartXY.Y,
				YEnd = EndXY.Y,
				Color = Color,
				IsTrace = IsTrace,
				TimingGroup = TimingGroup,
				Sfx = Sfx,
				ArcResolutionMultiplier = ArcResolutionMultiplier
			};
			return arc;
		}
	
		/// <summary>Evaluates the arc's XY position at the given timing; when clamp is set, the normalized progress is limited to [0, 1] so the result stays within the arc's span.</summary>
		public XY PositionAt(int timing, bool clamp = true)
		{
			float t = (timing - Timing) / (EndTiming - Timing);
			if (clamp)
			{
				if (!(t >= 0f))
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
			}
	
			float x = ArcFormula.X(StartXY.X, EndXY.X, t, ArcType);
			float y = ArcFormula.Y(StartXY.Y, EndXY.Y, t, ArcType);
			return new XY(x, y);
		}
	
		/// <summary>Evaluates only the arc's X coordinate at the given timing, clamping normalized progress to [0, 1] when clamp is set.</summary>
		public float XAt(int timing, bool clamp = true)
		{
			float t = (timing - Timing) / (EndTiming - Timing);
			if (clamp)
			{
				if (!(t >= 0f))
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
			}
	
			return ArcFormula.X(StartXY.X, EndXY.X, t, ArcType);
		}
	
		/// <summary>Evaluates only the arc's Y coordinate at the given timing, clamping normalized progress to [0, 1] when clamp is set.</summary>
		public float YAt(int timing, bool clamp = true)
		{
			float t = (timing - Timing) / (EndTiming - Timing);
			if (clamp)
			{
				if (!(t >= 0f))
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
			}
	
			return ArcFormula.Y(StartXY.Y, EndXY.Y, t, ArcType);
		}
	
		[MoonSharpHidden]
		public Arc InstanceAsArc()
		{
			return Instance as Arc;
		}
	
		public LuaArc()
		{
			EndTiming = 1000f;
			Sfx = "none";
			ArcResolutionMultiplier = 1f;
		}
	}
	
}