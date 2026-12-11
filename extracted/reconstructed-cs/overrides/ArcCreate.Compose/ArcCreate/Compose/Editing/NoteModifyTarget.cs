using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Editing;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class NoteModifyTarget : IDisposable
{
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

	private static readonly List<NoteModifyTarget> TargetStack = new List<NoteModifyTarget>();

	private readonly IEnumerable<Note> notes;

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
