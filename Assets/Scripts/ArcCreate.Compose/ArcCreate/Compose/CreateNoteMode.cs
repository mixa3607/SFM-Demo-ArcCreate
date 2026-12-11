namespace ArcCreate.Compose
{
	/// <summary>Note-creation tool currently selected in the palette, consumed by NoteCreation to place notes and by NotePallete for highlight state.</summary>
	public enum CreateNoteMode
	{
		/// <summary>No creation tool active; NotePallete.RequirePallete fails and the lane cursor is disabled while in this mode.</summary>
		Idle,
		Tap,
		Hold,
		Arc,
		Trace,
		/// <summary>Arc tap note attached to an existing arc rather than starting a new arc.</summary>
		ArcTap
	}
	
}