using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;

namespace ArcCreate.Gameplay.Chart;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-27-31-730Z-dee4cf74", Notes = 0)]
public abstract class ShortNoteGroup<Note> : NoteGroup<Note> where Note : ArcEvent, INote
{
	private CachedBisect<Note, int> timingSearch;

	private CachedBisect<Note, double> floorPositionSearch;

	private readonly List<Note> lastRenderingNotes = new List<Note>();

	public override int ComboAt(int timing)
	{
		return timingSearch.List.BisectRight(timing, (Note note) => note.Timing);
	}

	public override void UpdateJudgement(int timing, double floorPosition, GroupProperties groupProperties)
	{
		if (Notes.Count == 0 || groupProperties.NoInput)
		{
			return;
		}
		int upperTiming = timing + 120;
		int index = timingSearch.Bisect(timing - 120);
		while (index < timingSearch.List.Count)
		{
			Note note = timingSearch.List[index];
			if (note.Timing > upperTiming)
			{
				return;
			}
			note.UpdateJudgement(timing, groupProperties);
			index++;
		}
	}

	public override void UpdateRender(int timing, double floorPosition, GroupProperties groupProperties)
	{
		lastRenderingNotes.Clear();
		if (Notes.Count == 0 || !groupProperties.Visible)
		{
			return;
		}
		double upperFloorPosition = Math.Abs(ArcFormula.ZToFloorPosition(100f, groupProperties)) + floorPosition;
		double lowerFloorPosition = Math.Abs(ArcFormula.ZToFloorPosition(53.5f, groupProperties));
		double searchFrom = (!groupProperties.NoInput || groupProperties.NoClip) ? (floorPosition - lowerFloorPosition) : floorPosition;
		int index = floorPositionSearch.Bisect(searchFrom);
		while (index < floorPositionSearch.List.Count)
		{
			Note note = floorPositionSearch.List[index];
			if (note.FloorPosition > upperFloorPosition)
			{
				return;
			}
			note.UpdateRender(timing, floorPosition, groupProperties);
			lastRenderingNotes.Add(note);
			index++;
		}
	}

	public override void RebuildList()
	{
		timingSearch = new CachedBisect<Note, int>(Notes, (Note note) => note.Timing);
		floorPositionSearch = new CachedBisect<Note, double>(Notes, (Note note) => note.FloorPosition);
	}

	public override void UpdateList()
	{
		timingSearch.Sort();
		floorPositionSearch.Sort();
	}

	public override IEnumerable<Note> FindByTiming(int from, int to)
	{
		if (Notes.Count == 0)
		{
			yield break;
		}
		int index = timingSearch.List.BisectLeft(from, (Note n) => n.Timing);
		while (index >= 0 && index < timingSearch.List.Count)
		{
			Note note = timingSearch.List[index];
			if (note.Timing < from)
			{
				break;
			}
			if (note.Timing > to)
			{
				break;
			}
			yield return note;
			index++;
		}
	}

	public override IEnumerable<Note> FindEventsWithinRange(int from, int to, bool overlapCompletely = true)
	{
		return FindByTiming(from, to);
	}

	public override IEnumerable<Note> GetRenderingNotes()
	{
		return lastRenderingNotes;
	}
}
