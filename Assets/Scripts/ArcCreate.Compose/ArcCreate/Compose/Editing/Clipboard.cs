using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Selection;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Compose.Editing
{
	/// <summary>Editor-scope clipboard actions (copy/cut/paste, default and key-bound named buffers) that spawn pasted notes anchored to a cursor-selected timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Clipboard")]
	public class Clipboard
	{
		private class RequireClipboardAttribute : ContextRequirementAttribute
		{
			public static bool ClipboardAvailable { get; set; }
	
			public override bool CheckRequirement()
			{
				return ClipboardAvailable;
			}
		}
	
		private HashSet<Note> defaultClipboard;
	
		private readonly Dictionary<KeyCode, HashSet<Note>> namedClipboards;
	
		[SelectionService.RequireSelection]
		[EditorAction("Copy", true, new string[] { "<c-c>" })]
		[KeybindHint(null, Priority = 8002)]
		public void Copy()
		{
			defaultClipboard = MakeClipboard(Services.Selection.SelectedNotes);
			RequireClipboardAttribute.ClipboardAvailable = true;
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Clipboard.Copy", new object[] { defaultClipboard.Count }));
		}
	
		[KeybindHint(null, Priority = 8001)]
		[EditorAction("Cut", true, new string[] { "<c-x>" })]
		[SelectionService.RequireSelection]
		public void Cut()
		{
			defaultClipboard = MakeClipboard(Services.Selection.SelectedNotes);
			RequireClipboardAttribute.ClipboardAvailable = true;
			Services.Navigation.StartAction("Delete.Execute");
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Clipboard.Cut", new object[] { defaultClipboard.Count }));
		}
	
		[KeybindHint("Mirror", Priority = 9000)]
		[WhitelistScopes(new Type[]
		{
			typeof(GridService),
			typeof(TimelineService),
			typeof(NotePallete),
			typeof(Mirror)
		})]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[SubAction("Cancel", true, new string[] { "<esc>" })]
		[KeybindHint("Cancel", Priority = 999998)]
		[RequireClipboard]
		[KeybindHint("Confirm", Priority = 999999)]
		[EditorAction("Paste", true, new string[] { "<c-v>" })]
		[SubAction("Mirror", false, new string[] { "m" })]
		[KeybindHint(null, Priority = 8003)]
		public async UniTask Paste(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
			await StartPasting(defaultClipboard, confirm, cancel);
		}
	
		[EditorAction("Clear", true, new string[] { })]
		[RequireClipboard]
		public void ClearClipboard()
		{
			defaultClipboard = null;
			RequireClipboardAttribute.ClipboardAvailable = false;
		}
	
		[KeybindHint(null, Exclude = true)]
		[EditorAction("NamedCopy", false, new string[] { "<c-a-c>" })]
		[SelectionService.RequireSelection]
		public async UniTask NamedCopy()
		{
			KeyCode key = await GetKeyboardInput();
			HashSet<Note> clipboard = MakeClipboard(Services.Selection.SelectedNotes);
			namedClipboards[key] = clipboard;
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Clipboard.NamedCopy", new object[] { clipboard.Count, key }));
		}
	
		[SelectionService.RequireSelection]
		[KeybindHint(null, Exclude = true)]
		[EditorAction("NamedCut", false, new string[] { "<c-a-x>" })]
		public async UniTask NamedCut()
		{
			KeyCode key = await GetKeyboardInput();
			HashSet<Note> clipboard = MakeClipboard(Services.Selection.SelectedNotes);
			namedClipboards[key] = clipboard;
			Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.Cut"), null, defaultClipboard));
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Clipboard.NamedCut", new object[] { clipboard.Count, key }));
		}
	
		[KeybindHint(null, Exclude = true)]
		[SubAction("Cancel", true, new string[] { "<esc>" })]
		[SubAction("Mirror", false, new string[] { "m" })]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[WhitelistScopes(new Type[]
		{
			typeof(GridService),
			typeof(TimelineService),
			typeof(NotePallete),
			typeof(Mirror)
		})]
		[EditorAction("NamedPaste", false, new string[] { "<c-a-v>" })]
		public async UniTask NamedPaste(EditorAction action)
		{
			KeyCode key = await GetKeyboardInput();
			if (namedClipboards.TryGetValue(key, out HashSet<Note> notes))
			{
				SubAction confirm = action.GetSubAction("Confirm");
				SubAction cancel = action.GetSubAction("Cancel");
				await StartPasting(notes, confirm, cancel);
			}
		}
	
		/// <summary>Previews the pasted notes at the cursor timing, relinks arc taps to cloned arcs, and registers the paste as a single history command.</summary>
		private async UniTask StartPasting(HashSet<Note> notes, SubAction confirm, SubAction cancel)
		{
			List<Note> newNotes = new List<Note>(MakePaste(notes));
			EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.Paste"), newNotes);
			using NoteModifyTarget modify = new NoteModifyTarget(newNotes);
	
			int minTiming = int.MaxValue;
			Note anchorNote = newNotes[0];
			for (int i = 0; i < newNotes.Count; i++)
			{
				Note note = newNotes[i];
				if (note.Timing < minTiming)
				{
					minTiming = note.Timing;
					anchorNote = note;
				}
			}
	
			command.Execute();
			Services.Gameplay.Chart.EnableArcRebuildSegment = false;
	
			(bool wasSuccessful, int timing) = await Services.Cursor.RequestTimingSelection(confirm, cancel, previewTiming =>
			{
				bool wasModified = modify.WasModified;
				ApplyTimingToPastingNotes(previewTiming, newNotes, anchorNote);
				if (wasModified)
				{
					Services.Gameplay.Chart.EnableArcRebuildSegment = true;
				}
				Services.Gameplay.Chart.UpdateEvents(newNotes);
				if (wasModified)
				{
					Services.Gameplay.Chart.EnableArcRebuildSegment = false;
				}
			});
	
			if (!wasSuccessful)
			{
				Services.Gameplay.Chart.EnableArcRebuildSegment = true;
				command.Undo();
				return;
			}
	
			Services.Gameplay.Chart.EnableArcRebuildSegment = true;
			ApplyTimingToPastingNotes(timing, newNotes, anchorNote);
			Services.Gameplay.Chart.UpdateEvents(newNotes);
	
			List<Arc> extraArcs = new List<Arc>();
			foreach (Note note in newNotes)
			{
				if (!(note is ArcTap arcTap))
				{
					continue;
				}
	
				Arc oldArc = arcTap.Arc;
				if (arcTap.Timing >= oldArc.Timing && arcTap.Timing <= oldArc.EndTiming)
				{
					continue;
				}
	
				Arc newArc = oldArc.Clone() as Arc;
				newArc.Timing += timing - minTiming;
				newArc.EndTiming += timing - minTiming;
				if (modify.VerticalMirrored)
				{
					newArc.YStart = 1f - newArc.YStart;
					newArc.YEnd = 1f - newArc.YEnd;
				}
				if (modify.HorizontalMirrored)
				{
					newArc.XStart = 1f - newArc.XStart;
					newArc.XEnd = 1f - newArc.XEnd;
				}
				extraArcs.Add(newArc);
	
				IEnumerable<ArcTap> arcTapsToRelink = newNotes
					.Where(pastedNote => pastedNote is ArcTap at && at.Arc == oldArc && (at.Timing < at.Arc.Timing || at.Timing > at.Arc.EndTiming))
					.Cast<ArcTap>();
				foreach (ArcTap at in arcTapsToRelink)
				{
					at.Arc = newArc;
				}
			}
	
			if (extraArcs.Count > 0)
			{
				command.Undo();
				newNotes.AddRange(extraArcs);
				command = new EventCommand(I18n.S("Compose.Notify.History.Paste"), newNotes);
				command.Execute();
			}
			Services.History.AddCommandWithoutExecuting(command);
		}
	
		private async UniTask<KeyCode> GetKeyboardInput()
		{
			while (!Input.anyKeyDown)
			{
				await UniTask.NextFrame();
			}
	
			foreach (KeyCode key in Enum.GetValues(typeof(KeyCode)))
			{
				if (Input.GetKeyDown(key))
				{
					return key;
				}
			}
	
			return KeyCode.None;
		}
	
		private void ApplyTimingToPastingNotes(int timing, List<Note> notes, Note anchorNote)
		{
			int offset = timing - anchorNote.Timing;
			for (int i = 0; i < notes.Count; i++)
			{
				Note note = notes[i];
				note.Timing += offset;
				if (note is LongNote longNote)
				{
					longNote.EndTiming += offset;
				}
			}
		}
	
		/// <summary>Clones the selection into clipboard form, pairing each copied arc with clones of its arc taps unless those taps are already selected.</summary>
		private HashSet<Note> MakeClipboard(HashSet<Note> notes)
		{
			HashSet<Note> clipboard = new HashSet<Note>();
			HashSet<ArcTap> arcTaps = new HashSet<ArcTap>();
			foreach (Note note in notes)
			{
				if (note is ArcTap arcTap)
				{
					if (notes.Contains(arcTap.Arc))
					{
						continue;
					}
					arcTaps.Add(arcTap);
					clipboard.Add(arcTap.Clone() as Note);
				}
				else if (note is Arc arc)
				{
					Arc newArc = arc.Clone() as Arc;
					foreach (ArcTap arcTapOfArc in Services.Gameplay.Chart.GetAll<ArcTap>().Where(at => at.Arc == arc))
					{
						if (arcTaps.Contains(arcTapOfArc))
						{
							continue;
						}
						ArcTap newArcTap = arcTapOfArc.Clone() as ArcTap;
						newArcTap.Arc = newArc;
						clipboard.Add(newArcTap);
					}
					clipboard.Add(newArc);
				}
				else
				{
					clipboard.Add(note.Clone() as Note);
				}
			}
			return clipboard;
		}
	
		/// <summary>Clones clipboard notes into new instances, reattaching arc taps to the cloned arc so pasted notes form independent objects.</summary>
		private HashSet<Note> MakePaste(HashSet<Note> notes)
		{
			HashSet<Note> paste = new HashSet<Note>();
			foreach (Note note in notes)
			{
				if (note is Arc arc)
				{
					Arc newArc = arc.Clone() as Arc;
					foreach (Note noteOfArc in notes.Where(candidateNote => candidateNote is ArcTap at && at.Arc == arc))
					{
						ArcTap newArcTap = noteOfArc.Clone() as ArcTap;
						newArcTap.Arc = newArc;
						paste.Add(newArcTap);
					}
					paste.Add(newArc);
				}
				else if (note is ArcTap arcTap)
				{
					if (!notes.Contains(arcTap.Arc))
					{
						paste.Add(arcTap.Clone() as Note);
					}
				}
				else
				{
					paste.Add(note.Clone() as Note);
				}
			}
			return paste;
		}
	
		public Clipboard()
		{
			namedClipboards = new Dictionary<KeyCode, HashSet<Note>>();
		}
	}
	
}