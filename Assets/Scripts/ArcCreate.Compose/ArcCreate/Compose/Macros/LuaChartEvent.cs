using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Base wrapper exposing a chart event to Lua macros, optionally bound to a live ArcEvent instance once committed.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	[EmmyGroup("Macros")]
	public abstract class LuaChartEvent
	{
		public float Timing { get; set; }
	
		public int TimingGroup { get; set; }
	
		public bool Attached => Instance != null;
	
		/// <summary>Live chart event backing this wrapper; null while the wrapper is still a pending addition.</summary>
		[MoonSharpHidden]
		public ArcEvent Instance { get; protected set; }
	
		[EmmyDoc("Create a copy of an event.")]
		public abstract LuaChartEvent Copy();
	
		[MoonSharpHidden]
		public abstract ArcEvent CreateInstance();
	
		[EmmyDoc("Create a command that saves changes made to this event.")]
		public LuaChartCommand Save()
		{
			if (Instance != null)
			{
				return new LuaChartCommand(editedEvents: new List<LuaChartEvent> { this });
			}
			return new LuaChartCommand(addedEvents: new List<LuaChartEvent> { this });
		}
	
		[EmmyDoc("Create a command that delete current event, if it's connected to a real event in the chart.")]
		public LuaChartCommand Delete()
		{
			if (Instance == null)
			{
				return Command.Create();
			}
			if (Instance is TimingEvent && Instance.Timing == 0)
			{
				return Command.Create();
			}
			return new LuaChartCommand(removedEvents: new List<LuaChartEvent> { this });
		}
	
		[EmmyDoc("Check if the event matches the event type")]
		public bool Is([EmmyChoice(new string[]
		{
			"any", "tap", "hold", "arc", "solidarc", "voidarc", "trace", "arctap", "timing", "camera",
			"floor", "sky", "short", "long", "judgeable"
		})] string type)
		{
			return EventSelectionConstraint.Create().SetType(type).GetValidityDetail(this).Item1;
		}
	
		[MoonSharpHidden]
		public void SetInstance(ArcEvent arcEvent)
		{
			Instance = arcEvent;
		}
	
		[EmmyDoc("Check if the attached instance equals that of another event")]
		public bool InstanceEquals(LuaChartEvent ev)
		{
			return Instance == ev.Instance;
		}
	}
	
}