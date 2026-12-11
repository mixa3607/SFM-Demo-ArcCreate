using System;
using ArcCreate.Gameplay.Audio.Practice;
using ArcCreate.SceneTransition;
using ArcCreate.Utility.Extension;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Owns the in-game pause screen: wires the pause button and play/retry/return actions, toggles practice controls and swapped layouts, and pauses audio on mobile audio-config changes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class PauseMenu : MonoBehaviour
	{
		[SerializeField]
		private StringSO retryCount;
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private PauseButton pauseButton;
	
		[SerializeField]
		private RectTransform pauseButtonRect;
	
		[SerializeField]
		private Camera uiCamera;
	
		[SerializeField]
		private GameObject pauseScreen;
	
		[SerializeField]
		private Button[] playButtons;
	
		[SerializeField]
		private Button[] retryButtons;
	
		[SerializeField]
		private Button[] returnButtons;
	
		[SerializeField]
		private PracticeMenu practiceMenu;
	
		[SerializeField]
		private PracticeTimingControl practiceTimingControl;
	
		[SerializeField]
		private GameObject pauseControl;
	
		[SerializeField]
		private GameObject normalLayout;
	
		[SerializeField]
		private GameObject reversedLayout;
	
		[SerializeField]
		private GameObject promptAudioConfigChange;
	
		/// <summary>Transition sequence (sound, tiles, retry-count overlay, decoration) played when the chart is restarted.</summary>
		private TransitionSequence retryTransition;
	
		private void Awake()
		{
			pauseButton.OnActivation.AddListener(OnPauseButton);
			foreach (Button button in playButtons)
			{
				button.onClick.AddListener(OnPlayButton);
			}
	
			foreach (Button button in retryButtons)
			{
				button.onClick.AddListener(OnRetryButton);
			}
	
			foreach (Button button in returnButtons)
			{
				button.onClick.AddListener(OnReturnButton);
			}
	
			Application.focusChanged += OnFocusChange;
			gameplayData.EnablePracticeMode.OnValueChange += SetPracticeMode;
	
			bool enablePracticeMode = gameplayData.EnablePracticeMode.Value;
			practiceMenu.gameObject.SetActive(enablePracticeMode);
			practiceTimingControl.gameObject.SetActive(enablePracticeMode);
			pauseControl.SetActive(!enablePracticeMode);
	
			Settings.SwitchResumeAndRetryPosition.OnValueChanged.AddListener(OnSwitchLayoutSettings);
			bool reversed = Settings.SwitchResumeAndRetryPosition.Value;
			normalLayout.SetActive(!reversed);
			reversedLayout.SetActive(reversed);
	
			retryTransition = new TransitionSequence()
				.OnShow()
				.AddTransition(new SoundTransition(TransitionScene.Sound.Retry))
				.OnBoth()
				.AddTransition(new TriangleTileTransition())
				.AddTransition(new PlayRetryCountTransition())
				.AddTransition(new DecorationTransition());
	
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.IPhonePlayer || platform == RuntimePlatform.Android)
			{
				AudioSettings.OnAudioConfigurationChanged += OnAudioConfig;
			}
		}
	
		private void OnSwitchLayoutSettings(bool reversed)
		{
			normalLayout.SetActive(!reversed);
			reversedLayout.SetActive(reversed);
		}
	
		private void OnDestroy()
		{
			pauseButton.OnActivation.RemoveListener(OnPauseButton);
			foreach (Button button in playButtons)
			{
				button.onClick.RemoveListener(OnPlayButton);
			}
	
			foreach (Button button in retryButtons)
			{
				button.onClick.RemoveListener(OnRetryButton);
			}
	
			foreach (Button button in returnButtons)
			{
				button.onClick.RemoveListener(OnReturnButton);
			}
	
			Application.focusChanged -= OnFocusChange;
			gameplayData.EnablePracticeMode.OnValueChange -= SetPracticeMode;
	
			RuntimePlatform platform = Application.platform;
			if (platform == RuntimePlatform.IPhonePlayer || platform == RuntimePlatform.Android)
			{
				AudioSettings.OnAudioConfigurationChanged -= OnAudioConfig;
			}
		}
	
		/// <summary>On mobile, pauses playback and shows the audio-config prompt when the output device changes mid-play.</summary>
		private void OnAudioConfig(bool deviceWasChanged)
		{
			if (deviceWasChanged)
			{
				Services.Audio.Pause();
				promptAudioConfigChange.SetActive(true);
			}
		}
	
		/// <summary>Opens the pause menu when the application loses focus, so gameplay does not continue in the background.</summary>
		private void OnFocusChange(bool focused)
		{
			OnPauseButton();
		}
	
		/// <summary>Opens the pause screen when allowed, ignoring presses near the end of the chart (within 1000ms of the audio length) and requiring every current touch to be inside the pause button bounds.</summary>
		private void OnPauseButton()
		{
			if (!Values.EnablePauseMenu)
			{
				return;
			}
	
			if (!Services.Audio.IsPlayingAndNotStationary)
			{
				int audioTiming = Services.Audio.AudioTiming;
				int audioLength = Services.Audio.AudioLength;
				if (audioTiming < audioLength - 1000)
				{
					return;
				}
			}
	
			int touchCount = Input.touchCount;
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				if (!RectTransformUtility.RectangleContainsScreenPoint(pauseButtonRect, touch.position, uiCamera))
				{
					return;
				}
			}
	
			pauseScreen.SetActive(true);
			Services.Audio.Pause();
		}
	
		private void OnPlayButton()
		{
			pauseScreen.SetActive(false);
			Services.Audio.ResumeWithDelay(Values.DelayBeforeAudioResume, resetJudge: false);
			Services.Judgement.RefreshInputHandler();
			DisablePauseButton().Forget();
		}
	
		private void OnRetryButton()
		{
			Values.RetryCount++;
			retryCount.Value = TextFormat.FormatRetryCount(Values.RetryCount + 1);
			pauseScreen.SetActive(false);
			Services.Judgement.RefreshInputHandler();
			StartRetry().Forget();
		}
	
		/// <summary>Plays the retry transition, rewinds audio timing to -2000ms, then restarts audio after the configured delay and briefly disables the pause button.</summary>
		private async UniTask StartRetry()
		{
			await retryTransition.Show();
			Services.Audio.AudioTiming = -2000;
			await retryTransition.Hide();
			if (!pauseScreen.activeInHierarchy)
			{
				Services.Audio.PlayWithDelay(0, Values.DelayBeforeAudioStart);
			}
	
			await DisablePauseButton();
		}
	
		/// <summary>Temporarily disables the pause button for one second to absorb stray input during a transition.</summary>
		private async UniTask DisablePauseButton()
		{
			pauseButton.Interactable = false;
			await UniTask.Delay(1000);
			pauseButton.Interactable = true;
		}
	
		/// <summary>Switches back to the chart-select scene with the shared tile/decoration transition.</summary>
		private void OnReturnButton()
		{
			TransitionSequence transition = new TransitionSequence()
				.OnShow()
				.AddTransition(new TriangleTileTransition())
				.OnBoth()
				.AddTransition(new DecorationTransition());
	
			SceneTransitionManager.Instance.SetTransition(transition);
			SceneTransitionManager.Instance.SwitchScene("Select", null, null).Forget();
		}
	
		/// <summary>Shows the practice menu and timing control in practice mode, otherwise the normal pause control layout.</summary>
		private void SetPracticeMode(bool enable)
		{
			practiceMenu.gameObject.SetActive(enable);
			practiceTimingControl.gameObject.SetActive(enable);
			pauseControl.SetActive(!enable);
		}
	}
	
}