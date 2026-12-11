using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility;
using ArcCreate.Utility.RangeTree;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Generic group of long notes (holds/arcs) that indexes notes by both timing and floor-position ranges so overlap queries stay cheap.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public abstract class LongNoteGroup<Note> : NoteGroup<Note> where Note : ArcEvent, ILongNote
	{
		/// <summary>Range tree keyed by [Timing, EndTiming], used for judgement, combo, and timing-overlap lookups.</summary>
		private readonly RangeTree<Note> timingTree = new RangeTree<Note>();
	
		/// <summary>Range tree keyed by the min/max floor position of each long note, used to cull notes outside the render window.</summary>
		private readonly RangeTree<Note> floorPositionTree = new RangeTree<Note>();
	
		/// <summary>Notes collected by the most recent UpdateRender call; exposed via GetRenderingNotes to the renderer.</summary>
		private readonly List<Note> lastRenderingNotes = new List<Note>();
	
		protected RangeTree<Note> TimingTree => timingTree;
	
		protected RangeTree<Note> FloorPositionTree => floorPositionTree;
	
		protected List<Note> LastRenderingNotes => lastRenderingNotes;
	
		/// <summary>Judges notes whose timing range overlaps [timing - 120, timing + 240], the grace window covering long-note tails.</summary>
		public override void UpdateJudgement(int timing, double floorPosition, GroupProperties groupProperties)
		{
			if (Notes.Count == 0 || groupProperties.NoInput)
			{
				return;
			}
			RangeTreeEnumerator<Note> overlap = timingTree[timing - 120, timing + 240];
			while (overlap.MoveNext())
			{
				Note note = overlap.Current;
				note.UpdateJudgement(timing, groupProperties);
			}
		}
	
		/// <summary>Refills lastRenderingNotes from notes whose floor position overlaps the visible Z range of -100..53.5, widened by the current camera offset.</summary>
		public override void UpdateRender(int timing, double floorPosition, GroupProperties groupProperties)
		{
			lastRenderingNotes.Clear();
			if (Notes.Count == 0 || !groupProperties.Visible)
			{
				return;
			}
			double maxFloorPositionOffset = Math.Abs(ArcFormula.ZToFloorPosition(100f, groupProperties));
			double minFloorPositionOffset = Math.Abs(ArcFormula.ZToFloorPosition(53.5f, groupProperties));
			double from = groupProperties.NoInput && !groupProperties.NoClip
				? floorPosition
				: floorPosition - minFloorPositionOffset;
			double to = floorPosition + maxFloorPositionOffset;
			RangeTreeEnumerator<Note> overlap = floorPositionTree[from, to];
			while (overlap.MoveNext())
			{
				Note note = overlap.Current;
				lastRenderingNotes.Add(note);
				note.UpdateRender(timing, floorPosition, groupProperties);
			}
		}
	
		public override int ComboAt(int timing)
		{
			int combo = 0;
			RangeTreeEnumerator<Note> overlap = timingTree[int.MinValue, timing];
			while (overlap.MoveNext())
			{
				Note note = overlap.Current;
				combo += note.ComboAt(timing);
			}
			return combo;
		}
	
		public override void RebuildList()
		{
			timingTree.Clear();
			floorPositionTree.Clear();
			for (int i = 0; i < Notes.Count; i++)
			{
				Note note = Notes[i];
				timingTree.AddSilent(note.Timing, note.EndTiming, note);
				floorPositionTree.AddSilent(
					Math.Min(note.FloorPosition, note.EndFloorPosition),
					Math.Max(note.FloorPosition, note.EndFloorPosition),
					note);
			}
			timingTree.Rebuild();
			floorPositionTree.Rebuild();
		}
	
		public override void UpdateList()
		{
			for (int i = timingTree.Items.Count - 1; i >= 0; i--)
			{
				RangeValuePair<Note> pair = timingTree.Items[i];
				Note note = pair.Value;
				if (pair.From != note.Timing || pair.To != note.EndTiming)
				{
					timingTree.RemoveAt(i);
					timingTree.Add(note.Timing, note.EndTiming, note);
				}
			}
			for (int j = floorPositionTree.Items.Count - 1; j >= 0; j--)
			{
				RangeValuePair<Note> pair = floorPositionTree.Items[j];
				Note note = pair.Value;
				double min = Math.Min(note.FloorPosition, note.EndFloorPosition);
				double max = Math.Max(note.FloorPosition, note.EndFloorPosition);
				if (pair.From != min || pair.To != max)
				{
					floorPositionTree.RemoveAt(j);
					floorPositionTree.Add(min, max, note);
				}
			}
		}
	
		public override IEnumerable<Note> FindByTiming(int from, int to)
		{
			RangeTreeEnumerator<Note> overlap = timingTree[from, to];
			while (overlap.MoveNext())
			{
				Note note = overlap.Current;
				if (note.Timing >= from && note.Timing <= to)
				{
					yield return note;
				}
			}
		}
	
		/// <summary>Yields notes whose EndTiming falls within [from, to]; complements FindByTiming which filters on start Timing.</summary>
		public IEnumerable<Note> FindByEndTiming(int from, int to)
		{
			RangeTreeEnumerator<Note> overlap = timingTree[from, to];
			while (overlap.MoveNext())
			{
				Note note = overlap.Current;
				if (note.EndTiming >= from && note.EndTiming <= to)
				{
					yield return note;
				}
			}
		}
	
		public override IEnumerable<Note> FindEventsWithinRange(int from, int to, bool overlapCompletely = true)
		{
			RangeTreeEnumerator<Note> overlap = timingTree[from, to];
			while (overlap.MoveNext())
			{
				Note note = overlap.Current;
				if (overlapCompletely)
				{
					if (note.Timing >= from && note.EndTiming <= to)
					{
						yield return note;
					}
					continue;
				}
				if (note.Timing <= to && note.EndTiming >= from)
				{
					yield return note;
				}
			}
		}
	
		public override IEnumerable<Note> GetRenderingNotes()
		{
			return lastRenderingNotes;
		}
	}
	
}