using System.Collections.Generic;
using System.Linq;
using ArcCreate.ChartFormat;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Parsed chart produced from a ChartReader: holds per-timing-group events plus global camera and scenecontrol events, with mirror-note transformation applied during construction.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class ArcChart
	{
		/// <summary>Audio-to-chart offset in milliseconds, copied into GameplayData on load.</summary>
		public int AudioOffset { get; private set; }
	
		/// <summary>Density factor controlling how many beatline timing points are displayed.</summary>
		public float TimingPointDensity { get; private set; }
	
		/// <summary>Number of timing groups declared in the source chart.</summary>
		public int TotalTimingGroups { get; private set; }
	
		/// <summary>Per-timing-group note, timing, and reference events, indexed by group number.</summary>
		public List<ChartTimingGroup> TimingGroups { get; private set; }
	
		/// <summary>Camera events shared across all timing groups.</summary>
		public List<CameraEvent> Cameras { get; private set; }
	
		/// <summary>Scenecontrol events shared across all timing groups.</summary>
		public List<ScenecontrolEvent> SceneControls { get; private set; }
	
		/// <summary>Converts raw chart events into structured event objects and mirrors notes and cameras when the MirrorNotes setting is enabled, skipping groups marked IgnoreMirror.</summary>
		public ArcChart(ChartReader reader)
		{
			Cameras = new List<CameraEvent>();
			SceneControls = new List<ScenecontrolEvent>();
	
			AudioOffset = reader.AudioOffset;
			TotalTimingGroups = reader.TimingGroups.Count;
			TimingPointDensity = reader.TimingPointDensity;
	
			TimingGroups = reader.TimingGroups.Select(prop => new ChartTimingGroup
			{
				Taps = new List<Tap>(),
				Holds = new List<Hold>(),
				Arcs = new List<Arc>(),
				ArcTaps = new List<ArcTap>(),
				Timings = new List<TimingEvent>(),
				ReferenceEvents = new List<ArcEvent>(),
				Properties = prop
			}).ToList();
	
			foreach (RawEvent rawEvent in reader.Events)
			{
				switch (rawEvent.Type)
				{
					case RawEventType.Timing:
					{
						RawTiming rawTiming = (RawTiming)rawEvent;
						TimingEvent timingEvent = new TimingEvent
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							Bpm = rawTiming.Bpm,
							Divisor = rawTiming.Divisor
						};
						TimingGroups[rawEvent.TimingGroup].Timings.Add(timingEvent);
						break;
					}
	
					case RawEventType.Tap:
					{
						RawTap rawTap = (RawTap)rawEvent;
						Tap tap = new Tap
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							Lane = rawTap.Lane
						};
						TimingGroups[rawEvent.TimingGroup].Taps.Add(tap);
						break;
					}
	
					case RawEventType.Hold:
					{
						RawHold rawHold = (RawHold)rawEvent;
						Hold hold = new Hold
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							EndTiming = rawHold.EndTiming,
							Lane = rawHold.Lane
						};
						TimingGroups[rawEvent.TimingGroup].Holds.Add(hold);
						break;
					}
	
					case RawEventType.Arc:
					{
						RawArc rawArc = (RawArc)rawEvent;
						Arc arc = new Arc
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							EndTiming = rawArc.EndTiming,
							XStart = rawArc.XStart,
							XEnd = rawArc.XEnd,
							YStart = rawArc.YStart,
							YEnd = rawArc.YEnd,
							Color = rawArc.Color,
							IsTrace = rawArc.IsTrace,
							LineType = rawArc.LineType.ToArcLineType(),
							Sfx = rawArc.Sfx,
							ArcResolutionMultiplier = rawArc.ArcResolutionMultiplier
						};
						if (rawArc.ArcTaps != null)
						{
							foreach (RawArcTap rawArcTap in rawArc.ArcTaps)
							{
								ArcTap arcTap = new ArcTap
								{
									Timing = rawArcTap.Timing,
									Arc = arc,
									Width = rawArcTap.Width,
									TimingGroup = rawEvent.TimingGroup
								};
								TimingGroups[rawEvent.TimingGroup].ArcTaps.Add(arcTap);
							}
						}
						TimingGroups[rawEvent.TimingGroup].Arcs.Add(arc);
						break;
					}
	
					case RawEventType.Camera:
					{
						RawCamera rawCamera = (RawCamera)rawEvent;
						CameraEvent cameraEvent = new CameraEvent
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							Move = rawCamera.Move,
							Rotate = rawCamera.Rotate,
							CameraType = rawCamera.CameraType.ToCameraType(),
							Duration = rawCamera.Duration
						};
						Cameras.Add(cameraEvent);
						break;
					}
	
					case RawEventType.SceneControl:
					{
						RawSceneControl rawSceneControl = (RawSceneControl)rawEvent;
						ScenecontrolEvent scenecontrolEvent = new ScenecontrolEvent
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							Typename = rawSceneControl.SceneControlTypeName,
							Arguments = rawSceneControl.Arguments
						};
						SceneControls.Add(scenecontrolEvent);
						break;
					}
	
					case RawEventType.Include:
					{
						RawInclude rawInclude = (RawInclude)rawEvent;
						IncludeEvent includeEvent = new IncludeEvent
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							File = rawInclude.File
						};
						TimingGroups[rawEvent.TimingGroup].ReferenceEvents.Add(includeEvent);
						break;
					}
	
					case RawEventType.Fragment:
					{
						RawFragment rawFragment = (RawFragment)rawEvent;
						FragmentEvent fragmentEvent = new FragmentEvent
						{
							TimingGroup = rawEvent.TimingGroup,
							Timing = rawEvent.Timing,
							File = rawFragment.File
						};
						TimingGroups[rawEvent.TimingGroup].ReferenceEvents.Add(fragmentEvent);
						break;
					}
				}
			}
	
			if (!Settings.MirrorNotes.Value)
			{
				return;
			}
	
			foreach (ChartTimingGroup timingGroup in TimingGroups)
			{
				if (timingGroup.Properties.IgnoreMirror)
				{
					continue;
				}
	
				foreach (Tap tap in timingGroup.Taps)
				{
					tap.Lane = 5f - tap.Lane;
				}
	
				foreach (Hold hold in timingGroup.Holds)
				{
					hold.Lane = 5f - hold.Lane;
				}
	
				foreach (Arc arc in timingGroup.Arcs)
				{
					arc.XStart = 1f - arc.XStart;
					arc.XEnd = 1f - arc.XEnd;
					if (arc.Color == 0)
					{
						arc.Color = 1;
					}
					else if (arc.Color == 1)
					{
						arc.Color = 0;
					}
				}
			}
	
			foreach (CameraEvent cameraEvent in Cameras)
			{
				if (!TimingGroups[cameraEvent.TimingGroup].Properties.IgnoreMirror)
				{
					cameraEvent.Move = new Vector3(-cameraEvent.Move.x, cameraEvent.Move.y, cameraEvent.Move.z);
					cameraEvent.Rotate = new Vector3(-cameraEvent.Rotate.x, cameraEvent.Rotate.y, -cameraEvent.Rotate.z);
				}
			}
		}
	}
	
}