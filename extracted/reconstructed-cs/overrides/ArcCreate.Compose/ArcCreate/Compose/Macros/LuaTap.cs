using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[MoonSharpUserData]
[EmmyGroup("Macros")]
public class LuaTap : LuaChartEvent
{
	public float Lane { get; set; } = 1f;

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
