using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Base group for short notes (taps and arc taps) that keeps parallel indexes by timing and by floor position for fast judgement and render queries.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-27-31-730Z-dee4cf74", Notes = 0)]
	public abstract class ShortNoteGroup<Note> : NoteGroup<Note> where Note : ArcEvent, INote
	{
		/// <summary>Notes ordered by Timing, used for combo counting, judgement window scans, and timing-range lookups.</summary>
		private CachedBisect<Note, int> timingSearch;
	
		/// <summary>Notes ordered by FloorPosition, used to cull notes outside the visible render range.</summary>
		private CachedBisect<Note, double> floorPositionSearch;
	
		/// <summary>Notes marked visible during the most recent UpdateRender call.</summary>
		private readonly List<Note> lastRenderingNotes = new List<Note>();
	
		public override int ComboAt(int timing)
		{
			return timingSearch.List.BisectRight(timing, (Note note) => note.Timing);
		}
	
		/// <summary>Judges all notes whose Timing falls within 120 ms of the current timing.</summary>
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
	
		/// <summary>Marks notes between the lower and upper floor-position cutoffs (derived from z 53.5 and z 100) as rendering, extending the lower bound when NoInput or NoClip applies.</summary>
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
			int index = timingSearch.List.BisectLeft(from, (Note candidateNote) => candidateNote.Timing);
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
	
}