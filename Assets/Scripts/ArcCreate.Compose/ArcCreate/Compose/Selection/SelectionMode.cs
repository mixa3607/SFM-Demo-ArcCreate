namespace ArcCreate.Compose.Selection
{
	/// <summary>Filters which note under the cursor a selection operation may pick, based on its current selection state.</summary>
	public enum SelectionMode
	{
		/// <summary>Accepts any note under the cursor, preferring the next unselected hit after the last selected one.</summary>
		Any,
		/// <summary>Accepts only notes already in the current selection, used when removing notes.</summary>
		Selected,
		/// <summary>Accepts only notes not yet selected, used when adding notes.</summary>
		Deselected
	}
	
}