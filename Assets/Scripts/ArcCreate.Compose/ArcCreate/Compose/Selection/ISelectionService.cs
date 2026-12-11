using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Selection
{
	/// <summary>Exposes the editor's current note selection and notifications, implemented by SelectionService.</summary>
	public interface ISelectionService
	{
		/// <summary>Live set of currently selected notes; callers must treat it as read-only.</summary>
		HashSet<Note> SelectedNotes { get; }
	
		event Action<HashSet<Note>> OnSelectionChange;
	
		/// <summary>Replaces the entire selection with the given notes, filtering out non-editable ones.</summary>
		void SetSelection(IEnumerable<Note> notes);
	
		/// <summary>Drops any selected notes among the supplied events, used when chart events are removed or edited.</summary>
		void RemoveFromSelection(IEnumerable<ArcEvent> events);
	}
	
}