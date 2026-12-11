using System;
using System.Collections.Generic;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Draws timing ruler ticks over the waveform by pooling Tick prefabs for the beats, bars, or timing events visible in the current timeline view.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class TicksDisplay : MonoBehaviour
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private GameObject tickPrefab;
	
		[SerializeField]
		private RectTransform tickParent;
	
		/// <summary>Number of Tick prefabs pre-allocated in the pool at startup.</summary>
		[SerializeField]
		private int tickCapacity;
	
		/// <summary>Minimum pixel gap between neighboring ticks; falling below it makes the display try coarser spacing.</summary>
		[SerializeField]
		private float minDistBetweenTicks = 200f;
	
		/// <summary>Timings of all timing events in the editing timing group, used as the always-visible fallback.</summary>
		private readonly List<int> timingEventsTiming;
	
		/// <summary>Beat subdivision timings per BPM segment, the preferred tick set.</summary>
		private readonly List<int> beatsTiming;
	
		/// <summary>Bar-boundary timings per BPM segment, used when beats are too dense to show.</summary>
		private readonly List<int> barsTiming;
	
		private Pool<Tick> tickPool;
	
		private readonly List<Tick> activeTicks;
	
		/// <summary>Refreshes visible ticks, preferring beats, then coarser bar spacing, then timing events as fallback.</summary>
		public void UpdateTicks()
		{
			if (TryDisplay(beatsTiming))
			{
				return;
			}
			int skip = 1;
			while (!TryDisplay(barsTiming, skip))
			{
				skip *= 4;
				if (skip >= 1024)
				{
					TryDisplay(timingEventsTiming, 1, forced: true);
					return;
				}
			}
		}
	
		/// <summary>Renders the given timings into pooled Tick instances; returns false when spacing is below minDistBetweenTicks unless forced.</summary>
		private bool TryDisplay(List<int> timings, int skip = 1, bool forced = false)
		{
			if (timings.Count == 0)
			{
				return false;
			}
	
			int viewFromTiming = Services.Timeline.ViewFromTiming;
			int viewToTiming = Services.Timeline.ViewToTiming;
			float width = tickParent.rect.width;
			int audioOffset = gameplayData.AudioOffset.Value;
	
			int startIndex = timings.BisectLeft(viewFromTiming);
			startIndex = (int)Math.Floor((float)(startIndex / skip)) * skip;
	
			if (!forced && startIndex < timings.Count)
			{
				int viewDuration = viewToTiming - viewFromTiming;
				int offsetFromView = audioOffset - viewFromTiming;
				float previousX = float.MinValue;
				for (int i = startIndex; i < timings.Count; i += skip)
				{
					if (timings[i] + audioOffset > viewToTiming)
					{
						break;
					}
					float x = (float)(timings[i] + offsetFromView) / viewDuration * width;
					if (minDistBetweenTicks > Mathf.Abs(x - previousX))
					{
						return false;
					}
					previousX = x;
				}
			}
	
			int displayDuration = viewToTiming - viewFromTiming;
			int displayOffset = audioOffset - viewFromTiming;
			int displayedCount = 0;
			for (int i = startIndex; i < timings.Count; i += skip)
			{
				if (timings[i] + audioOffset > viewToTiming)
				{
					break;
				}
				float ratio = (float)(timings[i] + displayOffset) / displayDuration;
				Tick tick;
				if (displayedCount < activeTicks.Count)
				{
					tick = activeTicks[displayedCount];
				}
				else
				{
					tick = tickPool.Get();
					activeTicks.Add(tick);
				}
				tick.SetTick(ratio * width, timings[i]);
				displayedCount++;
			}
	
			for (int i = activeTicks.Count - 1; i >= displayedCount; i--)
			{
				tickPool.Return(activeTicks[i]);
				activeTicks.RemoveAt(i);
			}
	
			return true;
		}
	
		/// <summary>Rebuilds the beat, bar, and timing-event marker lists from the editing timing group up to the given end timing.</summary>
		private void GenerateTickData(int untilTiming)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup timingGroup = chart.GetTimingGroup(Values.EditingTimingGroup.Value);
			List<TimingEvent> timings = timingGroup.Timings;
	
			timingEventsTiming.Clear();
			beatsTiming.Clear();
			barsTiming.Clear();
	
			for (int i = 0; i < timings.Count - 1; i++)
			{
				TimingEvent timingEvent = timings[i];
				TimingEvent nextTimingEvent = timings[i + 1];
	
				timingEventsTiming.Add(timingEvent.Timing);
	
				if (Mathf.Approximately(timingEvent.Bpm, 0f))
				{
					continue;
				}
	
				if (Mathf.Abs(timingEvent.Bpm) <= Settings.GridBpmLimit.Value)
				{
					float msPerBeat = 60000f / Mathf.Abs(timingEvent.Bpm);
					float timing = timingEvent.Timing;
					float barDuration = msPerBeat * timingEvent.Divisor;
	
					while (nextTimingEvent.Timing > timing)
					{
						beatsTiming.Add(Mathf.RoundToInt(timing));
						if (msPerBeat > barDuration)
						{
							barsTiming.Add(Mathf.RoundToInt(timing));
						}
						timing += msPerBeat;
					}
	
					if (msPerBeat <= barDuration)
					{
						float barTiming = timingEvent.Timing;
						while (nextTimingEvent.Timing > barTiming)
						{
							barsTiming.Add(Mathf.RoundToInt(barTiming));
							barTiming += barDuration;
						}
					}
				}
			}
	
			TimingEvent lastTimingEvent = timings[timings.Count - 1];
			timingEventsTiming.Add(lastTimingEvent.Timing);
	
			if (!Mathf.Approximately(lastTimingEvent.Bpm, 0f) && Settings.GridBpmLimit.Value >= lastTimingEvent.Bpm)
			{
				float msPerBeat = 60000f / Mathf.Abs(lastTimingEvent.Bpm);
				float timing = lastTimingEvent.Timing;
				float barDuration = msPerBeat * lastTimingEvent.Divisor;
	
				while (untilTiming > timing)
				{
					beatsTiming.Add((int)Math.Round(timing));
					if (msPerBeat > barDuration)
					{
						barsTiming.Add((int)Math.Round(timing));
					}
					timing += msPerBeat;
				}
	
				if (barDuration >= msPerBeat)
				{
					float barTiming = lastTimingEvent.Timing;
					while (untilTiming > barTiming)
					{
						barsTiming.Add((int)Math.Round(barTiming));
						barTiming += barDuration;
					}
				}
			}
	
			if (TryDisplay(beatsTiming))
			{
				return;
			}
			int skip = 1;
			while (!TryDisplay(barsTiming, skip))
			{
				skip *= 4;
				if (skip >= 1024)
				{
					TryDisplay(timingEventsTiming, 1, forced: true);
					return;
				}
			}
		}
	
		private void Awake()
		{
			tickPool = Pools.New<Tick>("TickPool", tickPrefab, tickParent, tickCapacity);
			gameplayData.AudioClip.OnValueChange += OnAudioLoad;
			gameplayData.OnChartFileLoad += OnChartChange;
			gameplayData.OnChartTimingEdit += OnChartChange;
			gameplayData.AudioOffset.OnValueChange += OnChartChangeButCallbackHasAnInt;
			Values.EditingTimingGroup.OnValueChange += OnChartChangeButCallbackHasAnInt;
		}
	
		private void OnDestroy()
		{
			gameplayData.AudioClip.OnValueChange -= OnAudioLoad;
			gameplayData.OnChartFileLoad -= OnChartChange;
			gameplayData.OnChartTimingEdit -= OnChartChange;
			gameplayData.AudioOffset.OnValueChange -= OnChartChangeButCallbackHasAnInt;
			Values.EditingTimingGroup.OnValueChange -= OnChartChangeButCallbackHasAnInt;
		}
	
		private void OnAudioLoad(AudioClip clip)
		{
			if (clip != null)
			{
				GenerateTickData(Mathf.RoundToInt(clip.length * 1000f));
			}
		}
	
		private void OnChartChange()
		{
			AudioClip clip = gameplayData.AudioClip.Value;
			if (clip != null)
			{
				GenerateTickData(Mathf.RoundToInt(clip.length * 1000f));
			}
		}
	
		/// <summary>Refresh handler for value-change events whose int payload is intentionally ignored.</summary>
		private void OnChartChangeButCallbackHasAnInt(int notEvenUsed)
		{
			AudioClip clip = gameplayData.AudioClip.Value;
			if (clip != null)
			{
				GenerateTickData(Mathf.RoundToInt(clip.length * 1000f));
			}
		}
	
		public TicksDisplay()
		{
			timingEventsTiming = new List<int>();
			beatsTiming = new List<int>();
			barsTiming = new List<int>();
			activeTicks = new List<Tick>();
		}
	}
	
}