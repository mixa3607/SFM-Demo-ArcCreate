using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-exposed arctap event bound to a LuaArc; it lives on that arc's timing group and converts to a gameplay ArcTap via CreateInstance.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class LuaArcTap : LuaChartEvent
	{
		public LuaArc Arc { get; set; }
	
		/// <summary>Arctap hitbox width multiplier, defaulting to 1 (normal size) and passed through to the generated ArcTap.</summary>
		public float Width { get; set; } = 1f;
	
		/// <summary>Timing group inherited from the owning arc, so the tap always shares the arc's group.</summary>
		public int TraceTimingGroup => Arc.TimingGroup;
	
		public override LuaChartEvent Copy()
		{
			return new LuaArcTap
			{
				Timing = Timing,
				Arc = Arc,
				Width = Width
			};
		}
	
		/// <summary>Builds a gameplay ArcTap from this macro; requires Arc to already have a created instance (Arc.InstanceAsArc()).</summary>
		[MoonSharpHidden]
		public override ArcEvent CreateInstance()
		{
			Arc arc = Arc.InstanceAsArc();
			return new ArcTap
			{
				Timing = Mathf.RoundToInt(Timing),
				Arc = arc,
				TimingGroup = TimingGroup,
				Width = Width
			};
		}
	}
	
}