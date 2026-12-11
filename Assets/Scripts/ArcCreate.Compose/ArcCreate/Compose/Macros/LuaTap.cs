using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing tap note wrapper, produced by Event.Tap() and convertible to a gameplay Tap event.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	[EmmyGroup("Macros")]
	public class LuaTap : LuaChartEvent
	{
		/// <summary>Lane position of the tap, kept as a float and defaulting to 1.</summary>
		public float Lane { get; set; } = 1f;
	
		/// <summary>Carried through Copy(); flags that the lane was authored as a decimal position instead of an integer lane index.</summary>
		public bool IsDecimal { get; set; }
	
		public override LuaChartEvent Copy()
		{
			LuaTap luaTap = new LuaTap();
			luaTap.Timing = Timing;
			luaTap.Lane = Lane;
			luaTap.TimingGroup = TimingGroup;
			luaTap.IsDecimal = IsDecimal;
			return luaTap;
		}
	
		/// <summary>Builds the gameplay Tap, rounding Timing to an integer tick while preserving the fractional Lane.</summary>
		[MoonSharpHidden]
		public override ArcEvent CreateInstance()
		{
			Tap tap = new Tap();
			tap.Timing = Mathf.RoundToInt(Timing);
			tap.Lane = Lane;
			tap.TimingGroup = TimingGroup;
			return tap;
		}
	}
	
}