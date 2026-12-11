using System.Collections.Generic;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Abstract container of the notes belonging to one timing group, providing shared add/remove/update plumbing and per-note refresh hooks for short and long note subclasses.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public abstract class NoteGroup<Note> where Note : ArcEvent, INote
	{
		private List<Note> notes = new List<Note>();
	
		public List<Note> Notes => notes;
	
		public virtual void Clear()
		{
			notes.Clear();
		}
	
		/// <summary>Replaces the backing note list and rebuilds the subclass lookup structures.</summary>
		public void Load(List<Note> notes)
		{
			this.notes = notes;
			RebuildList();
		}
	
		/// <summary>Assigns every contained note to the given timing group index and clears its timing-group change tracking.</summary>
		internal void SetGroupNumber(int groupNumber)
		{
			foreach (Note note in notes)
			{
				note.TimingGroup = groupNumber;
				note.ResetTimingGroupChangedFrom();
			}
		}
	
		public void ReloadSkin()
		{
			for (int i = 0; i < notes.Count; i++)
			{
				notes[i].ReloadSkin();
			}
		}
	
		public virtual void ResetJudgeTo(int timing)
		{
			for (int i = 0; i < notes.Count; i++)
			{
				notes[i].ResetJudgeTo(timing);
			}
		}
	
		public abstract int ComboAt(int timing);
	
		public int TotalCombo()
		{
			int total = 0;
			for (int i = 0; i < notes.Count; i++)
			{
				total += notes[i].TotalCombo;
			}
			return total;
		}
	
		/// <summary>Appends notes, recalculates their floor positions, rebuilds lookups, then triggers the subclass add hook plus note rebuild and skin reload.</summary>
		public void Add(IEnumerable<Note> notes)
		{
			this.notes.AddRange(notes);
			foreach (Note note in notes)
			{
				note.RecalculateFloorPosition();
			}
			RebuildList();
			foreach (Note note in notes)
			{
				OnAdd(note);
				note.Rebuild();
				note.ReloadSkin();
			}
		}
	
		public void Remove(IEnumerable<Note> notes)
		{
			foreach (Note note in notes)
			{
				OnRemove(note);
				this.notes.Remove(note);
			}
			RebuildList();
		}
	
		/// <summary>Recalculates floor positions of updated notes, refreshes sorted lookups, then runs the subclass update hook plus note rebuild and skin reload.</summary>
		public void Update(IEnumerable<Note> notes)
		{
			foreach (Note note in notes)
			{
				note.RecalculateFloorPosition();
			}
			UpdateList();
			foreach (Note note in notes)
			{
				OnUpdate(note);
				note.Rebuild();
				note.ReloadSkin();
			}
		}
	
		public abstract void UpdateJudgement(int timing, double floorPosition, GroupProperties groupProperties);
	
		public abstract void UpdateRender(int timing, double floorPosition, GroupProperties groupProperties);
	
		public abstract void RebuildList();
	
		public abstract void UpdateList();
	
		public abstract IEnumerable<Note> FindByTiming(int from, int to);
	
		public abstract IEnumerable<Note> FindEventsWithinRange(int from, int to, bool overlapCompletely);
	
		public abstract IEnumerable<Note> GetRenderingNotes();
	
		public abstract void SetupNotes();
	
		protected abstract void OnAdd(Note note);
	
		protected abstract void OnRemove(Note note);
	
		protected abstract void OnUpdate(Note note);
	}
	
}