using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>A single timing group owning its own note collections and timing events, each group carrying independent BPM, divisor, and floor-position data.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class TimingGroup
	{
		private TapNoteGroup taps;
	
		private HoldNoteGroup holds;
	
		private ArcNoteGroup arcs;
	
		private ArcTapNoteGroup arcTaps;
	
		private GroupProperties groupProperties;
	
		private List<TimingEvent> timings = new List<TimingEvent>();
	
		/// <summary>Index of this timing group within the chart; group 0 is the default group that drives the beatline.</summary>
		public int GroupNumber { get; private set; }
	
		public GroupProperties GroupProperties => groupProperties;
	
		/// <summary>Events from other groups whose timing-group assignment points back to this group.</summary>
		public List<ArcEvent> ReferenceEvents { get; private set; }
	
		public bool IsVisible { get; set; } = true;
	
		/// <summary>Timing events ordered by timing; cumulative floor positions are recomputed whenever the list changes.</summary>
		public List<TimingEvent> Timings => timings;
	
		public TimingGroup(int tg)
		{
			GroupNumber = tg;
		}
	
		public void Load(ChartTimingGroup tg)
		{
			groupProperties = new GroupProperties(tg.Properties);
			taps = new TapNoteGroup();
			holds = new HoldNoteGroup();
			arcs = new ArcNoteGroup();
			arcTaps = new ArcTapNoteGroup();
			ReferenceEvents = tg.ReferenceEvents;
			taps.Load(tg.Taps);
			holds.Load(tg.Holds);
			arcs.Load(tg.Arcs);
			arcTaps.Load(tg.ArcTaps);
			timings = tg.Timings;
			taps.SetupNotes();
			holds.SetupNotes();
			arcs.SetupNotes();
			arcTaps.SetupNotes();
			OnTimingListChange();
		}
	
		public void Load()
		{
			taps = new TapNoteGroup();
			holds = new HoldNoteGroup();
			arcs = new ArcNoteGroup();
			arcTaps = new ArcTapNoteGroup();
			groupProperties = new GroupProperties();
			timings = new List<TimingEvent>
			{
				new TimingEvent
				{
					TimingGroup = GroupNumber,
					Timing = 0,
					Bpm = Values.BaseBpm,
					Divisor = 4f
				}
			};
			taps.Load(new List<Tap>());
			holds.Load(new List<Hold>());
			arcs.Load(new List<Arc>());
			arcTaps.Load(new List<ArcTap>());
		}
	
		public void SetGroupProperties(GroupProperties prop)
		{
			groupProperties = prop;
			Services.Chart.NotifyEdit();
		}
	
		internal void SetGroupNumber(int j)
		{
			GroupNumber = j;
			taps.SetGroupNumber(j);
			holds.SetGroupNumber(j);
			arcs.SetGroupNumber(j);
			arcTaps.SetGroupNumber(j);
		}
	
		public void UpdateGroupJudgement(int timing)
		{
			if (IsVisible)
			{
				TimingEvent eventAt = GetEventAt(timing);
				double floorPosition = (double)(timing - eventAt.Timing) * eventAt.Bpm + eventAt.FloorPosition;
				taps.UpdateJudgement(timing, floorPosition, groupProperties);
				holds.UpdateJudgement(timing, floorPosition, groupProperties);
				arcs.UpdateJudgement(timing, floorPosition, groupProperties);
				arcTaps.UpdateJudgement(timing, floorPosition, groupProperties);
			}
		}
	
		public void UpdateGroupRender(int timing)
		{
			if (IsVisible)
			{
				TimingEvent eventAt = GetEventAt(timing);
				double floorPosition = (double)(timing - eventAt.Timing) * eventAt.Bpm + eventAt.FloorPosition;
				taps.UpdateRender(timing, floorPosition, groupProperties);
				holds.UpdateRender(timing, floorPosition, groupProperties);
				arcs.UpdateRender(timing, floorPosition, groupProperties);
				arcTaps.UpdateRender(timing, floorPosition, groupProperties);
			}
		}
	
		public void ReloadSkin()
		{
			taps.ReloadSkin();
			holds.ReloadSkin();
			arcs.ReloadSkin();
			arcTaps.ReloadSkin();
		}
	
		public void ResetJudgeTo(int timing)
		{
			taps.ResetJudgeTo(timing);
			holds.ResetJudgeTo(timing);
			arcs.ResetJudgeTo(timing);
			arcTaps.ResetJudgeTo(timing);
		}
	
		public int ComboAt(int timing)
		{
			if (!groupProperties.NoInput)
			{
				return taps.ComboAt(timing) + holds.ComboAt(timing) + arcs.ComboAt(timing) + arcTaps.ComboAt(timing);
			}
			return 0;
		}
	
		public int TotalCombo()
		{
			if (!groupProperties.NoInput)
			{
				return taps.TotalCombo() + holds.TotalCombo() + arcs.TotalCombo() + arcTaps.TotalCombo();
			}
			return 0;
		}
	
		public IEnumerable<T> GetEventType<T>() where T : ArcEvent
		{
			if (typeof(T) == typeof(Tap))
			{
				return taps.Notes.Cast<T>();
			}
			if (typeof(T) == typeof(Hold))
			{
				return holds.Notes.Cast<T>();
			}
			if (typeof(T) == typeof(ArcTap))
			{
				return arcTaps.Notes.Cast<T>();
			}
			if (typeof(T) == typeof(Arc))
			{
				return arcs.Notes.Cast<T>();
			}
			if (typeof(T) == typeof(TimingEvent))
			{
				return timings.Cast<T>();
			}
			return Enumerable.Empty<T>();
		}
	
		public IEnumerable<T> FindByTiming<T>(int from, int to) where T : ArcEvent
		{
			if (typeof(T) == typeof(Tap))
			{
				return taps.FindByTiming(from, to).Cast<T>();
			}
			if (typeof(T) == typeof(Hold))
			{
				return holds.FindByTiming(from, to).Cast<T>();
			}
			if (typeof(T) == typeof(ArcTap))
			{
				return arcTaps.FindByTiming(from, to).Cast<T>();
			}
			if (typeof(T) == typeof(Arc))
			{
				return arcs.FindByTiming(from, to).Cast<T>();
			}
			if (typeof(T) == typeof(TimingEvent))
			{
				return FindTimingEventsByTiming(from, to).Cast<T>();
			}
			return Enumerable.Empty<T>();
		}
	
		public IEnumerable<T> FindByEndTiming<T>(int from, int to) where T : LongNote
		{
			if (typeof(T) == typeof(Hold))
			{
				return holds.FindByEndTiming(from, to).Cast<T>();
			}
			if (typeof(T) == typeof(Arc))
			{
				return arcs.FindByEndTiming(from, to).Cast<T>();
			}
			return Enumerable.Empty<T>();
		}
	
		public IEnumerable<T> FindEventsWithinRange<T>(int from, int to, bool overlapCompletely = true) where T : ArcEvent
		{
			if (typeof(T) == typeof(Tap))
			{
				return taps.FindEventsWithinRange(from, to, true).Cast<T>();
			}
			if (typeof(T) == typeof(Hold))
			{
				return holds.FindEventsWithinRange(from, to, overlapCompletely).Cast<T>();
			}
			if (typeof(T) == typeof(ArcTap))
			{
				return arcTaps.FindEventsWithinRange(from, to, true).Cast<T>();
			}
			if (typeof(T) == typeof(Arc))
			{
				return arcs.FindEventsWithinRange(from, to, overlapCompletely).Cast<T>();
			}
			if (typeof(T) == typeof(TimingEvent))
			{
				return FindTimingEventsWithinRange(from, to).Cast<T>();
			}
			return Enumerable.Empty<T>();
		}
	
		public IEnumerable<Note> GetRenderingNotes()
		{
			foreach (Note note in taps.GetRenderingNotes())
			{
				yield return note;
			}
			foreach (Note note2 in holds.GetRenderingNotes())
			{
				yield return note2;
			}
			foreach (Note note3 in arcTaps.GetRenderingNotes())
			{
				yield return note3;
			}
			foreach (Note note4 in arcs.GetRenderingNotes())
			{
				yield return note4;
			}
		}
	
		public void Clear()
		{
			taps.Clear();
			holds.Clear();
			arcTaps.Clear();
			arcs.Clear();
		}
	
		public void BuildArcColliders()
		{
			foreach (Arc note in arcs.Notes)
			{
				note.Rebuild();
			}
		}
	
		public void AddEvents(IEnumerable<ArcEvent> ev)
		{
			var (notes, notes2, notes3, notes4, source) = SplitInput(ev);
			if (notes.Any())
			{
				taps.Add(notes);
			}
			if (notes2.Any())
			{
				holds.Add(notes2);
			}
			if (notes3.Any())
			{
				arcs.Add(notes3);
			}
			if (notes4.Any())
			{
				arcTaps.Add(notes4);
			}
			if (source.Any())
			{
				timings.AddRange(source);
				OnTimingListChange();
			}
		}
	
		public void RemoveEvents(IEnumerable<ArcEvent> ev)
		{
			var (notes, notes2, notes3, notes4, source) = SplitInput(ev);
			if (notes.Any())
			{
				taps.Remove(notes);
			}
			if (notes2.Any())
			{
				holds.Remove(notes2);
			}
			if (notes3.Any())
			{
				arcs.Remove(notes3);
			}
			if (notes4.Any())
			{
				arcTaps.Remove(notes4);
			}
			if (source.Any())
			{
				RemoveTimings(source);
			}
		}
	
		public void UpdateEvents(IEnumerable<ArcEvent> ev)
		{
			var (notes, notes2, notes3, notes4, source) = SplitInput(ev);
			if (notes.Any())
			{
				taps.Update(notes);
			}
			if (notes2.Any())
			{
				holds.Update(notes2);
			}
			if (notes3.Any())
			{
				arcs.Update(notes3);
			}
			if (notes4.Any())
			{
				arcTaps.Update(notes4);
			}
			if (source.Any())
			{
				OnTimingListChange();
			}
		}
	
		public void SetProperties(RawTimingGroup prop)
		{
			groupProperties = new GroupProperties(prop);
			Services.Chart.NotifyEdit();
		}
	
		private (IEnumerable<Tap>, IEnumerable<Hold>, IEnumerable<Arc>, IEnumerable<ArcTap>, IEnumerable<TimingEvent>) SplitInput(IEnumerable<ArcEvent> events)
		{
			return (events.Where((ArcEvent n) => n is Tap).Cast<Tap>(), events.Where((ArcEvent n) => n is Hold).Cast<Hold>(), events.Where((ArcEvent n) => n is Arc).Cast<Arc>(), events.Where((ArcEvent n) => n is ArcTap).Cast<ArcTap>(), events.Where((ArcEvent n) => n is TimingEvent).Cast<TimingEvent>());
		}
	
		public TimingEvent GetEventAt(int timing)
		{
			int index = timings.BisectRight(timing, (TimingEvent ev) => ev.Timing) - 1;
			if (index <= 0)
			{
				index = 0;
			}
			return timings[index];
		}
	
		public float GetBpm(int timing)
		{
			return GetEventAt(timing).Bpm;
		}
	
		public float GetCurrentBpm()
		{
			int chartTiming = Services.Audio.ChartTiming;
			return GetEventAt(chartTiming).Bpm;
		}
	
		public double GetFloorPosition(int timing)
		{
			TimingEvent eventAt = GetEventAt(timing);
			return (double)(timing - eventAt.Timing) * eventAt.Bpm + eventAt.FloorPosition;
		}
	
		public float GetDivisor(int timing)
		{
			return GetEventAt(timing).Divisor;
		}
	
		public int GetTimingFromZPosition(float z)
		{
			double zFloorPosition = ArcFormula.ZToFloorPosition(z, groupProperties);
			int chartTiming = Services.Audio.ChartTiming;
			TimingEvent eventAt = GetEventAt(chartTiming);
			double currentFloorPosition = (double)(chartTiming - eventAt.Timing) * eventAt.Bpm + eventAt.FloorPosition;
			return GetTimingFromFloorPosition(currentFloorPosition + zFloorPosition);
		}
	
		/// <summary>Converts a floor position into the nearest chart timing, clamped to the range [0, audio length].</summary>
		public int GetTimingFromFloorPosition(double fp)
		{
			int count = timings.Count;
			int chartTiming = Services.Audio.ChartTiming;
			int minDistance = int.MaxValue;
			int resultTiming = 0;
			for (int i = 0; i < count - 1; i++)
			{
				TimingEvent current = timings[i];
				TimingEvent next = timings[i + 1];
				if ((fp >= current.FloorPosition && next.FloorPosition > fp) ||
					(current.FloorPosition >= fp && fp > next.FloorPosition))
				{
					int candidate = (int)((double)current.Timing + Math.Round((fp - current.FloorPosition) / current.Bpm));
					int distance = Math.Abs(candidate - chartTiming);
					if (distance < minDistance)
					{
						minDistance = distance;
						resultTiming = candidate;
					}
				}
			}
			TimingEvent last = timings[count - 1];
			if ((fp >= last.FloorPosition && last.Bpm > 0f) ||
				(last.FloorPosition >= fp && last.Bpm < 0f))
			{
				int candidate2 = (int)((double)last.Timing + Math.Round((fp - last.FloorPosition) / last.Bpm));
				int distance2 = Math.Abs(candidate2 - chartTiming);
				if (distance2 < minDistance)
				{
					resultTiming = candidate2;
				}
			}
			int audioLength = Services.Audio.AudioLength;
			if (resultTiming < 0)
			{
				return 0;
			}
			if (resultTiming > audioLength)
			{
				return audioLength;
			}
			return resultTiming;
		}
	
		public double GetFloorPositionFromCurrent(int timing)
		{
			TimingEvent eventAt = GetEventAt(timing);
			double targetFloorPosition = (double)(timing - eventAt.Timing) * eventAt.Bpm + eventAt.FloorPosition;
			int chartTiming = Services.Audio.ChartTiming;
			TimingEvent currentEvent = GetEventAt(chartTiming);
			double currentFloorPosition = (double)(chartTiming - currentEvent.Timing) * currentEvent.Bpm + currentEvent.FloorPosition;
			return targetFloorPosition - currentFloorPosition;
		}
	
		private void AddTimings(IEnumerable<TimingEvent> timings)
		{
			this.timings.AddRange(timings);
			OnTimingListChange();
		}
	
		private void RemoveTimings(IEnumerable<TimingEvent> timings)
		{
			HashSet<TimingEvent> exclusion = new HashSet<TimingEvent>(timings);
			this.timings.RemoveAll((TimingEvent timingEvent) => exclusion.Contains(timingEvent));
			OnTimingListChange();
		}
	
		private void UpdateTimings()
		{
			OnTimingListChange();
		}
	
		/// <summary>Sorts the timing events, recomputes each event's cumulative floor position, rebuilds note positions, and reloads the beatline when this is group 0.</summary>
		private void OnTimingListChange()
		{
			timings.Sort((TimingEvent left, TimingEvent right) => left.Timing.CompareTo(right.Timing));
			double floorPosition = 0.0;
			for (int i = 0; i < timings.Count - 1; i++)
			{
				TimingEvent current = timings[i];
				TimingEvent next = timings[i + 1];
				current.FloorPosition = floorPosition;
				floorPosition += (double)(next.Timing - current.Timing) * current.Bpm;
			}
			timings[timings.Count - 1].FloorPosition = floorPosition;
			RecalculateNoteFloorPosition();
			if (GroupNumber == 0)
			{
				Services.Chart.ReloadBeatline();
			}
		}
	
		private void Sort()
		{
			timings.Sort((TimingEvent left, TimingEvent right) => left.Timing.CompareTo(right.Timing));
		}
	
		private void RecalculateFloorPosition()
		{
			double floorPosition = 0.0;
			for (int i = 0; i < timings.Count - 1; i++)
			{
				TimingEvent current = timings[i];
				TimingEvent next = timings[i + 1];
				current.FloorPosition = floorPosition;
				floorPosition += (double)(next.Timing - current.Timing) * current.Bpm;
			}
			timings[timings.Count - 1].FloorPosition = floorPosition;
		}
	
		private void RecalculateNoteFloorPosition()
		{
			taps.Notes.ForEach((Tap tap) => tap.Rebuild());
			taps.RebuildList();
			arcTaps.Notes.ForEach((ArcTap arcTap) => arcTap.Rebuild());
			arcTaps.RebuildList();
			holds.Notes.ForEach((Hold hold) => hold.Rebuild());
			holds.RebuildList();
			arcs.Notes.ForEach((Arc arc) => arc.Rebuild());
			arcs.RebuildList();
		}
	
		private IEnumerable<TimingEvent> FindTimingEventsByTiming(int from, int to)
		{
			for (int i = timings.BisectLeft(from, (TimingEvent timingEvent) => timingEvent.Timing); i >= 0 && i < timings.Count && timings[i].Timing >= from && timings[i].Timing <= to; i++)
			{
				yield return timings[i];
			}
		}
	
		private IEnumerable<TimingEvent> FindTimingEventsWithinRange(int from, int to)
		{
			int toI = timings.BisectRight(to, (TimingEvent timingEvent) => timingEvent.Timing);
			for (int i = timings.BisectLeft(from, (TimingEvent timingEvent) => timingEvent.Timing); i <= toI; i++)
			{
				yield return timings[i];
			}
		}
	}
	
}