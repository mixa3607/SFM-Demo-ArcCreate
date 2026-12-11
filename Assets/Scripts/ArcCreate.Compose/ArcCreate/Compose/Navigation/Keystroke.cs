using UnityEngine;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>A single key combination within a keybind, holding the required modifier keys and the actuation mode used to poll Unity input.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public struct Keystroke
	{
		/// <summary>Keys that must all be held down for this keystroke to actuate.</summary>
		public KeyCode[] Modifiers;
	
		/// <summary>The primary key whose input state determines whether the keystroke actuates.</summary>
		public KeyCode Key;
	
		/// <summary>When true, the keystroke actuates on key-up instead of key-down.</summary>
		public bool ActuateOnRelease;
	
		/// <summary>When true, the keystroke stays actuated while the key is held and takes precedence over the release and press modes.</summary>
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
	
}