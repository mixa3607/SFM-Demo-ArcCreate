using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Lua;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing macro API that constructs chart event data and queries or selects events, grouping results by event type key.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	[EmmySingleton]
	public class Event
	{
		[EmmyDoc("Create an arc event data.")]
		public static LuaArc Arc(float timing, float startX, float startY, float endTiming, float endX, float endY, bool isTrace = false, int color = 0, [EmmyChoice(new string[] { "b", "s", "si", "so", "sisi", "soso", "siso", "sosi" })] string type = "s", int timingGroup = 0, string sfx = "none", float arcResolutionMultiplier = 1f)
		{
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaArc luaArc = new LuaArc
			{
				Timing = timing,
				EndTiming = endTiming,
				StartXY = new XY(startX, startY),
				EndXY = new XY(endX, endY),
				Color = color,
				IsTrace = isTrace,
				ArcType = type.ToArcLineType(),
				Sfx = sfx,
				TimingGroup = timingGroup,
				ArcResolutionMultiplier = arcResolutionMultiplier
			};
			return luaArc;
		}
	
		[EmmyDoc("Create an arc event data.")]
		public static LuaArc Arc(float timing, XY startXY, float endTiming, XY endXY, bool isTrace = false, int color = 0, [EmmyChoice(new string[] { "b", "s", "si", "so", "sisi", "soso", "siso", "sosi" })] string type = "s", int timingGroup = 0, string sfx = "none", float arcResolutionMultiplier = 1f)
		{
			return Arc(timing, startXY.X, startXY.Y, endTiming, endXY.X, endXY.Y, isTrace, color, type, timingGroup, sfx, arcResolutionMultiplier);
		}
	
		[EmmyDoc("Create a tap event data.")]
		public static LuaTap Tap(int timing, float lane, int timingGroup = 0)
		{
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaTap luaTap = new LuaTap
			{
				Timing = timing,
				Lane = lane,
				TimingGroup = timingGroup
			};
			return luaTap;
		}
	
		[EmmyDoc("Create a hold event data.")]
		public static LuaHold Hold(int timing, int endTiming, float lane, int timingGroup = 0)
		{
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaHold luaHold = new LuaHold
			{
				Timing = timing,
				EndTiming = endTiming,
				Lane = lane,
				TimingGroup = timingGroup
			};
			return luaHold;
		}
	
		[EmmyDoc("Create an arctap event data.")]
		public static LuaArcTap ArcTap(int timing, LuaArc arc, float width)
		{
			LuaArcTap luaArcTap = new LuaArcTap
			{
				Timing = timing,
				Arc = arc,
				Width = width
			};
			return luaArcTap;
		}
	
		[EmmyDoc("Create an arctap event data.")]
		public static LuaArcTap Arctap(int timing, LuaArc arc, float width)
		{
			return ArcTap(timing, arc, width);
		}
	
		[EmmyDoc("Create a timing event data.")]
		public static LuaTiming Timing(int timing, float bpm, float divisor, int timingGroup = 0)
		{
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaTiming luaTiming = new LuaTiming
			{
				Timing = timing,
				Bpm = bpm,
				Divisor = divisor,
				TimingGroup = timingGroup
			};
			return luaTiming;
		}
	
		[EmmyDoc("Create a camera event data.")]
		public static LuaCamera Camera(int timing, XYZ move, XYZ rotate, [EmmyChoice(new string[] { "l", "qi", "qo", "reset", "s" })] string type = "reset", int duration = 1, int timingGroup = 0)
		{
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaCamera luaCamera = new LuaCamera
			{
				Timing = timing,
				Move = move,
				Rotate = rotate,
				CameraType = type.ToCameraType(),
				Duration = duration,
				TimingGroup = timingGroup
			};
			return luaCamera;
		}
	
		[EmmyDoc("Create a camera event data.")]
		public static LuaCamera Camera(int timing, float x = 0f, float y = 0f, float z = 0f, float rx = 0f, float ry = 0f, float rz = 0f, [EmmyChoice(new string[] { "l", "qi", "qo", "reset", "s" })] string type = "reset", int duration = 1, int timingGroup = 0)
		{
			XYZ move = new XYZ(x, y, z);
			XYZ rotate = new XYZ(rx, ry, rz);
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaCamera luaCamera = new LuaCamera
			{
				Timing = timing,
				Move = move,
				Rotate = rotate,
				CameraType = type.ToCameraType(),
				Duration = duration,
				TimingGroup = timingGroup
			};
			return luaCamera;
		}
	
		/// <summary>Builds a scenecontrol event, coercing each Lua argument to a string unless it reads as a non-zero number, in which case it becomes a float.</summary>
		[EmmyDoc("Create a scenecontrol event data.")]
		public static LuaScenecontrol Scenecontrol(int timing, string type, int timingGroup, params DynValue[] args)
		{
			object[] convertedArgs = args.Select<DynValue, object>(argValue =>
			{
				if (argValue.Number == 0 && argValue.String != "0")
				{
					return argValue.String;
				}
				Debug.Log(0);
				return (float)argValue.Number;
			}).ToArray();
			if (timingGroup >= Services.Gameplay.Chart.TimingGroups.Count || timingGroup < 0)
			{
				throw new Exception("Invalid timingGroup value");
			}
			LuaScenecontrol luaScenecontrol = new LuaScenecontrol
			{
				Timing = timing,
				Type = type,
				Args = convertedArgs,
				TimingGroup = timingGroup
			};
			return luaScenecontrol;
		}
	
		[EmmyDoc("Create a timing group object. Properties are defined with a string whose format is the same as .aff chart format.You must use LuaTimingGroup.save() in order to add this timing group to the chart.")]
		public static LuaTimingGroup CreateTimingGroup(string properties = "")
		{
			RawTimingGroup raw = RawTimingGroup.Parse(properties).UnwrapOrElse((ChartError chartError) => throw new Exception(chartError.Message));
			raw.File = Services.Gameplay.Chart.GetTimingGroup(0).GroupProperties.FileName;
			LuaTimingGroup luaTimingGroup = new LuaTimingGroup();
			luaTimingGroup.SetProperties(raw);
			return luaTimingGroup;
		}
	
		[EmmyDoc("Deprecated, use Event.CreateTimingGroup() instead. Create a timing group object. Properties are defined with a string whose format is the same as .aff chart format.")]
		public static LuaTimingGroup CreateTimingGroupProperty(string properties = "")
		{
			return CreateTimingGroup(properties);
		}
	
		[EmmyDoc("Deprecated. This method does not support the latest timing group properties, use Event.CreateTimingGroup() instead.Create a timing group object. Properties are defined with a table.")]
		public static LuaTimingGroup CreateTimingGroupProperty(Dictionary<string, DynValue> properties)
		{
			string name = null;
			bool noInput = false;
			bool noClip = false;
			bool noHeightIndicator = false;
			bool noShadow = false;
			bool noHead = false;
			bool noArcCap = false;
			bool fadingHolds = false;
			bool sloppyJudgement = false;
			bool earlyJudgement = false;
			float arcResolution = 1f;
			float angleX = 0f;
			float angleY = 0f;
			string side = "none";
			string file = Services.Gameplay.Chart.GetTimingGroup(0).GroupProperties.FileName;
			foreach (KeyValuePair<string, DynValue> property in properties)
			{
				DynValue value = property.Value;
				switch (property.Key.ToLower())
				{
				case "name":
					name = value.String;
					break;
				case "noinput":
					noInput = value.Boolean;
					break;
				case "noclip":
					noClip = value.Boolean;
					break;
				case "noheightindicator":
					noHeightIndicator = value.Boolean;
					break;
				case "noshadow":
					noShadow = value.Boolean;
					break;
				case "nohead":
					noHead = value.Boolean;
					break;
				case "noarccap":
					noArcCap = value.Boolean;
					break;
				case "fadingholds":
					fadingHolds = value.Boolean;
					break;
				case "sloppyjudge":
					sloppyJudgement = value.Boolean;
					break;
				case "earlyjudge":
					earlyJudgement = value.Boolean;
					break;
				case "arcresolution":
					arcResolution = (float)value.Number;
					break;
				case "anglex":
					angleX = (float)value.Number;
					break;
				case "angley":
					angleY = (float)value.Number;
					break;
				case "side":
					side = value.String;
					break;
				case "file":
					file = value.String;
					break;
				}
			}
			return new LuaTimingGroup
			{
				Name = name,
				NoInput = noInput,
				NoClip = noClip,
				NoHeightIndicator = noHeightIndicator,
				NoShadow = noShadow,
				NoHead = noHead,
				NoArcCap = noArcCap,
				FadingHolds = fadingHolds,
				SloppyJudgement = sloppyJudgement,
				EarlyJudgement = earlyJudgement,
				ArcResolution = arcResolution,
				AngleX = angleX,
				AngleY = angleY,
				Side = side,
				File = file
			};
		}
	
		[EmmyDoc("Not recommended, use LuaTimingGroup.save() instead. Add a timing group to the current chart.")]
		public static void AddTimingGroup(LuaTimingGroup properties = null)
		{
			int group = Services.Gameplay.Chart.TimingGroups.Count;
			TimingGroup timingGroup = Services.Gameplay.Chart.GetTimingGroup(group);
			if (properties != null)
			{
				RawTimingGroup raw = properties.ToProperty();
				timingGroup.SetProperties(raw);
			}
		}
	
		[EmmyDoc("Not recommended, use LuaTimingGroup.save() instead. Change an existing timing group's properties. Properties are defined with a property string, similar to that of .aff chart format")]
		public static void SetTimingGroupProperty(int group, LuaTimingGroup properties = null)
		{
			if (group != 0)
			{
				TimingGroup timingGroup = Services.Gameplay.Chart.GetTimingGroup(group);
				RawTimingGroup raw = properties.ToProperty();
				timingGroup.SetProperties(raw);
			}
		}
	
		[EmmyDoc("Get the n-th timing group of the current chart.")]
		public static LuaTimingGroup GetTimingGroup(int group)
		{
			TimingGroup timingGroup = Services.Gameplay.Chart.GetTimingGroup(group);
			RawTimingGroup raw = timingGroup.GroupProperties.ToRaw();
			LuaTimingGroup luaTimingGroup = new LuaTimingGroup();
			luaTimingGroup.SetProperties(raw);
			luaTimingGroup.Instance = timingGroup;
			return luaTimingGroup;
		}
	
		[EmmyDoc("Get the current note selection. If a constraint is provided, then only notes that fit the constraint is returned.")]
		public static EventSelectionRequest GetCurrentSelection(EventSelectionConstraint constraint = null)
		{
			Dictionary<string, List<LuaChartEvent>> result = ConvertAll(Services.Selection.SelectedNotes);
			EventSelectionRequest request;
			if (constraint != null)
			{
				Dictionary<string, List<LuaChartEvent>> filtered = new Dictionary<string, List<LuaChartEvent>>();
				foreach (string key in result.Keys)
				{
					filtered.Add(key, result[key].Where((LuaChartEvent luaEvent) => constraint.GetValidityDetail(luaEvent).Item1).ToList());
				}
				request = new EventSelectionRequest
				{
					Result = filtered
				};
			}
			else
			{
				request = new EventSelectionRequest
				{
					Result = result
				};
			}
			request.Complete = true;
			return request;
		}
	
		[EmmyDoc("Set the selections to the provided notes. Non-selectable events (such as timing events) are ignored.")]
		public static void SetSelection(Table notes)
		{
			List<Note> selectedNotes = new List<Note>();
			foreach (DynValue value in notes.Values)
			{
				LuaChartEvent luaChartEvent = value.ToObject<LuaChartEvent>();
				if (luaChartEvent.Instance is Note note)
				{
					selectedNotes.Add(note);
				}
			}
			Services.Selection.SetSelection(selectedNotes);
		}
	
		[EmmyDoc("Query for all notes. If a constraint is provided, then only notes that fit the constraint is returned.")]
		public static EventSelectionRequest Query(EventSelectionConstraint constraint = null)
		{
			List<ArcEvent> events = new List<ArcEvent>();
			events.AddRange(Services.Gameplay.Chart.GetAll<Tap>());
			events.AddRange(Services.Gameplay.Chart.GetAll<Hold>());
			events.AddRange(Services.Gameplay.Chart.GetAll<Arc>());
			events.AddRange(Services.Gameplay.Chart.GetAll<ArcTap>());
			events.AddRange(Services.Gameplay.Chart.GetAll<TimingEvent>());
			events.AddRange(Services.Gameplay.Chart.GetAll<CameraEvent>());
			events.AddRange(Services.Gameplay.Chart.GetAll<ScenecontrolEvent>());
			Dictionary<string, List<LuaChartEvent>> result = ConvertAll(events);
			EventSelectionRequest request;
			if (constraint != null)
			{
				Dictionary<string, List<LuaChartEvent>> filtered = new Dictionary<string, List<LuaChartEvent>>();
				foreach (string key in result.Keys)
				{
					filtered.Add(key, result[key].Where((LuaChartEvent luaEvent) => constraint.GetValidityDetail(luaEvent).Item1).ToList());
				}
				request = new EventSelectionRequest
				{
					Result = filtered
				};
			}
			else
			{
				request = new EventSelectionRequest
				{
					Result = result
				};
			}
			request.Complete = true;
			return request;
		}
	
		/// <summary>Converts chart events into Lua wrappers bucketed under fixed keys "tap", "hold", "arc", "arctap", "timing", "camera" and "scenecontrol", reusing one LuaArc per arc.</summary>
		[MoonSharpHidden]
		public static Dictionary<string, List<LuaChartEvent>> ConvertAll(IEnumerable<ArcEvent> events)
		{
			Dictionary<string, List<LuaChartEvent>> result = new Dictionary<string, List<LuaChartEvent>>
			{
				{
					"tap",
					new List<LuaChartEvent>()
				},
				{
					"hold",
					new List<LuaChartEvent>()
				},
				{
					"arc",
					new List<LuaChartEvent>()
				},
				{
					"arctap",
					new List<LuaChartEvent>()
				},
				{
					"timing",
					new List<LuaChartEvent>()
				},
				{
					"camera",
					new List<LuaChartEvent>()
				},
				{
					"scenecontrol",
					new List<LuaChartEvent>()
				}
			};
			Dictionary<Arc, LuaArc> arcMap = new Dictionary<Arc, LuaArc>();
			List<ArcEvent> sortedNotes = events.ToList();
			sortedNotes.Sort((ArcEvent left, ArcEvent right) => left.Timing.CompareTo(right.Timing));
			foreach (ArcEvent arcEvent in sortedNotes)
			{
				if (arcEvent is Arc arc)
				{
					LuaArc luaArc = Arc(arc.Timing, arc.XStart, arc.YStart, arc.EndTiming, arc.XEnd, arc.YEnd, arc.IsTrace, arc.Color, arc.LineType.ToLineTypeString(), arc.TimingGroup, arc.Sfx, arc.ArcResolutionMultiplier);
					luaArc.SetInstance(arc);
					result["arc"].Add(luaArc);
					arcMap.Add(arc, luaArc);
				}
			}
			foreach (ArcEvent arcEvent2 in sortedNotes)
			{
				if (arcEvent2 is Tap tap)
				{
					LuaTap luaTap = Tap(tap.Timing, tap.Lane, tap.TimingGroup);
					luaTap.SetInstance(tap);
					result["tap"].Add(luaTap);
				}
				else if (arcEvent2 is Hold hold)
				{
					LuaHold luaHold = Hold(hold.Timing, hold.EndTiming, hold.Lane, hold.TimingGroup);
					luaHold.SetInstance(hold);
					result["hold"].Add(luaHold);
				}
				else if (arcEvent2 is ArcTap arcTap)
				{
					LuaArc luaArc2;
					if (arcMap.Keys.Contains(arcTap.Arc))
					{
						luaArc2 = arcMap[arcTap.Arc];
					}
					else
					{
						Arc arc2 = arcTap.Arc;
						luaArc2 = Arc(arc2.Timing, arc2.XStart, arc2.YStart, arc2.EndTiming, arc2.XEnd, arc2.YEnd, arc2.IsTrace, arc2.Color, arc2.LineType.ToLineTypeString(), arc2.TimingGroup, arc2.Sfx);
						arcMap.Add(arc2, luaArc2);
					}
					LuaArcTap luaArcTap = ArcTap(arcTap.Timing, luaArc2, arcTap.Width);
					luaArcTap.SetInstance(arcTap);
					result["arctap"].Add(luaArcTap);
				}
				else if (arcEvent2 is TimingEvent timingEvent)
				{
					LuaTiming luaTiming = Timing(timingEvent.Timing, timingEvent.Bpm, timingEvent.Divisor, timingEvent.TimingGroup);
					luaTiming.SetInstance(timingEvent);
					result["timing"].Add(luaTiming);
				}
				else if (arcEvent2 is CameraEvent cameraEvent)
				{
					LuaCamera luaCamera = Camera(cameraEvent.Timing, cameraEvent.Move.x, cameraEvent.Move.y, cameraEvent.Move.z, cameraEvent.Rotate.x, cameraEvent.Rotate.y, cameraEvent.Rotate.z, cameraEvent.CameraType.ToCameraString(), cameraEvent.Duration, cameraEvent.TimingGroup);
					luaCamera.SetInstance(cameraEvent);
					result["camera"].Add(luaCamera);
				}
				else if (arcEvent2 is ScenecontrolEvent scenecontrolEvent)
				{
					LuaScenecontrol luaScenecontrol = new LuaScenecontrol
					{
						Timing = scenecontrolEvent.Timing,
						Type = scenecontrolEvent.Typename,
						TimingGroup = scenecontrolEvent.TimingGroup,
						Args = scenecontrolEvent.Arguments.ToArray()
					};
					luaScenecontrol.SetInstance(scenecontrolEvent);
					result["scenecontrol"].Add(luaScenecontrol);
				}
			}
			return result;
		}
	}
	
}