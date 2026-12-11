using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
public class RawEventsBuilder
{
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

			events.Sort((ArcEvent a, ArcEvent b) =>
			{
				if (a is LongNote longNoteA && b is LongNote longNoteB && a.Timing == b.Timing)
				{
					return longNoteA.EndTiming.CompareTo(longNoteB.EndTiming);
				}

				if (a is CameraEvent cameraA && b is CameraEvent cameraB && a.Timing == b.Timing)
				{
					return cameraA.Duration.CompareTo(cameraB.Duration);
				}

				if (a.Timing == b.Timing)
				{
					return GetImportance(a).CompareTo(GetImportance(b));
				}

				return a.Timing.CompareTo(b.Timing);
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

	private int GetImportance(ArcEvent a)
	{
		if (a is TimingEvent)
		{
			return 0;
		}

		if (a is IncludeEvent)
		{
			return 1;
		}

		if (a is FragmentEvent)
		{
			return 2;
		}

		if (a is Tap)
		{
			return 3;
		}

		if (a is Hold)
		{
			return 4;
		}

		if (a is Arc)
		{
			return 5;
		}

		if (a is CameraEvent)
		{
			return 6;
		}

		if (a is ScenecontrolEvent)
		{
			return 7;
		}

		return 8;
	}
}
