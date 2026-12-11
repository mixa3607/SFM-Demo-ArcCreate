using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Produces the beatlines of a timing group by spacing them according to each timing event's BPM and divisor, covering the pre-chart region, every timing interval, and the tail after the last event.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class GameplayBeatlineGenerator : IBeatlineGenerator
	{
		/// <summary>Color passed to every generated Beatline instance.</summary>
		private readonly Color beatlineColor;
	
		public GameplayBeatlineGenerator(Color beatlineColor)
		{
			this.beatlineColor = beatlineColor;
		}
	
		/// <summary>Yields beatlines from roughly 3 seconds before the chart through the audio length, skipping intervals whose BPM exceeds 10000 or whose spacing collapses to zero.</summary>
		public IEnumerable<Beatline> Generate(TimingGroup tg, int audioLength)
		{
			List<TimingEvent> timings = tg.Timings;
			TimingEvent firstTiming = timings[0];
			float start = -3000 - Settings.GlobalAudioOffset.Value - Values.ChartAudioOffset;
			double distanceBetweenTwoLine;
			if (firstTiming.Bpm <= 10000f)
			{
				if (firstTiming.Divisor * firstTiming.Bpm == 0f)
				{
					distanceBetweenTwoLine = double.MaxValue;
				}
				else
				{
					distanceBetweenTwoLine = 60000f / Mathf.Abs(firstTiming.Bpm) * firstTiming.Divisor;
				}
				distanceBetweenTwoLine = Math.Max(distanceBetweenTwoLine, 1.0);
				if (distanceBetweenTwoLine > 0)
				{
					for (int count = 0; (double)(-count) * distanceBetweenTwoLine >= start; count++)
					{
						double position = (double)(-count) * distanceBetweenTwoLine;
						int timing = (int)Math.Round(position);
						TimingEvent timingEvent = tg.GetEventAt(timing);
						double floorPosition = (double)(timing - timingEvent.Timing) * timingEvent.Bpm + timingEvent.FloorPosition;
						yield return new Beatline(timing, tg, floorPosition, Values.BeatlineThickness, beatlineColor);
					}
				}
			}
			for (int i = 0; i < timings.Count - 1; i++)
			{
				TimingEvent currentTiming = timings[i];
				int limit = timings[i + 1].Timing;
				if (currentTiming.Bpm <= 10000f)
				{
					if (currentTiming.Divisor * currentTiming.Bpm == 0f)
					{
						distanceBetweenTwoLine = double.MaxValue;
					}
					else
					{
						distanceBetweenTwoLine = 60000f / Mathf.Abs(currentTiming.Bpm) * currentTiming.Divisor;
					}
					distanceBetweenTwoLine = Math.Max(distanceBetweenTwoLine, 1.0);
					if (distanceBetweenTwoLine > 0)
					{
						for (int count = 0; (double)currentTiming.Timing + (double)count * distanceBetweenTwoLine < limit; count++)
						{
							double position = (double)currentTiming.Timing + (double)count * distanceBetweenTwoLine;
							int timing = (int)Math.Round(position);
							TimingEvent timingEvent = tg.GetEventAt(timing);
							double floorPosition = (double)(timing - timingEvent.Timing) * timingEvent.Bpm + timingEvent.FloorPosition;
							yield return new Beatline(timing, tg, floorPosition, Values.BeatlineThickness, beatlineColor);
						}
					}
				}
			}
			TimingEvent lastTiming = timings[timings.Count - 1];
			int endTiming = audioLength;
			if (lastTiming.Bpm <= 10000f)
			{
				if (lastTiming.Divisor * lastTiming.Bpm == 0f)
				{
					distanceBetweenTwoLine = double.MaxValue;
				}
				else
				{
					distanceBetweenTwoLine = 60000f / Mathf.Abs(lastTiming.Bpm) * lastTiming.Divisor;
				}
				distanceBetweenTwoLine = Math.Max(distanceBetweenTwoLine, 1.0);
				if (distanceBetweenTwoLine > 0)
				{
					for (int count = 0; (double)lastTiming.Timing + (double)count * distanceBetweenTwoLine <= endTiming; count++)
					{
						double position = (double)lastTiming.Timing + (double)count * distanceBetweenTwoLine;
						int timing = (int)Math.Round(position);
						TimingEvent timingEvent = tg.GetEventAt(timing);
						double floorPosition = (double)(timing - timingEvent.Timing) * timingEvent.Bpm + timingEvent.FloorPosition;
						yield return new Beatline(timing, tg, floorPosition, Values.BeatlineThickness, beatlineColor);
					}
				}
			}
		}
	}
	
}