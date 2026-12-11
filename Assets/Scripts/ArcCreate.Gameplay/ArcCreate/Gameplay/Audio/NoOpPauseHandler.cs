namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Inert IPauseButtonHandler assigned by PauseButton when PauseButtonMode is Disable, so pause-button input is ignored.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class NoOpPauseHandler : IPauseButtonHandler
	{
		public void OnClick()
		{
		}
	
		public void OnRelease()
		{
		}
	}
	
}