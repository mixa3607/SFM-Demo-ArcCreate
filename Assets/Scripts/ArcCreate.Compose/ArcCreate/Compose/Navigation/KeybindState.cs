namespace ArcCreate.Compose.Navigation
{
	/// <summary>Result of Keybind.CheckKeybind, consumed by NavigationService.CheckKeybind to decide whether a multi-keystroke keybind has finished, is partially matched, or did not match.</summary>
	public enum KeybindState
	{
		/// <summary>All keystrokes of the keybind matched; the bound action is executed and the keybind index resets.</summary>
		Complete,
		/// <summary>The current keystroke matched but more keystrokes remain; the keybind index advances to await the next key.</summary>
		InProgress,
		/// <summary>The current keystroke did not match; the keybind index is reset to 0 if any key was pressed this frame.</summary>
		Invalid
	}
	
}