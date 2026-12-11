using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Arc note group that links spatially and temporally adjacent arcs into PreviousArc/NextArc chains for continuous rendering and judgement.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ArcNoteGroup : LongNoteGroup<Arc>, IComparer<Arc>
	{
		public override void SetupNotes()
		{
			for (int i = 0; i < Notes.Count; i++)
			{
				ChainArcIntoGroups(Notes[i]);
			}
		}
	
		/// <summary>Orders arcs by camera depth so the renderer can draw far arcs before near ones.</summary>
		public int Compare(Arc x, Arc y)
		{
			return x.CurrentDepth.CompareTo(y.CurrentDepth);
		}
	
		protected override void OnAdd(Arc note)
		{
			ChainArcIntoGroups(note);
		}
	
		protected override void OnUpdate(Arc note)
		{
			if (note.NextArc != null)
			{
				Arc next = note.NextArc;
				if (next.PreviousArc == note)
				{
					next.PreviousArc = null;
				}
			}
			if (note.PreviousArc != null)
			{
				Arc previous = note.PreviousArc;
				if (previous.NextArc == note)
				{
					previous.NextArc = null;
				}
			}
			note.NextArc = null;
			note.PreviousArc = null;
			ChainArcIntoGroups(note);
		}
	
		protected override void OnRemove(Arc note)
		{
			if (note.NextArc != null)
			{
				Arc next = note.NextArc;
				if (next.PreviousArc == note)
				{
					next.PreviousArc = null;
				}
			}
			if (note.PreviousArc != null)
			{
				Arc previous = note.PreviousArc;
				if (previous.NextArc == note)
				{
					previous.NextArc = null;
				}
			}
			note.NextArc = null;
			note.PreviousArc = null;
		}
	
		/// <summary>Links the arc to neighbors within one timing unit whose endpoints coincide and whose trace/color flags match, preserving the existing chain when colors agree.</summary>
		private void ChainArcIntoGroups(Arc arc)
		{
			foreach (Arc previous in Services.Chart.FindByEndTiming<Arc>(arc.Timing - 1, arc.Timing + 1))
			{
				if (previous == arc)
				{
					continue;
				}
				if (Math.Abs(previous.EndTiming - arc.Timing) > 1)
				{
					continue;
				}
				if (previous.XEnd != arc.XStart || previous.YEnd != arc.YStart)
				{
					continue;
				}
				if (previous.IsTrace != arc.IsTrace)
				{
					continue;
				}
				if (arc.PreviousArc == null || arc.Color == previous.Color)
				{
					arc.PreviousArc = previous;
				}
				if (previous.NextArc == null || previous.Color == arc.Color)
				{
					previous.NextArc = arc;
				}
			}
			foreach (Arc next in Services.Chart.FindByTiming<Arc>(arc.EndTiming - 1, arc.EndTiming + 1))
			{
				if (arc == next)
				{
					continue;
				}
				if (Math.Abs(arc.EndTiming - next.Timing) > 1)
				{
					continue;
				}
				if (arc.XEnd != next.XStart || arc.YEnd != next.YStart)
				{
					continue;
				}
				if (arc.IsTrace != next.IsTrace)
				{
					continue;
				}
				if (arc.NextArc == null || arc.Color == next.Color)
				{
					arc.NextArc = next;
				}
				if (next.PreviousArc == null || next.Color == arc.Color)
				{
					next.PreviousArc = arc;
				}
			}
		}
	
		/// <summary>Detaches the arc from its neighbors so a stale link is never left pointing at a removed arc.</summary>
		private void RemoveArcFromChainGroups(Arc arc)
		{
			if (arc.NextArc != null)
			{
				Arc next = arc.NextArc;
				if (next.PreviousArc == arc)
				{
					next.PreviousArc = null;
				}
			}
			if (arc.PreviousArc != null)
			{
				Arc previous = arc.PreviousArc;
				if (previous.NextArc == arc)
				{
					previous.NextArc = null;
				}
			}
			arc.NextArc = null;
			arc.PreviousArc = null;
		}
	
		/// <summary>Returns whether the first arc's end connects to the second arc's start within endpoint and trace-type tolerance.</summary>
		private bool IsChained(Arc first, Arc second)
		{
			if (first == second)
			{
				return false;
			}
			if (Math.Abs(first.EndTiming - second.Timing) > 1)
			{
				return false;
			}
			if (first.XEnd != second.XStart || first.YEnd != second.YStart)
			{
				return false;
			}
			return first.IsTrace == second.IsTrace;
		}
	}
	
}