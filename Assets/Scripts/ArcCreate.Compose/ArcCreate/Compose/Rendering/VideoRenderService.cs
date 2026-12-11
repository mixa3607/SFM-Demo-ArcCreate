using System;
using System.IO;
using System.Threading;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Timeline;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.SceneTransition;
using ArcCreate.Utility;
using ArcCreate.Utility.Parser;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Rendering
{
	/// <summary>Render-tab controller that binds the export settings UI to RenderSetting and drives AudioRenderer/FrameRenderer to produce a video file.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 1)]
	[EditorScope("Render")]
	public class VideoRenderService : MonoBehaviour
	{
		public const string TimeSpanFormatString = "hh\\:mm\\:ss";
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private FileSelectField ffmpegPathField;
	
		[SerializeField]
		private TMP_InputField fromTimingField;
	
		[SerializeField]
		private TMP_InputField toTimingField;
	
		[SerializeField]
		private CrfField crfField;
	
		[SerializeField]
		private TMP_InputField fpsField;
	
		[SerializeField]
		private TMP_InputField widthField;
	
		[SerializeField]
		private TMP_InputField heightField;
	
		[SerializeField]
		private TMP_InputField musicVolumeField;
	
		[SerializeField]
		private TMP_InputField effectVolumeField;
	
		[SerializeField]
		private Toggle showShutterToggle;
	
		[SerializeField]
		private Button startButton;
	
		[SerializeField]
		private MarkerRange renderRangeMarker;
	
		[SerializeField]
		private GameplayViewport gameplayViewport;
	
		[SerializeField]
		private StringSO retryCount;
	
		[SerializeField]
		private StringSO playCount;
	
		[SerializeField]
		private OptionsPanel presetPanel;
	
		[SerializeField]
		private Button resetSelectedPreset;
	
		[Header("Render in progress")]
		[SerializeField]
		private GameObject renderInProgressIndicator;
	
		[SerializeField]
		private RawImage renderPreview;
	
		[SerializeField]
		private TMP_Text renderStatusText;
	
		[SerializeField]
		private Button cancelButton;
	
		private CancellationTokenSource cts = new CancellationTokenSource();
	
		/// <summary>Render range start in milliseconds, kept in sync with the timing fields and marker range.</summary>
		private int from;
	
		/// <summary>Render range end in milliseconds, clamped to the loaded audio clip's length.</summary>
		private int to;
	
		[KeybindHint(null, Priority = 999998)]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[EditorAction("Start", false, new string[] { })]
		public async UniTask StartRender(EditorAction editorAction)
		{
			try
			{
				Services.Gameplay.Audio.Pause();
				SubAction cancel = editorAction.GetSubAction("Cancel");
				TransitionSequence transitionSequence = new TransitionSequence()
					.OnShow()
					.AddTransition(new TriangleTileTransition())
					.AddTransition(new DecorationTransition())
					.AddTransition(new InfoTransition())
					.OnHide()
					.AddTransition(new InfoTransition())
					.AddTransitionReversed(new PlayRetryCountTransition())
					.AddTransition(new PlayRetryCountTransition(), 1200)
					.AddTransition(new TriangleTileTransition(), 1200)
					.AddTransition(new DecorationTransition(), 1200)
					.SetWaitDuration(2000);
	
				string[] extensions = new string[1] { "mp4" };
				string initialPath = Path.GetDirectoryName(Services.Project.CurrentProject.Path);
				string outputPath = null;
				bool cancelled = false;
				if (!Settings.UseNativeFileBrowser.Value)
				{
					FileBrowser.SetFilters(showAllFilesFilter: false, new FileBrowser.Filter("Video", extensions));
					FileBrowser.ShowSaveDialog(
						paths =>
						{
							if (paths.Length >= 1)
							{
								outputPath = paths[0];
							}
						},
						() => cancelled = true,
						FileBrowser.PickMode.Files,
						allowMultiSelection: false,
						initialPath,
						"render",
						"Render output",
						"Save");
				}
				else
				{
					outputPath = Shell.SaveFileDialog("Video", extensions, "Render output", initialPath, "render");
				}
	
				while (outputPath == null && !cancelled)
				{
					await UniTask.NextFrame();
				}
	
				if (cancelled || string.IsNullOrEmpty(outputPath))
				{
					return;
				}
	
				AudioRenderer audioRenderer = new AudioRenderer(
					from,
					to,
					gameplayData.AudioOffset.Value,
					gameplayData.AudioClip.Value,
					Services.Gameplay.Audio.TapHitsoundClip,
					Services.Gameplay.Audio.ArcHitsoundClip,
					TransitionScene.ExternalRenderStartAudio.Value,
					TransitionScene.ExternalGameplayLoadCompleteAudio.Value,
					Services.Gameplay.Audio.SfxAudioClips,
					showShutterToggle.isOn,
					RenderSetting.Current,
					transitionSequence);
				audioRenderer.CreateAudio();
				playCount.Value = "AUTOPLAY";
				retryCount.Value = string.Empty;
				cts.Dispose();
				cts = new CancellationTokenSource();
				renderInProgressIndicator.SetActive(value: true);
				renderPreview.gameObject.SetActive(value: true);
				UniTask.WaitUntil(() => cancel.WasExecuted, PlayerLoopTiming.Update, cts.Token)
					.ContinueWith(cts.Cancel)
					.Forget();
	
				using (FrameRenderer renderer = new FrameRenderer(
					outputPath,
					Services.Gameplay.Camera.RenderingCameras,
					RenderSetting.Current,
					from,
					to,
					audioRenderer,
					showShutterToggle.isOn,
					gameplayViewport,
					transitionSequence))
				{
					renderPreview.texture = renderer.Texture2D;
					await renderer.RenderVideo(cts.Token, (elapsed, remaining) =>
					{
						renderStatusText.text = I18n.S(
							"Compose.UI.Export.Render.Status",
							new object[2]
							{
								elapsed.ToString(TimeSpanFormatString),
								remaining.ToString(TimeSpanFormatString)
							});
					});
				}
	
				if (cts.IsCancellationRequested)
				{
					Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Export.Render.Cancelled"));
				}
				else
				{
					Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.Export.Render.Complete"));
				}
	
				renderInProgressIndicator.SetActive(value: false);
				renderPreview.gameObject.SetActive(value: false);
			}
			catch (Exception e)
			{
				Debug.LogError(e);
			}
		}
	
		private void Awake()
		{
			Time.timeScale = 1f;
			ffmpegPathField.OnValueChanged += OnFFmpegPath;
			fromTimingField.onEndEdit.AddListener(OnTimingFields);
			toTimingField.onEndEdit.AddListener(OnTimingFields);
			renderRangeMarker.OnEndEdit += OnMarker;
			crfField.OnValueChanged.AddListener(OnQualityField);
			fpsField.onEndEdit.AddListener(OnFpsField);
			widthField.onEndEdit.AddListener(OnWidthField);
			heightField.onEndEdit.AddListener(OnHeightField);
			musicVolumeField.onEndEdit.AddListener(OnMusicVolumeField);
			effectVolumeField.onEndEdit.AddListener(OnEffectVolumeField);
			startButton.onClick.AddListener(OnStartRenderButton);
			gameplayData.AudioClip.OnValueChange += OnClipChange;
			cancelButton.onClick.AddListener(OnCancelRenderButton);
			RenderSetting.LoadSettings();
			ffmpegPathField.SetPathWithoutNotify(Settings.FFmpegPath.Value);
			fromTimingField.SetTextWithoutNotify("0");
			toTimingField.SetTextWithoutNotify("0");
			renderRangeMarker.SetTiming(0, 0);
			UpdateRenderSettingFields();
			if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
			{
				ffmpegPathField.AcceptedExtensions = new string[1] { "exe" };
			}
			else
			{
				ffmpegPathField.AcceptedExtensions = new string[0];
			}
			presetPanel.OnSelect += OnPresetSelect;
			resetSelectedPreset.onClick.AddListener(ResetSelectedPanel);
		}
	
		private void Start()
		{
			presetPanel.SetValueWithoutNotify(RenderSetting.SelectedSetting);
		}
	
		private void OnDestroy()
		{
			string value = JsonConvert.SerializeObject(RenderSetting.DefaultSettings);
			PlayerPrefs.SetString("Compose.RenderSettings.DefaultSettings", value);
			PlayerPrefs.SetString("Compose.RenderSettings.LastUsedSetting", RenderSetting.SelectedSetting);
			RenderSetting.SaveSettings();
			ffmpegPathField.OnValueChanged += OnFFmpegPath;
			fromTimingField.onEndEdit.RemoveListener(OnTimingFields);
			toTimingField.onEndEdit.RemoveListener(OnTimingFields);
			renderRangeMarker.OnEndEdit -= OnMarker;
			crfField.OnValueChanged.RemoveListener(OnQualityField);
			fpsField.onEndEdit.RemoveListener(OnFpsField);
			widthField.onEndEdit.RemoveListener(OnWidthField);
			heightField.onEndEdit.RemoveListener(OnHeightField);
			musicVolumeField.onEndEdit.RemoveListener(OnMusicVolumeField);
			effectVolumeField.onEndEdit.RemoveListener(OnEffectVolumeField);
			startButton.onClick.RemoveListener(OnStartRenderButton);
			gameplayData.AudioClip.OnValueChange -= OnClipChange;
			cancelButton.onClick.AddListener(OnCancelRenderButton);
			presetPanel.OnSelect -= OnPresetSelect;
			resetSelectedPreset.onClick.RemoveListener(ResetSelectedPanel);
			cts.Dispose();
		}
	
		private void ResetSelectedPanel()
		{
			if (RenderSetting.DefaultSettings.ContainsKey(RenderSetting.SelectedSetting))
			{
				RenderSetting.ResetSelectedSetting();
			}
			UpdateRenderSettingFields();
		}
	
		private void OnPresetSelect(string option)
		{
			RenderSetting.SetSelectedSetting(option);
			UpdateRenderSettingFields();
		}
	
		private void OnEnable()
		{
			renderRangeMarker.gameObject.SetActive(value: true);
		}
	
		private void OnDisable()
		{
			renderRangeMarker.gameObject.SetActive(value: false);
		}
	
		private void OnFFmpegPath(FilePath path)
		{
			string ffmpegPath = path?.FullPath;
			if (ffmpegPath == null)
			{
				ffmpegPath = "ffmpeg";
			}
			Settings.FFmpegPath.Value = ffmpegPath;
		}
	
		private void OnTimingFields(string inputText)
		{
			if (Evaluator.TryInt(fromTimingField.text, out var value))
			{
				if (Evaluator.TryInt(toTimingField.text, out var toMs))
				{
					from = Mathf.Min(value, toMs);
					to = Mathf.Max(value, toMs);
					AudioClip clip = gameplayData.AudioClip.Value;
					float clipLengthSeconds = ((clip != null) ? clip.length : 0f);
					to = Mathf.Min(to, Mathf.RoundToInt(clipLengthSeconds * 1000f));
				}
			}
			renderRangeMarker.SetTiming(from, to);
			fromTimingField.text = from.ToString();
			toTimingField.text = to.ToString();
			showShutterToggle.isOn = from <= 0;
		}
	
		private void OnMarker(int from, int to)
		{
			this.from = from;
			this.to = to;
			fromTimingField.text = from.ToString();
			toTimingField.text = to.ToString();
			showShutterToggle.isOn = from <= 0;
		}
	
		private void OnQualityField(int crf)
		{
			RenderSetting.Current.Crf = crf;
		}
	
		private void OnFpsField(string inputText)
		{
			if (Evaluator.TryFloat(inputText, out var value))
			{
				RenderSetting.Current.Fps = Mathf.Abs(value);
			}
			fpsField.text = RenderSetting.Current.Fps.ToString();
		}
	
		private void OnWidthField(string inputText)
		{
			if (Evaluator.TryInt(inputText, out var value))
			{
				RenderSetting.Current.Width = Mathf.Abs(value);
			}
			widthField.text = RenderSetting.Current.Width.ToString();
		}
	
		private void OnHeightField(string inputText)
		{
			if (Evaluator.TryInt(inputText, out var value))
			{
				RenderSetting.Current.Height = Mathf.Abs(value);
			}
			heightField.text = RenderSetting.Current.Height.ToString();
		}
	
		private void OnMusicVolumeField(string inputText)
		{
			if (Evaluator.TryFloat(inputText, out var value))
			{
				RenderSetting.Current.MusicVolume = Mathf.Clamp01(value);
			}
			musicVolumeField.text = RenderSetting.Current.MusicVolume.ToString();
		}
	
		private void OnEffectVolumeField(string inputText)
		{
			if (Evaluator.TryFloat(inputText, out var value))
			{
				RenderSetting.Current.EffectVolume = Mathf.Clamp01(value);
			}
			effectVolumeField.text = RenderSetting.Current.EffectVolume.ToString();
		}
	
		private void OnStartRenderButton()
		{
			Services.Navigation.StartAction("Render.Start");
		}
	
		private void OnCancelRenderButton()
		{
			cts.Cancel();
		}
	
		/// <summary>Resets the render range to the whole clip, starting 2000 ms before the first visible frame.</summary>
		private void OnClipChange(AudioClip clip)
		{
			from = -2000;
			to = ((clip != null) ? Mathf.RoundToInt(clip.length * 1000f) : 0);
			renderRangeMarker.SetTiming(from, to);
			fromTimingField.text = from.ToString();
			toTimingField.text = to.ToString();
		}
	
		private void UpdateRenderSettingFields()
		{
			crfField.SetValueWithoutNotify(RenderSetting.Current.Crf);
			fpsField.SetTextWithoutNotify(RenderSetting.Current.Fps.ToString());
			widthField.SetTextWithoutNotify(RenderSetting.Current.Width.ToString());
			heightField.SetTextWithoutNotify(RenderSetting.Current.Height.ToString());
			musicVolumeField.SetTextWithoutNotify(RenderSetting.Current.MusicVolume.ToString());
			effectVolumeField.SetTextWithoutNotify(RenderSetting.Current.EffectVolume.ToString());
		}
	}
	
}