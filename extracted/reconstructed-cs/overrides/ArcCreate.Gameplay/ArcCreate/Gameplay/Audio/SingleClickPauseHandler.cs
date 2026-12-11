namespace ArcCreate.Gameplay.Audio;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class SingleClickPauseHandler : IPauseButtonHandler
{
	private readonly PauseButton parent;

	public SingleClickPauseHandler(PauseButton parent)
	{
		OnRelease();
		this.parent = parent;
	}

	public void OnClick()
	{
		parent.OnActivation.Invoke();
	}

	public void OnRelease()
	{
	}
}
