using UnityEngine;

namespace ArcCreate.Gameplay.Audio;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class DoubleClickPauseHandler : IPauseButtonHandler
{
	private readonly PauseButton parent;

	private readonly float maxDuration;

	private float lastClickAt = float.MinValue;

	public DoubleClickPauseHandler(PauseButton parent, float maxDuration)
	{
		OnClick();
		this.maxDuration = maxDuration;
		this.parent = parent;
	}

	public void OnClick()
	{
	}

	public void OnRelease()
	{
		float previousClickAt = lastClickAt;
		float now = Time.time;
		lastClickAt = now;
		if (previousClickAt + maxDuration >= now)
		{
			lastClickAt = float.MinValue;
			parent.OnActivation.Invoke();
		}
	}
}
