using UnityEngine;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>A parsed multi-keystroke hotkey bound to an IAction; NavigationService polls it every frame and executes the action once the keystroke sequence completes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class Keybind
	{
		/// <summary>Zero-based position of the next expected keystroke in the sequence; reset to 0 when the sequence completes, is interrupted by unrelated input, or is cancelled.</summary>
		private int index;
	
		public IAction Action { get; set; }
	
		public Keystroke[] Keystrokes { get; private set; }
	
		public int Priority { get; set; }
	
		public int CurrentIndex => index;
	
		public Keybind(Keystroke[] keystrokes, IAction action)
		{
			Keystrokes = keystrokes;
			Action = action;
		}
	
		/// <summary>Rewinds the sequence so the keybind must be entered again from its first keystroke, e.g. after another action starts.</summary>
		public void Reset()
		{
			index = 0;
		}
	
		/// <summary>Advances the keystroke sequence based on current input, returning Invalid (with reset on any key press), InProgress, or Complete when the final keystroke matches.</summary>
		public KeybindState CheckKeybind()
		{
			Keystroke keystroke = Keystrokes[index];
			if (!keystroke.WasExecuted)
			{
				if (Input.anyKeyDown)
				{
					index = 0;
				}
				return KeybindState.Invalid;
			}
			if (index != Keystrokes.Length - 1)
			{
				index++;
				return KeybindState.InProgress;
			}
			index = 0;
			return KeybindState.Complete;
		}
	}
	
}