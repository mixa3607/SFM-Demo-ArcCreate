using System;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay;
using ArcCreate.Utility;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Editor playback scope that wires the timeline UI to audio play/pause/return/stop, timing navigation, and playback-speed controls.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Playback")]
	public class TimelineService : MonoBehaviour, ITimelineService
	{
		[SerializeField]
		private WaveformDisplay waveformDisplay;
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[Header("Markers")]
		[SerializeField]
		private Marker timingMarker;
	
		[SerializeField]
		private Marker returnTimingMarker;
	
		[Header("Playback control")]
		[SerializeField]
		private Button pauseButton;
	
		[SerializeField]
		private GameObject pauseHighlight;
	
		[SerializeField]
		private Button playButton;
	
		[SerializeField]
		private GameObject playHighlight;
	
		[SerializeField]
		private Button playReturnButton;
	
		[SerializeField]
		private GameObject playReturnHighlight;
	
		[SerializeField]
		private Button stopButton;
	
		/// <summary>Initial frame delay before a held timing-navigation key starts auto-repeating.</summary>
		[SerializeField]
		[Header("Timing navigation")]
		private int rapidStartingCount = 20;
	
		/// <summary>Frames removed from the auto-repeat interval after each repeated navigation step.</summary>
		[SerializeField]
		private int rapidDecreaseRate = 5;
	
		/// <summary>Whether the waveform keeps following playback; cleared when the user drags or scrolls the waveform.</summary>
		private bool shouldFocusWaveformView;
	
		public int ViewFromTiming => waveformDisplay.ViewFromTiming;
	
		public int ViewToTiming => waveformDisplay.ViewToTiming;
	
		private bool IsPlaying
		{
			get
			{
				if (Services.Gameplay != null)
				{
					return Services.Gameplay.Audio.IsPlaying;
				}
				return false;
			}
		}
	
		[RequireGameplayLoaded]
		[EditorAction("TogglePlay", false, new string[] { "q" })]
		[KeybindHint(null, Priority = 4003)]
		public void TogglePlay()
		{
			if (!IsPlaying)
			{
				Play();
			}
			else
			{
				Pause();
			}
		}
	
		[EditorAction("PlayReturn", false, new string[] { "<space>" })]
		[SubAction("Pause", false, new string[] { "q" })]
		[RequireGameplayLoaded]
		[KeybindHint("Pause", Priority = 4003)]
		[SubAction("Return", false, new string[] { "<u-space>" })]
		[KeybindHint(null, Priority = 4002)]
		[KeybindHint("Return", Priority = 4004)]
		public async UniTask StartPlayReturn(EditorAction action)
		{
			SubAction returnSubAction = action.GetSubAction("Return");
			SubAction pause = action.GetSubAction("Pause");
			PlayReturn();
			while (!returnSubAction.WasExecuted)
			{
				if (pause.WasExecuted)
				{
					Services.Gameplay.Audio.SetReturnOnPause(false);
					break;
				}
				await UniTask.NextFrame();
			}
			Pause();
		}
	
		[EditorAction("ScrollBackOneTick", false, new string[] { "j" })]
		[KeybindHint(null, Exclude = true)]
		[SubAction("Stop", false, new string[] { "<u-j>" })]
		public async UniTask ScrollBackOneTick(EditorAction action)
		{
			SubAction stop = action.GetSubAction("Stop");
			RapidAction rapidAction = new RapidAction(rapidStartingCount, rapidDecreaseRate);
			while (!stop.WasExecuted)
			{
				if (rapidAction.ShouldExecute())
				{
					int timing = Services.Gameplay.Audio.ChartTiming;
					int newTiming = Services.Grid.MoveTimingBackward(timing);
					int maxMovement = Settings.TrackScrollMaxMovement.Value;
					Services.Gameplay.Audio.ChartTiming = Mathf.Clamp(newTiming, timing - maxMovement, timing + maxMovement);
				}
				await UniTask.NextFrame();
			}
		}
	
		[KeybindHint(null, Exclude = true)]
		[SubAction("Stop", false, new string[] { "<u-k>" })]
		[EditorAction("ScrollForwardOneTick", false, new string[] { "k" })]
		public async UniTask ScrollForwardOneTick(EditorAction action)
		{
			SubAction stop = action.GetSubAction("Stop");
			RapidAction rapidAction = new RapidAction(rapidStartingCount, rapidDecreaseRate);
			while (!stop.WasExecuted)
			{
				if (rapidAction.ShouldExecute())
				{
					int timing = Services.Gameplay.Audio.ChartTiming;
					int newTiming = Services.Grid.MoveTimingForward(timing);
					int maxMovement = Settings.TrackScrollMaxMovement.Value;
					Services.Gameplay.Audio.ChartTiming = Mathf.Clamp(newTiming, timing - maxMovement, timing + maxMovement);
				}
				await UniTask.NextFrame();
			}
		}
	
		[EditorAction("ScrollBackwardOneBeat", false, new string[] { "h" })]
		[SubAction("Stop", false, new string[] { "<u-h>" })]
		[KeybindHint(null, Exclude = true)]
		public async UniTask ScrollBackwardOneBeat(EditorAction action)
		{
			SubAction stop = action.GetSubAction("Stop");
			RapidAction rapidAction = new RapidAction(rapidStartingCount, rapidDecreaseRate);
			while (!stop.WasExecuted)
			{
				if (rapidAction.ShouldExecute())
				{
					int timing = Services.Gameplay.Audio.ChartTiming;
					int newTiming = Services.Grid.MoveTimingBackwardByBeat(timing);
					Services.Gameplay.Audio.ChartTiming = newTiming;
				}
				await UniTask.NextFrame();
			}
		}
	
		[KeybindHint(null, Exclude = true)]
		[EditorAction("ScrollForwardOneBeat", false, new string[] { "l" })]
		[SubAction("Stop", false, new string[] { "<u-l>" })]
		public async UniTask ScrollForwardOneBeat(EditorAction action)
		{
			SubAction stop = action.GetSubAction("Stop");
			RapidAction rapidAction = new RapidAction(rapidStartingCount, rapidDecreaseRate);
			while (!stop.WasExecuted)
			{
				if (rapidAction.ShouldExecute())
				{
					int timing = Services.Gameplay.Audio.ChartTiming;
					int newTiming = Services.Grid.MoveTimingForwardByBeat(timing);
					Services.Gameplay.Audio.ChartTiming = newTiming;
				}
				await UniTask.NextFrame();
			}
		}
	
		[EditorAction("DecreaseSpeed", false, new string[] { "[" })]
		[KeybindHint(null, Exclude = false, Priority = 4001)]
		public void DecreasePlaybackSpeed()
		{
			State<float> playbackSpeed = gameplayData.PlaybackSpeed;
			playbackSpeed.Value = Mathf.Max(playbackSpeed.Value - 0.25f, 0.1f);
		}
	
		[KeybindHint(null, Exclude = false, Priority = 4000)]
		[EditorAction("IncreaseSpeed", false, new string[] { "]" })]
		public void IncreasePlaybackSpeed()
		{
			State<float> playbackSpeed = gameplayData.PlaybackSpeed;
			if (playbackSpeed.Value < 0.25f)
			{
				playbackSpeed.Value = 0.25f;
			}
			else
			{
				playbackSpeed.Value = Mathf.Min(playbackSpeed.Value + 0.25f, 5f);
			}
		}
	
		private void Awake()
		{
			timingMarker.OnValueChanged += OnTimingMarker;
			waveformDisplay.OnWaveformDrag += OnWaveformDrag;
			waveformDisplay.OnWaveformScroll += OnWaveformScroll;
			pauseButton.onClick.AddListener(Pause);
			playButton.onClick.AddListener(Play);
			playReturnButton.onClick.AddListener(PlayReturn);
			stopButton.onClick.AddListener(Stop);
		}
	
		private void OnDestroy()
		{
			timingMarker.OnValueChanged -= OnTimingMarker;
			waveformDisplay.OnWaveformDrag -= OnWaveformDrag;
			waveformDisplay.OnWaveformScroll -= OnWaveformScroll;
			pauseButton.onClick.RemoveListener(Pause);
			playButton.onClick.RemoveListener(Play);
			playReturnButton.onClick.RemoveListener(PlayReturn);
			stopButton.onClick.RemoveListener(Stop);
		}
	
		private void Update()
		{
			if (Services.Gameplay != null)
			{
				timingMarker.SetTiming(Services.Gameplay.Audio.AudioTiming);
				if (IsPlaying && shouldFocusWaveformView)
				{
					waveformDisplay.FocusOnTiming(Services.Gameplay.Audio.AudioTiming / 1000f);
				}
				if (!IsPlaying)
				{
					Services.Gameplay.Audio.SetResumeAt(Services.Gameplay.Audio.AudioTiming);
				}
			}
		}
	
		private void Pause()
		{
			Services.Gameplay.Audio.Pause();
			timingMarker.SetTiming(Services.Gameplay.Audio.AudioTiming);
			waveformDisplay.FocusOnTiming(Services.Gameplay.Audio.AudioTiming / 1000f);
			pauseHighlight.SetActive(true);
			playHighlight.SetActive(false);
			playReturnHighlight.SetActive(false);
		}
	
		private void Play()
		{
			if (IsPlaying)
			{
				Services.Gameplay.Audio.SetReturnOnPause(false);
			}
			else
			{
				Services.Gameplay.Audio.ResumeImmediately();
			}
			pauseHighlight.SetActive(false);
			playHighlight.SetActive(true);
			playReturnHighlight.SetActive(false);
			shouldFocusWaveformView = true;
			returnTimingMarker.gameObject.SetActive(false);
		}
	
		private void PlayReturn()
		{
			if (IsPlaying)
			{
				Services.Gameplay.Audio.SetReturnOnPause(true, Services.Gameplay.Audio.AudioTiming);
			}
			else
			{
				Services.Gameplay.Audio.ResumeReturnableImmediately();
			}
			pauseHighlight.SetActive(false);
			playHighlight.SetActive(false);
			playReturnHighlight.SetActive(true);
			shouldFocusWaveformView = true;
			returnTimingMarker.gameObject.SetActive(true);
			returnTimingMarker.SetTiming(Services.Gameplay.Audio.AudioTiming);
		}
	
		private void Stop()
		{
			Services.Gameplay.Audio.Stop();
			pauseHighlight.SetActive(true);
			playHighlight.SetActive(false);
			playReturnHighlight.SetActive(false);
			timingMarker.SetTiming(Services.Gameplay.Audio.AudioTiming);
			waveformDisplay.FocusOnTiming(Services.Gameplay.Audio.AudioTiming / 1000f);
		}
	
		private void OnWaveformDrag(float x)
		{
			timingMarker.SetDragPosition(x);
			Services.Gameplay.Audio.AudioTiming = timingMarker.AudioTiming;
			Services.Gameplay.Audio.SetResumeAt(timingMarker.AudioTiming);
			shouldFocusWaveformView = false;
		}
	
		private void OnWaveformScroll()
		{
			shouldFocusWaveformView = false;
		}
	
		private void OnTimingMarker(Marker marker, int timing)
		{
			Services.Gameplay.Audio.AudioTiming = timing;
			Services.Gameplay.Audio.SetResumeAt(timing);
			shouldFocusWaveformView = false;
		}
	}
	
}