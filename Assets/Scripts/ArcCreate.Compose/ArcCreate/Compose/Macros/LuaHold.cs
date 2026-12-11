using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing hold event exposed to macro scripts, materialized as a gameplay Hold by CreateInstance.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class LuaHold : LuaChartEvent
	{
		/// <summary>Horizontal lane index of the hold, kept as a float for script ergonomics.</summary>
		public float Lane { get; set; } = 1f;
	
		/// <summary>End timing of the hold in milliseconds, converted to an integer when the gameplay event is created.</summary>
		public float EndTiming { get; set; } = 1000f;
	
		public override LuaChartEvent Copy()
		{
			LuaHold copy = new LuaHold();
			copy.Timing = Timing;
			copy.Lane = Lane;
			copy.EndTiming = EndTiming;
			copy.TimingGroup = TimingGroup;
			return copy;
		}
	
		/// <summary>Builds the corresponding gameplay Hold, rounding Timing and EndTiming to integer milliseconds.</summary>
		[MoonSharpHidden]
		public override ArcEvent CreateInstance()
		{
			Hold hold = new Hold();
			hold.Timing = Mathf.RoundToInt(Timing);
			hold.EndTiming = Mathf.RoundToInt(EndTiming);
			hold.Lane = Lane;
			hold.TimingGroup = TimingGroup;
			return hold;
		}
	}
	
}