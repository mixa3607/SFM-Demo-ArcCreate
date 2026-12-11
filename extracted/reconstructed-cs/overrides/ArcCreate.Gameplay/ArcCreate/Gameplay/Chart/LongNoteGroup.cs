using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility;
using ArcCreate.Utility.RangeTree;

namespace ArcCreate.Gameplay.Chart;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
public abstract class LongNoteGroup<Note> : NoteGroup<Note> where Note : ArcEvent, ILongNote
{
	private readonly RangeTree<Note> timingTree = new RangeTree<Note>();

	private readonly RangeTree<Note> floorPositionTree = new RangeTree<Note>();

	private readonly List<Note> lastRenderingNotes = new List<Note>();

	protected RangeTree<Note> TimingTree => timingTree;

	protected RangeTree<Note> FloorPositionTree => floorPositionTree;

	protected List<Note> LastRenderingNotes => lastRenderingNotes;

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
