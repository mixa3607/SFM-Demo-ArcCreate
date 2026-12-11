using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice
{
	/// <summary>Practice-mode UI that drives playback speed and the looping A-B repeat range, resuming audio whenever the timeline leaves the selected range.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class PracticeMenu : MonoBehaviour
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private PracticeTimeline timeline;
	
		[Header("Speed")]
		[SerializeField]
		private SpeedSlider speedSlider;
	
		[SerializeField]
		private TMP_Text speedText;
	
		[SerializeField]
		[Header("Repeat")]
		private GameObject repeatOff;
	
		[SerializeField]
		private GameObject repeatOn;
	
		[SerializeField]
		private Button repeatOffButton;
	
		[SerializeField]
		private Button repeatOnButton;
	
		[SerializeField]
		private Button repeatFromButton;
	
		[SerializeField]
		private Button repeatToButton;
	
		/// <summary>Loop end point in milliseconds; clamped to the audio length and at least 1000 ms after repeatFromTiming.</summary>
		private int repeatToTiming;
	
		/// <summary>Loop start point in milliseconds; kept at least 1000 ms before repeatToTiming.</summary>
		private int repeatFromTiming;
	
		private bool repeat;
	
		private void Awake()
		{
			gameplayData.AudioClip.OnValueChange += OnClipChange;
			if (gameplayData.AudioClip.Value != null)
			{
				OnClipChange(gameplayData.AudioClip.Value);
			}
			speedSlider.OnValueChanged += OnSpeedChange;
			repeatOffButton.onClick.AddListener(TurnRepeatOff);
			repeatOnButton.onClick.AddListener(TurnRepeatOn);
			repeatFromButton.onClick.AddListener(SetRepeatFrom);
			repeatToButton.onClick.AddListener(SetRepeatTo);
		}
	
		private void OnDestroy()
		{
			gameplayData.AudioClip.OnValueChange -= OnClipChange;
			gameplayData.OnGameplayUpdate -= CheckRepeat;
			speedSlider.OnValueChanged -= OnSpeedChange;
			repeatOffButton.onClick.RemoveListener(TurnRepeatOff);
			repeatOnButton.onClick.RemoveListener(TurnRepeatOn);
			repeatFromButton.onClick.RemoveListener(SetRepeatFrom);
			repeatToButton.onClick.RemoveListener(SetRepeatTo);
		}
	
		private void OnClipChange(AudioClip clip)
		{
			timeline.LoadWaveformFor(clip);
			repeatFromTiming = 0;
			repeatToTiming = (int)Math.Round(clip.length * 1000f);
			UpdateRepeatRange();
		}
	
		private void OnSpeedChange(float speed)
		{
			speedText.text = speed.ToString("f2") + "x";
			gameplayData.PlaybackSpeed.Value = speed;
		}
	
		private void TurnRepeatOff()
		{
			GameObject gameObject = repeatOff;
			repeat = false;
			gameObject.SetActive(value: true);
			repeatOn.SetActive(value: false);
			UpdateRepeatRange();
			gameplayData.OnGameplayUpdate -= CheckRepeat;
		}
	
		private void TurnRepeatOn()
		{
			GameObject gameObject = repeatOff;
			repeat = true;
			gameObject.SetActive(value: false);
			repeatOn.SetActive(value: true);
			UpdateRepeatRange();
			gameplayData.OnGameplayUpdate += CheckRepeat;
		}
	
		private void SetRepeatFrom()
		{
			repeatFromTiming = Services.Audio.AudioTiming;
			UpdateRepeatRange();
		}
	
		private void SetRepeatTo()
		{
			repeatToTiming = Services.Audio.AudioTiming;
			UpdateRepeatRange();
		}
	
		/// <summary>Orders the two loop endpoints, enforces a 1000 ms minimum span, and pushes the range to PracticeTimeline for waveform display.</summary>
		private void UpdateRepeatRange()
		{
			if (repeatFromTiming > repeatToTiming)
			{
				int swapTiming = repeatFromTiming;
				repeatFromTiming = repeatToTiming;
				repeatToTiming = swapTiming;
			}
			repeatToTiming = Mathf.Clamp(repeatToTiming, repeatFromTiming + 1000, Services.Audio.AudioLength);
			repeatFromTiming = Mathf.Clamp(repeatFromTiming, 0, repeatToTiming - 1000);
			timeline.SetRepeatRange(repeat, repeatFromTiming, repeatToTiming);
		}
	
		/// <summary>Gameplay-update hook that restarts playback from the loop start once the audio timing leaves the repeat range while playing.</summary>
		private void CheckRepeat(int chartTiming)
		{
			int audioTiming = Services.Audio.AudioTiming;
			int audioLength = Services.Audio.AudioLength;
			float toleranceMs = gameplayData.PlaybackSpeed.Value * 200f;
			bool outsideRepeatRange = repeatFromTiming - toleranceMs > audioTiming || audioTiming > repeatToTiming;
			bool atAudioEnd = audioTiming >= audioLength - 100 && repeatToTiming >= audioLength - 100;
			bool isPlaying = Services.Audio.IsPlaying;
			if (!(outsideRepeatRange & isPlaying))
			{
				if (!atAudioEnd)
				{
					return;
				}
				if (gameObject.activeInHierarchy)
				{
					return;
				}
			}
			Services.Audio.Pause();
			Services.Audio.PlayWithDelay(repeatFromTiming, 200);
		}
	}
	
}