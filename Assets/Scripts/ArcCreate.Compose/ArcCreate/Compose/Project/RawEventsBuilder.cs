using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Project
{
	/// <summary>Gathers all chart events for matching timing groups and converts them into serializable raw events for chart writing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class RawEventsBuilder
	{
		/// <summary>Collects timing groups (optionally filtered by file and editability), sorts their events by timing, and maps them to raw events.</summary>
		public List<(RawTimingGroup, IEnumerable<RawEvent>)> GetEvents(string filterForFile = null, bool requireEditable = true)
		{
			List<(RawTimingGroup, IEnumerable<RawEvent>)> result = new List<(RawTimingGroup, IEnumerable<RawEvent>)>();
	
			foreach (TimingGroup tg in Services.Gameplay.Chart.TimingGroups)
			{
				if (filterForFile != null && tg.GroupProperties.FileName != filterForFile)
				{
					continue;
				}
	
				if (requireEditable && !tg.GroupProperties.Editable)
				{
					continue;
				}
	
				RawTimingGroup rawGroup = tg.GroupProperties.ToRaw();
	
				List<ArcEvent> events = new List<ArcEvent>();
				events.AddRange(tg.GetEventType<Tap>());
				events.AddRange(tg.GetEventType<Hold>());
				events.AddRange(tg.GetEventType<Arc>());
				events.AddRange(tg.GetEventType<TimingEvent>());
				events.AddRange(Services.Gameplay.Chart.GetAll<CameraEvent>().Where(cam => cam.TimingGroup == tg.GroupNumber));
				events.AddRange(Services.Gameplay.Chart.GetAll<ScenecontrolEvent>().Where(sc => sc.TimingGroup == tg.GroupNumber));
	
				if (tg.ReferenceEvents != null)
				{
					events.AddRange(tg.ReferenceEvents);
				}
	
				events.Sort((ArcEvent eventA, ArcEvent eventB) =>
				{
					if (eventA is LongNote longNoteA && eventB is LongNote longNoteB && eventA.Timing == eventB.Timing)
					{
						return longNoteA.EndTiming.CompareTo(longNoteB.EndTiming);
					}
	
					if (eventA is CameraEvent cameraA && eventB is CameraEvent cameraB && eventA.Timing == eventB.Timing)
					{
						return cameraA.Duration.CompareTo(cameraB.Duration);
					}
	
					if (eventA.Timing == eventB.Timing)
					{
						return GetImportance(eventA).CompareTo(GetImportance(eventB));
					}
	
					return eventA.Timing.CompareTo(eventB.Timing);
				});
	
				IEnumerable<RawEvent> rawEvents = events.Select<ArcEvent, RawEvent>((ArcEvent ev) =>
				{
					if (ev is TimingEvent timingEvent)
					{
						return new RawTiming
						{
							Type = RawEventType.Timing,
							Timing = ev.Timing,
							TimingGroup = ev.TimingGroup,
							Bpm = timingEvent.Bpm,
							Divisor = timingEvent.Divisor
						};
					}
	
					if (ev is Tap tap)
					{
						return new RawTap
						{
							Type = RawEventType.Tap,
							Timing = ev.Timing,
							TimingGroup = ev.TimingGroup,
							Lane = tap.Lane
						};
					}
	
					if (ev is Hold hold)
					{
						return new RawHold
						{
							Type = RawEventType.Hold,
							Timing = ev.Timing,
							EndTiming = hold.EndTiming,
							TimingGroup = ev.TimingGroup,
							Lane = hold.Lane
						};
					}
	
					if (ev is Arc arc)
					{
						IEnumerable<RawArcTap> arcTaps = Services.Gameplay.Chart.GetAll<ArcTap>()
							.Where((ArcTap at) => at.Arc == arc)
							.Select((ArcTap at) => new RawArcTap
							{
								Type = RawEventType.ArcTap,
								Timing = at.Timing,
								TimingGroup = arc.TimingGroup,
								Width = at.Width
							});
	
						return new RawArc
						{
							Type = RawEventType.Arc,
							Timing = arc.Timing,
							EndTiming = arc.EndTiming,
							TimingGroup = arc.TimingGroup,
							Color = arc.Color,
							IsTrace = arc.IsTrace,
							LineType = ArcLineTypeConvert.ToLineTypeString(arc.LineType),
							XEnd = arc.XEnd,
							XStart = arc.XStart,
							YEnd = arc.YEnd,
							YStart = arc.YStart,
							Sfx = arc.Sfx,
							ArcResolutionMultiplier = arc.ArcResolutionMultiplier,
							ArcTaps = arcTaps.ToList()
						};
					}
	
					if (ev is CameraEvent cameraEvent)
					{
						return new RawCamera
						{
							Type = RawEventType.Camera,
							TimingGroup = ev.TimingGroup,
							Timing = ev.Timing,
							Move = cameraEvent.Move,
							Rotate = cameraEvent.Rotate,
							CameraType = CameraTypeConvert.ToCameraString(cameraEvent.CameraType),
							Duration = cameraEvent.Duration
						};
					}
	
					if (ev is ScenecontrolEvent scenecontrolEvent)
					{
						return new RawSceneControl
						{
							Type = RawEventType.SceneControl,
							Timing = ev.Timing,
							TimingGroup = ev.TimingGroup,
							SceneControlTypeName = scenecontrolEvent.Typename,
							Arguments = scenecontrolEvent.Arguments
						};
					}
	
					if (ev is IncludeEvent includeEvent)
					{
						return new RawInclude
						{
							Type = RawEventType.Include,
							Timing = ev.Timing,
							TimingGroup = ev.TimingGroup,
							File = includeEvent.File
						};
					}
	
					if (ev is FragmentEvent fragmentEvent)
					{
						return new RawFragment
						{
							Type = RawEventType.Fragment,
							Timing = ev.Timing,
							TimingGroup = ev.TimingGroup,
							File = fragmentEvent.File
						};
					}
	
					return null;
				});
	
				result.Add((rawGroup, rawEvents.ToList()));
			}
	
			return result;
		}
	
		/// <summary>Returns the ordering priority used to break ties between events sharing the same timing, from timing events (0) to unknown types (8).</summary>
		private int GetImportance(ArcEvent arcEvent)
		{
			if (arcEvent is TimingEvent)
			{
				return 0;
			}
	
			if (arcEvent is IncludeEvent)
			{
				return 1;
			}
	
			if (arcEvent is FragmentEvent)
			{
				return 2;
			}
	
			if (arcEvent is Tap)
			{
				return 3;
			}
	
			if (arcEvent is Hold)
			{
				return 4;
			}
	
			if (arcEvent is Arc)
			{
				return 5;
			}
	
			if (arcEvent is CameraEvent)
			{
				return 6;
			}
	
			if (arcEvent is ScenecontrolEvent)
			{
				return 7;
			}
	
			return 8;
		}
	}
	
}