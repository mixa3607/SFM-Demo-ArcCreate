using System;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[MoonSharpUserData]
	[EmmyDoc("Constraint for filtering events selection.")]
	[EmmyGroup("Macros")]
	public class EventSelectionConstraint
	{
		public enum EventType
		{
			Any,
			Tap,
			Hold,
			Arc,
			/// <summary>Matches only arc notes whose trace flag is off (excludes trace/void arcs).</summary>
			SolidArc,
			/// <summary>Matches only arcs marked as trace ("void" arcs); the Lua alias "trace" maps here.</summary>
			VoidArc,
			ArcTap,
			Timing,
			Camera,
			Scenecontrol,
			/// <summary>Convenience group matching both tap and hold notes.</summary>
			Floor,
			/// <summary>Convenience group matching arc, trace (void arc), and arctap notes.</summary>
			Sky,
			/// <summary>Convenience group matching tap and arctap notes.</summary>
			Short,
			/// <summary>Convenience group matching hold and arc notes (including traces).</summary>
			Long,
			/// <summary>Convenience group matching judgeable notes: tap, hold, arctap, and non-trace arcs.</summary>
			Judgeable
		}
	
		private int? timingGroup;
	
		private int? fromTiming;
	
		private int? toTiming;
	
		private EventType inputType;
	
		private DynValue customCheck;
	
		private string customMessage = "";
	
		private EventSelectionConstraint unionWith;
	
		[MoonSharpHidden]
		public EventType Type => inputType;
	
		[EmmyDoc("Create a new constraint.")]
		public static EventSelectionConstraint Create()
		{
			return new EventSelectionConstraint();
		}
	
		[EmmyDoc("Set the event type to filter for")]
		public EventSelectionConstraint SetType([EmmyChoice(new string[]
		{
			"any", "tap", "hold", "arc", "solidarc", "voidarc", "trace", "arctap", "timing", "camera",
			"floor", "sky", "short", "long", "judgeable"
		})] string type)
		{
			switch (type.ToLower())
			{
				case "any":
					inputType = EventType.Any;
					break;
				case "tap":
					inputType = EventType.Tap;
					break;
				case "hold":
					inputType = EventType.Hold;
					break;
				case "arc":
					inputType = EventType.Arc;
					break;
				case "solidarc":
					inputType = EventType.SolidArc;
					break;
				case "voidarc":
				case "trace":
					inputType = EventType.VoidArc;
					break;
				case "arctap":
					inputType = EventType.ArcTap;
					break;
				case "timing":
					inputType = EventType.Timing;
					break;
				case "camera":
					inputType = EventType.Camera;
					break;
				case "scenecontrol":
					inputType = EventType.Scenecontrol;
					break;
				case "floor":
					inputType = EventType.Floor;
					break;
				case "sky":
					inputType = EventType.Sky;
					break;
				case "short":
					inputType = EventType.Short;
					break;
				case "long":
					inputType = EventType.Long;
					break;
				case "judgeable":
					inputType = EventType.Judgeable;
					break;
			}
	
			return this;
		}
	
		[EmmyDoc("Filter for all event types.")]
		public EventSelectionConstraint Any()
		{
			inputType = EventType.Any;
			return this;
		}
	
		[EmmyDoc("Filter for timing events.")]
		public EventSelectionConstraint Timing()
		{
			inputType = EventType.Timing;
			return this;
		}
	
		[EmmyDoc("Filter for camera events.")]
		public EventSelectionConstraint Camera()
		{
			inputType = EventType.Camera;
			return this;
		}
	
		[EmmyDoc("Filter for scenecontrol events.")]
		public EventSelectionConstraint Scenecontrol()
		{
			inputType = EventType.Scenecontrol;
			return this;
		}
	
		[EmmyDoc("Filter for tap events.")]
		public EventSelectionConstraint Tap()
		{
			inputType = EventType.Tap;
			return this;
		}
	
		[EmmyDoc("Filter for hold events.")]
		public EventSelectionConstraint Hold()
		{
			inputType = EventType.Hold;
			return this;
		}
	
		[EmmyDoc("Filter for arc and trace events.")]
		public EventSelectionConstraint Arc()
		{
			inputType = EventType.Arc;
			return this;
		}
	
		[EmmyDoc("Filter for trace events.")]
		public EventSelectionConstraint VoidArc()
		{
			inputType = EventType.VoidArc;
			return this;
		}
	
		[EmmyDoc("Filter for trace events.")]
		public EventSelectionConstraint Trace()
		{
			inputType = EventType.VoidArc;
			return this;
		}
	
		[EmmyDoc("Filter for arc events (without trace events).")]
		public EventSelectionConstraint SolidArc()
		{
			inputType = EventType.SolidArc;
			return this;
		}
	
		[EmmyDoc("Filter for arctap events.")]
		public EventSelectionConstraint Arctap()
		{
			inputType = EventType.ArcTap;
			return this;
		}
	
		[EmmyDoc("Filter for arctap events.")]
		public EventSelectionConstraint ArcTap()
		{
			inputType = EventType.ArcTap;
			return this;
		}
	
		[EmmyDoc("Filter for tap and hold events.")]
		public EventSelectionConstraint Floor()
		{
			inputType = EventType.Floor;
			return this;
		}
	
		[EmmyDoc("Filter for hold, arc and trace events.")]
		public EventSelectionConstraint Long()
		{
			inputType = EventType.Long;
			return this;
		}
	
		[EmmyDoc("Filter for tap and arctap events.")]
		public EventSelectionConstraint Short()
		{
			inputType = EventType.Short;
			return this;
		}
	
		[EmmyDoc("Filter for arctap, arc and trace events.")]
		public EventSelectionConstraint Sky()
		{
			inputType = EventType.Sky;
			return this;
		}
	
		[EmmyDoc("Filter for tap, arctap, hold, arc events (without trace events).")]
		public EventSelectionConstraint Judgeable()
		{
			inputType = EventType.Judgeable;
			return this;
		}
	
		[EmmyDoc("Filter for notes with timing larger than the provided value.")]
		public EventSelectionConstraint FromTiming(int timing)
		{
			fromTiming = timing;
			return this;
		}
	
		[EmmyDoc("Filter for notes with smaller than the provided value.")]
		public EventSelectionConstraint ToTiming(int timing)
		{
			toTiming = timing;
			return this;
		}
	
		[EmmyDoc("Filter for notes belonging to the group-th timing group.")]
		public EventSelectionConstraint OfTimingGroup(int group)
		{
			timingGroup = group;
			return this;
		}
	
		[EmmyDoc("Set a custom filter.")]
		public EventSelectionConstraint Custom(DynValue function, string message = "Invalid")
		{
			customCheck = function;
			customMessage = message;
			return this;
		}
	
		[EmmyDoc("Also include notes that passes the provided constraint.")]
		public EventSelectionConstraint Union(EventSelectionConstraint constraint)
		{
			unionWith = constraint;
			return this;
		}
	
		[EmmyDoc("Get the constraint description.")]
		public string GetConstraintDescription()
		{
			string description;
			switch (inputType)
			{
				case EventType.Any:
					description = "Must select any notes";
					break;
				case EventType.Tap:
					description = "Must select tap notes";
					break;
				case EventType.Hold:
					description = "Must select hold notes";
					break;
				case EventType.Arc:
					description = "Must select arc or trace notes";
					break;
				case EventType.SolidArc:
					description = "Must select arc notes";
					break;
				case EventType.VoidArc:
					description = "Must select trace notes";
					break;
				case EventType.ArcTap:
					description = "Must select arctap notes";
					break;
				case EventType.Timing:
					description = "Must select timing events";
					break;
				case EventType.Camera:
					description = "Must select camera events";
					break;
				case EventType.Scenecontrol:
					description = "Must select scenecontrol events";
					break;
				case EventType.Floor:
					description = "Must select tap or hold notes";
					break;
				case EventType.Sky:
					description = "Must select arc, trace or arctap notes";
					break;
				case EventType.Short:
					description = "Must select tap or arctap notes";
					break;
				case EventType.Long:
					description = "Must select hold, arc or trace notes";
					break;
				case EventType.Judgeable:
					description = "Must select tap, hold, arc or arctap notes";
					break;
				default:
					description = "";
					break;
			}
	
			if (timingGroup.HasValue)
			{
				description += string.Format(" of timing group {0}", timingGroup);
			}
	
			if (fromTiming.HasValue && toTiming.HasValue)
			{
				description += string.Format(" with timing included in the range from {0} to {1}", fromTiming, toTiming);
			}
			else if (fromTiming.HasValue)
			{
				description += string.Format(" with timing greater than or equal to {0}", fromTiming);
			}
			else if (toTiming.HasValue)
			{
				description += string.Format(" with timing smaller than or equal to {0}", toTiming);
			}
	
			if (unionWith != null)
			{
				return description + "\nOR " + unionWith.GetConstraintDescription();
			}
	
			return description;
		}
	
		[MoonSharpHidden]
		public (bool, string) GetValidityDetail(LuaChartEvent value)
		{
			if (customCheck != null)
			{
				DynValue result = customCheck.Function.Call(new object[]
				{
					value
				});
				return (result.Boolean, customMessage);
			}
	
			string description = GetConstraintDescription();
			if (inputType == EventType.Any)
			{
				return (true, "");
			}
	
			if (timingGroup.HasValue && value.TimingGroup != timingGroup.Value)
			{
				return (false, description);
			}
	
			if (unionWith == null || !unionWith.GetValidityDetail(value).Item1)
			{
				bool typeMatches;
				switch (inputType)
				{
					case EventType.Tap:
						typeMatches = value is LuaTap;
						break;
					case EventType.Hold:
						typeMatches = value is LuaHold;
						break;
					case EventType.Arc:
						typeMatches = value is LuaArc;
						break;
					case EventType.SolidArc:
						typeMatches = value is LuaArc solidArc && !solidArc.IsTrace;
						break;
					case EventType.VoidArc:
						typeMatches = value is LuaArc voidArc && voidArc.IsTrace;
						break;
					case EventType.ArcTap:
						typeMatches = value is LuaArcTap;
						break;
					case EventType.Timing:
						typeMatches = value is LuaTiming;
						break;
					case EventType.Camera:
						typeMatches = value is LuaCamera;
						break;
					case EventType.Scenecontrol:
						typeMatches = value is LuaScenecontrol;
						break;
					case EventType.Floor:
						typeMatches = value is LuaTap || value is LuaHold;
						break;
					case EventType.Sky:
						typeMatches = value is LuaArc || value is LuaArcTap;
						break;
					case EventType.Short:
						typeMatches = value is LuaTap || value is LuaArcTap;
						break;
					case EventType.Long:
						typeMatches = value is LuaHold || value is LuaArc;
						break;
					case EventType.Judgeable:
						typeMatches = value is LuaTap
							|| value is LuaHold
							|| (value is LuaArc judgeableArc && !judgeableArc.IsTrace)
							|| value is LuaArcTap;
						break;
					default:
						typeMatches = true;
						break;
				}
	
				if (!typeMatches)
				{
					return (false, description);
				}
	
				if (fromTiming.HasValue && fromTiming.Value > value.Timing)
				{
					return (false, description);
				}
	
				if (toTiming.HasValue && value.Timing > toTiming.Value)
				{
					return (false, description);
				}
			}
	
			return (true, "");
		}
	
		[EmmyDoc("Check if an event satisfy this constraint.")]
		public bool CheckEvent(LuaChartEvent value)
		{
			return GetValidityDetail(value).Item1;
		}
	
		public EventSelectionConstraint()
		{
		}
	}
	
}