using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[EmmyGroup("Macros")]
[MoonSharpUserData]
public class LuaHold : LuaChartEvent
{
	public float Lane { get; set; } = 1f;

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
