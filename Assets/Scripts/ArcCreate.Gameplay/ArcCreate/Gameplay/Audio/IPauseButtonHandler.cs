namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Strategy interface for pause-button input modes; PauseButton selects an implementation (single click, double click, hold, or no-op) from Settings.PauseButtonMode and forwards pointer down/up events to it.</summary>
	public interface IPauseButtonHandler
	{
		/// <summary>Called by PauseButton.OnPointerDown when the pause button is pressed.</summary>
		void OnClick();
	
		/// <summary>Called by PauseButton.OnPointerUp when the press ends, letting the handler detect taps versus holds.</summary>
		void OnRelease();
	}
	
}