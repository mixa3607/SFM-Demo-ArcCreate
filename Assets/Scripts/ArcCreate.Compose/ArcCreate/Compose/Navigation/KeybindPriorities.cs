namespace ArcCreate.Compose.Navigation
{
	/// <summary>Ordered keybind priority tiers: when several navigation contexts can handle the same input, the handler with the higher value wins.</summary>
	public static class KeybindPriorities
	{
		public const int Mirror = 9000;
	
		public const int Clipboard = 8000;
	
		public const int Delete = 7000;
	
		public const int Selection = 6000;
	
		public const int NoteCreation = 5000;
	
		public const int Playback = 4000;
	
		public const int Grid = 3000;
	
		public const int Measurer = 2000;
	
		public const int Dragging = 1000;
	
		public const int FreeCamera = 0;
	
		/// <summary>Reserved top-priority value so sub-mode confirm handlers override every other context.</summary>
		public const int SubConfirm = 999999;
	
		/// <summary>Reserved top-priority value for sub-mode cancel handlers, ranked just below SubConfirm.</summary>
		public const int SubCancel = 999998;
	}
	
}