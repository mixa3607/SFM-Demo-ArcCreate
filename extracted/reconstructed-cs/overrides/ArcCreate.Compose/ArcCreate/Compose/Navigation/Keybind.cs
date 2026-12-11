using UnityEngine;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class Keybind
{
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

	public void Reset()
	{
		index = 0;
	}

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
