using System.Collections.Generic;
using System.Linq;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing scenecontrol event that maps its Type and Args onto a gameplay ScenecontrolEvent when instantiated.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	[EmmyGroup("Macros")]
	public class LuaScenecontrol : LuaChartEvent
	{
		/// <summary>Scenecontrol command name, assigned to ScenecontrolEvent.Typename when the event is created.</summary>
		public string Type { get; set; }
	
		/// <summary>Ordered command arguments, converted to a list and assigned to ScenecontrolEvent.Arguments.</summary>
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
	
}