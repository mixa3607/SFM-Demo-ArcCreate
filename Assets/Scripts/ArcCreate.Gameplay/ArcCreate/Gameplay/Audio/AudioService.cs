using System;
using System.Collections.Generic;
using ArcCreate.Data;
using ArcCreate.Gameplay.Hitsound;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Drives chart/audio timing from the AudioSource and optional VideoPlayer, exposing pause/resume/resume-returnable playback control to the gameplay manager.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class AudioService : MonoBehaviour, IAudioService, IAudioControl
	{
		[SerializeField]
		private AudioSource audioSource;
	
		[SerializeField]
		private VideoPlayer videoPlayer;
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Slider timingSlider;
	
		private int startTime;
	
		private double dspStartPlayingTime;
	
		private double realStartPlayingTime;
	
		/// <summary>When set, audio timing holds at the start position until the scheduled DSP start time is reached.</summary>
		private bool stationaryBeforeStart;
	
		private int audioTiming;
	
		private float playbackSpeed = 1f;
	
		private int lastPausedTiming;
	
		/// <summary>Makes the next pause jump back to onPauseReturnTo instead of keeping the current position.</summary>
		private bool returnOnPause;
	
		/// <summary>Chart timing restored when a returnable resume is followed by a pause.</summary>
		private int onPauseReturnTo;
	
		private bool isStationary;
	
		private float updatePace = 1f;
	
		private bool audioEndReported;
	
		public AudioSource AudioSource => audioSource;
	
		public VideoPlayer VideoPlayer => videoPlayer;
	
		public int ChartTiming
		{
			get => audioTiming - FullOffset;
			set => AudioTiming = value + FullOffset;
		}
	
		public int AudioTiming
		{
			get => audioTiming;
			set
			{
				audioTiming = value;
				float sliderValue = 0f;
				if (AudioLength > 0)
				{
					float ratio = (float)value / AudioLength;
					if (!(0f > ratio))
					{
						sliderValue = (ratio > 1f) ? 1f : ratio;
					}
				}
				timingSlider.value = sliderValue;
				if (!audioSource.isPlaying)
				{
					if (videoPlayer.enabled)
					{
						float time = (float)(value - GlobalOffset) / 1000f;
						float length = (float)videoPlayer.length;
						if (0f > time)
						{
							time = 0f;
						}
						else if (time > length)
						{
							time = length;
						}
						videoPlayer.time = time;
						videoPlayer.Play();
						videoPlayer.Pause();
					}
				}
				else
				{
					audioSource.Stop();
					if (videoPlayer.enabled)
					{
						videoPlayer.Pause();
					}
					Play(audioTiming);
				}
				Services.Chart.ResetJudge();
			}
		}
	
		public int AudioLength { get; private set; }
	
		public bool IsPlaying => audioSource.isPlaying;
	
		public bool IsPlayingAndNotStationary => (audioSource.isPlaying && !isStationary) || IsRendering;
	
		public bool IsLoaded => audioSource.clip != null;
	
		public bool IsRendering { get; set; }
	
		public AudioClip AudioClip
		{
			get => audioSource.clip;
			set
			{
				audioSource.clip = value;
				AudioLength = (int)Math.Round(value.length * 1000f);
			}
		}
	
		public AudioClip TapHitsoundClip => Services.Hitsound.TapHitsoundClip;
	
		public AudioClip ArcHitsoundClip => Services.Hitsound.ArcHitsoundClip;
	
		public Dictionary<string, AudioClip> SfxAudioClips => Services.Hitsound.SfxAudioClips;
	
		private int FullOffset
		{
			get
			{
				int chartOffset = Values.ChartAudioOffset;
				float offset = (float)Settings.GlobalAudioOffset.Value * playbackSpeed;
				return (int)Math.Round(offset) + chartOffset;
			}
		}
	
		private int GlobalOffset
		{
			get
			{
				float offset = (float)Settings.GlobalAudioOffset.Value * playbackSpeed;
				return (int)Math.Round(offset);
			}
		}
	
		public void SetAudioTimingSilent(int timing)
		{
			audioTiming = timing;
			if (videoPlayer.enabled)
			{
				float time = (float)timing / 1000f;
				float length = (float)videoPlayer.length;
				if (0f > time)
				{
					time = 0f;
				}
				else if (time > length)
				{
					time = length;
				}
				videoPlayer.time = time;
				videoPlayer.Play();
				videoPlayer.Pause();
			}
			float sliderValue = 0f;
			if (AudioLength > 0)
			{
				float ratio = (float)timing / AudioLength;
				if (!(0f > ratio))
				{
					sliderValue = (ratio > 1f) ? 1f : ratio;
				}
			}
			timingSlider.value = sliderValue;
		}
	
		public void UpdateTime()
		{
			double dspTime = AudioSettings.dspTime;
			if (audioSource.isPlaying)
			{
				if (!Application.isMobilePlatform && !Settings.SyncToDSPTime.Value)
				{
					audioTiming = Mathf.RoundToInt(audioSource.time * 1000f);
				}
				else
				{
					isStationary = stationaryBeforeStart && dspStartPlayingTime >= dspTime;
					double currentDspTime = stationaryBeforeStart
						? Math.Max(dspTime, dspStartPlayingTime)
						: dspTime;
					float dspElapsed = (float)((currentDspTime - dspStartPlayingTime) * 1000.0 * playbackSpeed);
					double roundedDspElapsed = Math.Round(dspElapsed);
					float realElapsed = (float)(((double)Time.realtimeSinceStartup - realStartPlayingTime) * 1000.0 * playbackSpeed);
					int realElapsedMs = (int)Math.Round(realElapsed);
					if (Mathf.Epsilon > realElapsedMs)
					{
						updatePace = 1f;
					}
					else
					{
						float ratio = (float)(int)roundedDspElapsed / realElapsedMs;
						updatePace = (ratio - updatePace) * 0.1f + updatePace;
					}
					if (!stationaryBeforeStart || currentDspTime > dspStartPlayingTime)
					{
						audioTiming = (int)Math.Round(realElapsedMs * updatePace) + startTime - FullOffset;
					}
				}
				float sliderValue = 0f;
				if (AudioLength > 0)
				{
					float ratio = (float)audioTiming / AudioLength;
					if (!(0f > ratio))
					{
						sliderValue = (ratio > 1f) ? 1f : ratio;
					}
				}
				timingSlider.value = sliderValue;
				return;
			}
			if (audioSource.clip != null)
			{
				int endThreshold = Math.Max(AudioLength - 100, 0);
				if (audioTiming >= endThreshold)
				{
					OnAudioEnd();
				}
			}
		}
	
		public void PauseButtonPressed()
		{
			if (audioSource.isPlaying)
			{
				lastPausedTiming = audioTiming;
				audioSource.Stop();
				if (videoPlayer.enabled)
				{
					videoPlayer.Pause();
				}
				if (returnOnPause)
				{
					int timing = onPauseReturnTo;
					lastPausedTiming = onPauseReturnTo;
					AudioTiming = timing;
				}
				Screen.autorotateToLandscapeLeft = true;
				Screen.autorotateToLandscapeRight = true;
				Screen.autorotateToPortrait = false;
				Screen.autorotateToPortraitUpsideDown = false;
			}
			else
			{
				int timing = lastPausedTiming;
				stationaryBeforeStart = true;
				returnOnPause = false;
				Play(timing);
			}
		}
	
		public void Pause()
		{
			lastPausedTiming = audioTiming;
			audioSource.Stop();
			if (videoPlayer.enabled)
			{
				videoPlayer.Pause();
			}
			if (returnOnPause)
			{
				int timing = onPauseReturnTo;
				lastPausedTiming = onPauseReturnTo;
				AudioTiming = timing;
			}
			Screen.autorotateToLandscapeLeft = true;
			Screen.autorotateToLandscapeRight = true;
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
		}
	
		public void Stop()
		{
			audioSource.Stop();
			if (videoPlayer.enabled)
			{
				videoPlayer.Stop();
			}
			lastPausedTiming = 0;
			AudioTiming = 0;
			Screen.autorotateToLandscapeLeft = true;
			Screen.autorotateToLandscapeRight = true;
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
		}
	
		public void PlayImmediately(int timing)
		{
			stationaryBeforeStart = false;
			returnOnPause = false;
			Play(timing);
		}
	
		public void PlayWithDelay(int timing, int delayMs)
		{
			stationaryBeforeStart = false;
			returnOnPause = false;
			Play(timing, delayMs);
		}
	
		public void ResumeImmediately(bool resetJudge = true)
		{
			stationaryBeforeStart = true;
			int timing = lastPausedTiming;
			returnOnPause = false;
			Play(timing, 0, resetJudge);
		}
	
		public void ResumeWithDelay(int delayMs, bool resetJudge = true)
		{
			stationaryBeforeStart = true;
			returnOnPause = false;
			Play(lastPausedTiming, delayMs, resetJudge);
		}
	
		public void ResumeReturnableImmediately()
		{
			int timing = lastPausedTiming;
			onPauseReturnTo = audioTiming;
			stationaryBeforeStart = true;
			returnOnPause = true;
			Play(timing);
		}
	
		public void ResumeReturnableWithDelay(int delayMs)
		{
			int timing = lastPausedTiming;
			onPauseReturnTo = audioTiming;
			stationaryBeforeStart = true;
			returnOnPause = true;
			Play(timing, delayMs);
		}
	
		public void SetResumeAt(int timing)
		{
			lastPausedTiming = timing;
		}
	
		public void SetReturnOnPause(bool cond, int timing = 0)
		{
			returnOnPause = cond;
			onPauseReturnTo = timing;
		}
	
		public async UniTask PrepareVideoPlayback()
		{
			if (videoPlayer.enabled)
			{
				videoPlayer.Prepare();
				await UniTask.WaitUntil(() => videoPlayer.isPrepared);
			}
		}
	
		/// <summary>Starts audio (and video) at the given chart timing after the delay, scheduling against DSP time; delays under 500ms are expanded when video is enabled.</summary>
		private void Play(int timing = 0, int delay = 0, bool resetJudge = true)
		{
			if (delay <= 0)
			{
				delay = 0;
			}
			int actualDelay = videoPlayer.enabled ? Math.Max(delay, 500) : delay;
			int startTiming = (timing < AudioLength - 1) ? timing : 0;
			if (startTiming < 0)
			{
				stationaryBeforeStart = false;
				startTiming = 0;
			}
			audioTiming = stationaryBeforeStart ? startTiming : startTiming - actualDelay;
			updatePace = 1f;
			if (resetJudge)
			{
				Services.Chart.ResetJudge();
			}
			audioSource.time = startTiming / 1000f;
			dspStartPlayingTime = AudioSettings.dspTime + actualDelay / 1000.0;
			realStartPlayingTime = Time.realtimeSinceStartup + actualDelay / 1000.0;
			startTime = startTiming + FullOffset;
			if (actualDelay > 0)
			{
				audioSource.PlayScheduled(dspStartPlayingTime);
			}
			else
			{
				audioSource.Play();
			}
			if (videoPlayer.enabled)
			{
				int videoTiming = startTiming - GlobalOffset;
				StartDelayedVideoPlayback(videoTiming, actualDelay).Forget();
			}
			Screen.autorotateToLandscapeLeft = false;
			Screen.autorotateToLandscapeRight = false;
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
			audioEndReported = false;
		}
	
		private async UniTask StartDelayedVideoPlayback(int timing, int delay)
		{
			videoPlayer.Pause();
			if (timing < 0)
			{
				delay -= timing;
				timing = 0;
			}
			float time = (float)timing / 1000f;
			float length = (float)videoPlayer.length;
			if (0f > time)
			{
				time = 0f;
			}
			else if (time > length)
			{
				time = length;
			}
			videoPlayer.time = time;
			videoPlayer.Prepare();
			await UniTask.Delay(delay);
			videoPlayer.Play();
		}
	
		private void Awake()
		{
			gameplayData.AudioClip.OnValueChange += OnClipLoad;
			Settings.MusicAudio.OnValueChanged.AddListener(OnMusicAudioSettings);
			float volume = Settings.MusicAudio.Value;
			if (0f > volume)
			{
				volume = 0f;
			}
			else if (volume > 1f)
			{
				volume = 1f;
			}
			audioSource.volume = volume;
			gameplayData.PlaybackSpeed.OnValueChange += OnPlaybackSpeedChange;
			float speed = gameplayData.PlaybackSpeed.Value;
			playbackSpeed = speed;
			audioSource.pitch = speed;
			videoPlayer.playbackSpeed = speed;
			if ((!audioSource.isPlaying || isStationary) && !IsRendering)
			{
				return;
			}
			if (!Application.isMobilePlatform && !Settings.SyncToDSPTime.Value)
			{
				return;
			}
			Pause();
			int timing = lastPausedTiming;
			stationaryBeforeStart = true;
			returnOnPause = false;
			Play(timing, 200, resetJudge: false);
		}
	
		private void OnDestroy()
		{
			gameplayData.AudioClip.OnValueChange -= OnClipLoad;
			Settings.MusicAudio.OnValueChanged.RemoveListener(OnMusicAudioSettings);
			gameplayData.PlaybackSpeed.OnValueChange -= OnPlaybackSpeedChange;
		}
	
		private void OnPlaybackSpeedChange(float value)
		{
			playbackSpeed = value;
			audioSource.pitch = value;
			videoPlayer.playbackSpeed = value;
			if ((!audioSource.isPlaying || isStationary) && !IsRendering)
			{
				return;
			}
			if (!Application.isMobilePlatform && !Settings.SyncToDSPTime.Value)
			{
				return;
			}
			Pause();
			int timing = lastPausedTiming;
			stationaryBeforeStart = true;
			returnOnPause = false;
			Play(timing, 200, resetJudge: false);
		}
	
		private void OnClipLoad(AudioClip clip)
		{
			audioSource.clip = clip;
			AudioLength = (int)Math.Round(clip.length * 1000f);
		}
	
		private void SetEnableAutorotation(bool enable)
		{
			Screen.autorotateToLandscapeLeft = enable;
			Screen.autorotateToLandscapeRight = enable;
			Screen.autorotateToPortrait = false;
			Screen.autorotateToPortraitUpsideDown = false;
		}
	
		private void OnMusicAudioSettings(float volume)
		{
			if (0f > volume)
			{
				volume = 0f;
			}
			else if (volume > 1f)
			{
				volume = 1f;
			}
			audioSource.volume = volume;
		}
	
		private void OnAudioEnd()
		{
			if (!audioEndReported && Values.ShouldNotifyOnAudioEnd)
			{
				if (!gameplayData.EnablePracticeMode.Value)
				{
					PlayResult playResult = Services.Score.GetPlayResult();
					gameplayData.NotifyPlayComplete(playResult);
					Screen.autorotateToLandscapeLeft = true;
					Screen.autorotateToLandscapeRight = true;
					Screen.autorotateToPortrait = false;
					Screen.autorotateToPortraitUpsideDown = false;
				}
			}
			audioEndReported = true;
		}
	
		private void UpdateSlider(float timing)
		{
			float sliderValue = 0f;
			if (AudioLength > 0)
			{
				float ratio = timing / AudioLength;
				if (!(0f > ratio))
				{
					sliderValue = (ratio > 1f) ? 1f : ratio;
				}
			}
			timingSlider.value = sliderValue;
		}
	}
	
}