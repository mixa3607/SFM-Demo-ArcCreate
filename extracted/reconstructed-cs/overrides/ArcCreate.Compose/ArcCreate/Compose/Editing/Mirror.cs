using System.Collections.Generic;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Editing;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
[EditorScope("Mirror")]
public class Mirror
{
	[EditorAction("Horizontal", true, new string[] { "m" })]
	[KeybindHint(null, Priority = 9000)]
	[NoteModifyTarget.RequireTarget]
	public void MirrorHorizontal()
	{
		MirrorHorizontal(switchColor: true);
	}

	[EditorAction("HorizontalNoColorSwitch", true, new string[] { "<c-m>" })]
	[KeybindHint(null, Exclude = true)]
	[NoteModifyTarget.RequireTarget]
	public void MirrorHorizontalNoColorSwitch()
	{
		MirrorHorizontal(switchColor: false);
	}

	[EditorAction("Vertical", true, new string[] { "<a-m>" })]
	[KeybindHint(null, Exclude = true)]
	[NoteModifyTarget.RequireTarget]
	public void MirrorVertical()
	{
		IEnumerable<Note> targetNotes = GetTargetNotes();
		List<(ArcEvent, ArcEvent)> updates = new List<(ArcEvent, ArcEvent)>();
		foreach (Note note in targetNotes)
		{
			if (note is Arc arc)
			{
				Arc mirrored = (Arc)arc.Clone();
				mirrored.YStart = 1f - mirrored.YStart;
				mirrored.YEnd = 1f - mirrored.YEnd;
				updates.Add((note, mirrored));
			}
		}

		NoteModifyTarget.MarkCurrentAsModified();
		NoteModifyTarget.ToggleCurrentVerticalModifiedState();

		if (updates.Count <= 0)
		{
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Mirror.CannotMirror"));
		}
		else
		{
			Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.Mirror.Vertical"), null, null, updates));
		}
	}

	private void MirrorHorizontal(bool switchColor)
	{
		IEnumerable<Note> targetNotes = GetTargetNotes();
		List<(ArcEvent, ArcEvent)> updates = new List<(ArcEvent, ArcEvent)>();
		foreach (Note note in targetNotes)
		{
			if (note is Tap tap)
			{
				Tap mirroredTap = (Tap)tap.Clone();
				mirroredTap.Lane = 5f - mirroredTap.Lane;
				updates.Add((note, mirroredTap));
			}
			else if (note is Hold hold)
			{
				Hold mirroredHold = (Hold)hold.Clone();
				mirroredHold.Lane = 5f - mirroredHold.Lane;
				updates.Add((note, mirroredHold));
			}
			else if (note is Arc arc)
			{
				Arc mirroredArc = (Arc)arc.Clone();
				mirroredArc.XStart = 1f - mirroredArc.XStart;
				mirroredArc.XEnd = 1f - mirroredArc.XEnd;
				if (switchColor && mirroredArc.Color < 2)
				{
					mirroredArc.Color = 1 - mirroredArc.Color;
				}
				updates.Add((note, mirroredArc));
			}
		}

		NoteModifyTarget.MarkCurrentAsModified();
		NoteModifyTarget.ToggleCurrentHorizontalModifiedState();

		if (updates.Count <= 0)
		{
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Mirror.CannotMirror"));
		}
		else
		{
			Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.Mirror.Horizontal"), null, null, updates));
		}
	}

	private IEnumerable<Note> GetTargetNotes()
	{
		IEnumerable<Note> notes = NoteModifyTarget.Current;
		if (notes == null)
		{
			notes = Services.Selection.SelectedNotes;
		}
		return notes;
	}
}
