using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Scenecontrol type whose callback is a user-defined Lua function, invoked with a LuaScenecontrol payload built from each ScenecontrolEvent.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class LuaScenecontrolType : IScenecontrolType
	{
		private readonly DynValue func;
	
		/// <summary>Number of argument names declared for the Lua scenecontrol; missing event arguments are padded with empty strings up to this count when dispatching.</summary>
		private readonly int argCount;
	
		public LuaScenecontrolType(DynValue func, int argCount)
		{
			this.func = func;
			this.argCount = argCount;
		}
	
		/// <summary>Copies the event arguments into an array sized to the larger of the declared argument count and the actual arguments, padding missing entries with empty strings, then calls the Lua closure once.</summary>
		public void ExecuteCommand(ScenecontrolEvent ev)
		{
			List<object> arguments = ev.Arguments;
			object[] paddedArgs = new object[Math.Max(argCount, arguments.Count)];
			for (int i = 0; i < arguments.Count; i++)
			{
				paddedArgs[i] = arguments[i];
			}
	
			for (int j = arguments.Count; j < paddedArgs.Length; j++)
			{
				paddedArgs[j] = "";
			}
	
			Closure function = func.Function;
			object[] callArgs = new object[1]
			{
				new LuaScenecontrol
				{
					Timing = ev.Timing,
					TimingGroup = ev.TimingGroup,
					Args = paddedArgs,
					Type = ev.Typename
				}
			};
			function.Call(callArgs);
		}
	}
	
}