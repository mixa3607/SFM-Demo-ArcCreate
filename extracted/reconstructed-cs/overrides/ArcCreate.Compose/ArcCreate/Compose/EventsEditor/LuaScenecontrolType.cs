using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class LuaScenecontrolType : IScenecontrolType
{
	private readonly DynValue func;

	private readonly int argCount;

	public LuaScenecontrolType(DynValue func, int argCount)
	{
		this.func = func;
		this.argCount = argCount;
	}

	public void ExecuteCommand(ScenecontrolEvent ev)
	{
		List<object> arguments = ev.Arguments;
		object[] array = new object[Math.Max(argCount, arguments.Count)];
		for (int i = 0; i < arguments.Count; i++)
		{
			array[i] = arguments[i];
		}

		for (int j = arguments.Count; j < array.Length; j++)
		{
			array[j] = "";
		}

		Closure function = func.Function;
		object[] callArgs = new object[1]
		{
			new LuaScenecontrol
			{
				Timing = ev.Timing,
				TimingGroup = ev.TimingGroup,
				Args = array,
				Type = ev.Typename
			}
		};
		function.Call(callArgs);
	}
}
