using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[EmmySingleton]
[EmmyGroup("Macros")]
[MoonSharpUserData]
public class Command
{
	[EmmyDoc("Create a new command. The provided name will be displayed to the user.")]
	public static LuaChartCommand Create(string name = null, LuaChartEvent[] save = null, LuaChartEvent[] delete = null)
	{
		List<LuaChartEvent> addedEvents = null;
		List<LuaChartEvent> editedEvents = null;
		if (save != null)
		{
			addedEvents = new List<LuaChartEvent>();
			editedEvents = new List<LuaChartEvent>();
		}

		List<LuaChartEvent> removedEvents = ((delete == null) ? null : new List<LuaChartEvent>());

		if (save != null)
		{
			foreach (LuaChartEvent ev in save)
			{
				((ev.Instance == null) ? addedEvents : editedEvents).Add(ev);
			}
		}

		if (delete != null)
		{
			foreach (LuaChartEvent ev in delete)
			{
				if (ev.Instance != null && (!(ev.Instance is TimingEvent) || ev.Timing != 0f))
				{
					removedEvents.Add(ev);
				}
			}
		}

		return new LuaChartCommand(name, addedEvents, removedEvents, editedEvents);
	}
}
