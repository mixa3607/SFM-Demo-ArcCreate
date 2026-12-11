using System;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[EmmyGroup("Macros")]
[MoonSharpUserData]
public class LuaTiming : LuaChartEvent
{
	public float Bpm { get; set; }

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
