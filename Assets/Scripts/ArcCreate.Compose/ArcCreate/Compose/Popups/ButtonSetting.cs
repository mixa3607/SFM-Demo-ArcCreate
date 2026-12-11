using System;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Describes a single button shown by TextDialog.Setup: its label, press callback, and visual color.</summary>
	public struct ButtonSetting
	{
		/// <summary>Label displayed on the instantiated dialog button.</summary>
		public string Text;
	
		/// <summary>Action invoked when the dialog button is pressed.</summary>
		public Action Callback;
	
		/// <summary>Selects the button tint from TextDialog's buttonColors palette.</summary>
		public ButtonColor ButtonColor;
	}
	
}