using System;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class PracticeTimingControl : MonoBehaviour
{
	[SerializeField]
	private GameplayData gameplayData;

	[SerializeField]
	private Button backButton;

	[SerializeField]
	private Button forwardButton;

	private void Awake()
	{
		backButton.onClick.AddListener(JumpBack);
		forwardButton.onClick.AddListener(JumpForward);
	}

	private void OnDestroy()
	{
		backButton.onClick.RemoveListener(JumpBack);
		forwardButton.onClick.RemoveListener(JumpForward);
	}

	private void JumpBack()
	{
		int audioTiming = Services.Audio.AudioTiming;
		float jumpSeconds = gameplayData.PlaybackSpeed.Value * 5000f;
		int jumpDuration = (int)Math.Round((double)jumpSeconds);
		int audioLength = Services.Audio.AudioLength;
		int timing = audioTiming - jumpDuration;
		if (timing < 0)
		{
			timing = 0;
		}
		else if (timing > audioLength)
		{
			timing = audioLength;
		}

		Services.Audio.Pause();
		Services.Audio.PlayWithDelay(timing, 200);
	}

	private void JumpForward()
	{
		int audioTiming = Services.Audio.AudioTiming;
		float jumpSeconds = gameplayData.PlaybackSpeed.Value * 5000f;
		int jumpDuration = (int)Math.Round((double)jumpSeconds);
		int audioLength = Services.Audio.AudioLength;
		int timing = audioTiming + jumpDuration;
		if (timing < 0)
		{
			timing = 0;
		}
		else if (timing > audioLength)
		{
			timing = audioLength;
		}

		Services.Audio.Pause();
		Services.Audio.PlayWithDelay(timing, 200);
	}

	private int JumpDuration(float speed)
	{
		float duration = speed * 5000f;
		double rounded = Math.Round((double)duration);
		return (int)rounded;
	}
}
