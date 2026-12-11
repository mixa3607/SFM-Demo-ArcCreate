using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Editing
{
	/// <summary>Scoped editing session that pushes a set of notes onto a static stack so nested create/paste operations can expose the active target and record mirror/modification state. Dispose pops the session.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class NoteModifyTarget : IDisposable
	{
		/// <summary>Context requirement that enables a note-editing action only when the current note target or the selection contains at least one note.</summary>
		public class RequireTargetAttribute : ContextRequirementAttribute
		{
			public static HashSet<Note> Selection { get; set; }
	
			public override bool CheckRequirement()
			{
				IEnumerable<Note> current = Current;
				if (current != null && current.Any())
				{
					return true;
				}
				return Services.Selection.SelectedNotes.Count > 0;
			}
		}
	
		/// <summary>Stack of active modify sessions; the top entry is the operation currently receiving user input.</summary>
		private static readonly List<NoteModifyTarget> TargetStack = new List<NoteModifyTarget>();
	
		private readonly IEnumerable<Note> notes;
	
		/// <summary>Set when the session's notes are edited; consumed and cleared by WasModified.</summary>
		private bool modified;
	
		public bool HorizontalMirrored { get; private set; }
	
		public bool VerticalMirrored { get; private set; }
	
		public static IEnumerable<Note> Current => TargetStack.LastOrDefault()?.notes;
	
		public bool WasModified
		{
			get
			{
				bool result = modified;
				modified = false;
				return result;
			}
		}
	
		public NoteModifyTarget(IEnumerable<Note> notes)
		{
			this.notes = notes;
			TargetStack.Add(this);
		}
	
		/// <summary>Flags the top-of-stack session as modified; no-op when no session is active.</summary>
		public static void MarkCurrentAsModified()
		{
			NoteModifyTarget target = TargetStack.LastOrDefault();
			if (target != null)
			{
				target.MarkModified();
			}
		}
	
		public static void ToggleCurrentVerticalModifiedState()
		{
			NoteModifyTarget target = TargetStack.LastOrDefault();
			if (target != null)
			{
				target.VerticalMirrored = !target.VerticalMirrored;
			}
		}
	
		public static void ToggleCurrentHorizontalModifiedState()
		{
			NoteModifyTarget target = TargetStack.LastOrDefault();
			if (target != null)
			{
				target.HorizontalMirrored = !target.HorizontalMirrored;
			}
		}
	
		public void Dispose()
		{
			TargetStack.Remove(this);
		}
	
		private void MarkModified()
		{
			modified = true;
		}
	}
	
}