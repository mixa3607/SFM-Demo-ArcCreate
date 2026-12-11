using System;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing macro wrapper around a gameplay TimingEvent, letting scripts read and edit BPM and beat divisor before saving.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class LuaTiming : LuaChartEvent
	{
		/// <summary>Beats per minute of the timing point; written verbatim into the TimingEvent created by CreateInstance.</summary>
		public float Bpm { get; set; }
	
		/// <summary>Beat divisor controlling how the timing point subdivides beats.</summary>
		public float Divisor { get; set; }
	
		public override LuaChartEvent Copy()
		{
			LuaTiming copy = new LuaTiming
			{
				Timing = Timing,
				Bpm = Bpm,
				Divisor = Divisor,
				TimingGroup = TimingGroup
			};
			return copy;
		}
	
		/// <summary>Builds the gameplay TimingEvent, rounding the float Timing to the nearest whole tick.</summary>
		[MoonSharpHidden]
		public override ArcEvent CreateInstance()
		{
			int timing = (int)Math.Round(Timing);
			TimingEvent timingEvent = new TimingEvent
			{
				Timing = timing,
				Bpm = Bpm,
				Divisor = Divisor,
				TimingGroup = TimingGroup
			};
			return timingEvent;
		}
	}
	
}