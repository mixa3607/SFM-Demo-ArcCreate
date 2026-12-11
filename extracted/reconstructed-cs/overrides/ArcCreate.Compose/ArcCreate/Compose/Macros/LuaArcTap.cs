using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[EmmyGroup("Macros")]
[MoonSharpUserData]
public class LuaArcTap : LuaChartEvent
{
	public LuaArc Arc { get; set; }

	public float Width { get; set; } = 1f;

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
