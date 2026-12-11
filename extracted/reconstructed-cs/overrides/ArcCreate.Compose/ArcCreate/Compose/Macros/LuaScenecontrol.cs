using System.Collections.Generic;
using System.Linq;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[MoonSharpUserData]
[EmmyGroup("Macros")]
public class LuaScenecontrol : LuaChartEvent
{
	public string Type { get; set; }

	public object[] Args { get; set; }

	public override LuaChartEvent Copy()
	{
		return new LuaScenecontrol
		{
			Timing = Timing,
			Type = Type,
			Args = Args,
			TimingGroup = TimingGroup
		};
	}

	[MoonSharpHidden]
	public override ArcEvent CreateInstance()
	{
		ScenecontrolEvent scenecontrolEvent = new ScenecontrolEvent();
		scenecontrolEvent.Typename = Type;
		scenecontrolEvent.Arguments = Args.ToList();
		scenecontrolEvent.Timing = Mathf.RoundToInt(Timing);
		scenecontrolEvent.TimingGroup = TimingGroup;
		return scenecontrolEvent;
	}
}
