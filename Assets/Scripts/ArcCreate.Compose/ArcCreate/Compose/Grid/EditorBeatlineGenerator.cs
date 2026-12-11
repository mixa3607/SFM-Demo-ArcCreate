using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Generates beatlines for the editor timing grid, spacing them by timing-event BPM and global beatline density, and coloring them by density-tier settings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class EditorBeatlineGenerator : IBeatlineGenerator
	{
		private readonly List<BeatlineColorSetting> beatlineColorSettings;
	
		private readonly Color defaultColor;
	
		private readonly Color barColor;
	
		public EditorBeatlineGenerator(List<BeatlineColorSetting> beatlineColorSettings, Color defaultColor, Color barColor)
		{
			this.beatlineColorSettings = beatlineColorSettings;
			beatlineColorSettings.Sort((BeatlineColorSetting left, BeatlineColorSetting right) => left.Density.CompareTo(right.Density));
			this.defaultColor = defaultColor;
			this.barColor = barColor;
		}
	
		public IEnumerable<Beatline> Generate(TimingGroup tg, int audioLength)
		{
			List<TimingEvent> timings = tg.Timings;
			int i = 0;
			while (i < timings.Count - 1)
			{
				TimingEvent currentTiming = timings[i];
				int limit = timings[i + 1].Timing;
				if (currentTiming.Bpm > Settings.GridBpmLimit.Value)
				{
					i++;
					continue;
				}
	
				float divisor = currentTiming.Divisor < 0f ? 0f : currentTiming.Divisor;
				double distanceBetweenTwoLine;
				if (currentTiming.Bpm * Values.BeatlineDensity.Value == 0f)
				{
					distanceBetweenTwoLine = double.MaxValue;
				}
				else
				{
					distanceBetweenTwoLine = 60000f / Mathf.Abs(currentTiming.Bpm) / Values.BeatlineDensity.Value;
				}
				distanceBetweenTwoLine = Math.Max(distanceBetweenTwoLine, 1.0);
	
				int count = 0;
				double timing = currentTiming.Timing;
				while (limit > timing)
				{
					Color color = ResolveColor(count, divisor, Values.BeatlineDensity.Value);
					int roundedTiming = (int)Math.Round(timing);
					yield return new Beatline(roundedTiming, tg, tg.GetFloorPosition(roundedTiming), Values.EditorBeatlineThickness, color);
					count++;
					timing = count * distanceBetweenTwoLine + currentTiming.Timing;
				}
				i++;
			}
	
			TimingEvent lastTiming = timings[timings.Count - 1];
			if (lastTiming.Bpm > Settings.GridBpmLimit.Value)
			{
				yield break;
			}
	
			float lastDivisor = lastTiming.Divisor < 0f ? 0f : lastTiming.Divisor;
			double lastDistanceBetweenTwoLine;
			if (lastTiming.Bpm * Values.BeatlineDensity.Value == 0f)
			{
				lastDistanceBetweenTwoLine = double.MaxValue;
			}
			else
			{
				lastDistanceBetweenTwoLine = 60000f / Mathf.Abs(lastTiming.Bpm) / Values.BeatlineDensity.Value;
			}
			lastDistanceBetweenTwoLine = Math.Max(lastDistanceBetweenTwoLine, 1.0);
	
			int lastCount = 0;
			double lastTimingPosition = lastTiming.Timing;
			while (audioLength >= lastTimingPosition)
			{
				Color color = ResolveColor(lastCount, lastDivisor, Values.BeatlineDensity.Value);
				int roundedTiming = (int)Math.Round(lastTimingPosition);
				yield return new Beatline(roundedTiming, tg, tg.GetFloorPosition(roundedTiming), Values.EditorBeatlineThickness, color);
				lastCount++;
				lastTimingPosition = lastCount * lastDistanceBetweenTwoLine + lastTiming.Timing;
			}
		}
	
		/// <summary>Picks the beatline color: bar color for bar-aligned counts, the matching density setting's color next, and the default color otherwise.</summary>
		private Color ResolveColor(int count, float divisor, float beatlineDensity)
		{
			if (count % (divisor * beatlineDensity) == 0f)
			{
				return barColor;
			}
	
			foreach (BeatlineColorSetting setting in beatlineColorSettings)
			{
				if (count % (beatlineDensity / setting.Density) == 0f)
				{
					return setting.Color;
				}
			}
	
			return defaultColor;
		}
	}
	
}