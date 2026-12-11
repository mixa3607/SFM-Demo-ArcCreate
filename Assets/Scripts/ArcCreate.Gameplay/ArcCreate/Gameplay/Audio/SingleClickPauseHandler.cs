namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Pause button handler for ClickOnce mode that triggers the parent PauseButton's activation on a single pointer down.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class SingleClickPauseHandler : IPauseButtonHandler
	{
		private readonly PauseButton parent;
	
		public SingleClickPauseHandler(PauseButton parent)
		{
			OnRelease();
			this.parent = parent;
		}
	
		/// <summary>Fires the owning PauseButton's OnActivation event immediately, pausing without any double-click or hold delay.</summary>
		public void OnClick()
		{
			parent.OnActivation.Invoke();
		}
	
		/// <summary>No-op release callback required by IPauseButtonHandler since ClickOnce mode acts entirely on pointer down.</summary>
		public void OnRelease()
		{
		}
	}
	
}