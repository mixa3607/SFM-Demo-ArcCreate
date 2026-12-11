using UnityEngine;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public struct Keystroke
{
	public KeyCode[] Modifiers;

	public KeyCode Key;

	public bool ActuateOnRelease;

	public bool ActuateOnHold;

	public bool WasExecuted
	{
		get
		{
			for (int i = 0; i < Modifiers.Length; i++)
			{
				if (!Input.GetKey(Modifiers[i]))
				{
					return false;
				}
			}
			if (ActuateOnHold)
			{
				return Input.GetKey(Key);
			}
			if (ActuateOnRelease)
			{
				return Input.GetKeyUp(Key);
			}
			return Input.GetKeyDown(Key);
		}
	}

	public Keystroke(KeyCode key, bool actuateOnHold, bool actuateOnRelease)
	{
		KeyCode[] modifiers = new KeyCode[0];
		Modifiers = modifiers;
		Key = key;
		ActuateOnHold = actuateOnHold;
		ActuateOnRelease = actuateOnRelease;
	}

	public Keystroke(KeyCode[] modifiers, KeyCode key, bool actuateOnHold, bool actuateOnRelease)
	{
		ActuateOnRelease = actuateOnRelease;
		Modifiers = modifiers;
		Key = key;
		ActuateOnHold = actuateOnHold;
	}
}
