using System;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice
{
	/// <summary>Binds the practice-mode back/forward buttons and seeks audio by a playback-speed-scaled step, clamping to the track length.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class PracticeTimingControl : MonoBehaviour
	{
		/// <summary>Supplies PlaybackSpeed, which scales the seek step so faster playback jumps proportionally further.</summary>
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
	
		/// <summary>Seeks back by 5000 ms times the playback speed, clamps the target to [0, audio length], then resumes playback after a 200 ms delay.</summary>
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
	
		/// <summary>Seeks forward by 5000 ms times the playback speed, clamps the target to [0, audio length], then resumes playback after a 200 ms delay.</summary>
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
	
		/// <summary>Converts a playback speed multiplier into a seek step of 5000 ms per unit, rounded to the nearest millisecond.</summary>
		private int JumpDuration(float speed)
		{
			float duration = speed * 5000f;
			double rounded = Math.Round((double)duration);
			return (int)rounded;
		}
	}
	
}