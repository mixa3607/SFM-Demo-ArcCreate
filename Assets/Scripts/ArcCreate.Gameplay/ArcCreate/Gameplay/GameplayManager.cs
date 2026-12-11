using System;
using System.IO;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Audio;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.GameplayCamera;
using ArcCreate.Gameplay.Scenecontrol;
using ArcCreate.Gameplay.Skin;
using ArcCreate.SceneTransition;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Gameplay
{
	/// <summary>Scene representative that exposes the serialized chart/skin/audio/camera/scenecontrol services via IGameplayControl and drives the gameplay frame loop once every service is loaded.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class GameplayManager : SceneRepresentative, IGameplayControl
	{
		[SerializeField]
		private ChartService chartService;
	
		[SerializeField]
		private SkinService skinService;
	
		[SerializeField]
		private AudioService audioService;
	
		[SerializeField]
		private CameraService cameraService;
	
		[SerializeField]
		private ScenecontrolService scenecontrolService;
	
		/// <summary>Audio clip substituted into GameplayData when loading the bundled test chart.</summary>
		[SerializeField]
		private AudioClip testAudio;
	
		[SerializeField]
		private GameplayData gameplayData;
	
		/// <summary>Background rendering camera; its viewport rect and enabled state are toggled together with the overlay camera.</summary>
		[SerializeField]
		private Camera backgroundCamera;
	
		/// <summary>Foreground overlay camera; its viewport rect and enabled state mirror the background camera.</summary>
		[SerializeField]
		private Camera overlayCamera;
	
		/// <summary>Filename in StreamingAssets of the fallback chart loaded when the gameplay scene boots without a preceding scene.</summary>
		[SerializeField]
		private string testPlayChartFileName = "test_chart.aff";
	
		public IChartControl Chart => chartService;
	
		public ISkinControl Skin => skinService;
	
		public IAudioControl Audio => audioService;
	
		public ICameraControl Camera => cameraService;
	
		public IScenecontrolControl Scenecontrol => scenecontrolService;
	
		public bool IsLoaded
		{
			get
			{
				if (Services.Chart.IsLoaded && Services.Scenecontrol.IsLoaded && Services.Render.IsLoaded)
				{
					return Services.Hitsound.IsLoaded;
				}
				return false;
			}
		}
	
		public bool EnablePauseMenu
		{
			get
			{
				return Values.EnablePauseMenu;
			}
			set
			{
				Values.EnablePauseMenu = value;
			}
		}
	
		public bool ShouldNotifyOnAudioEnd
		{
			get
			{
				return Values.ShouldNotifyOnAudioEnd;
			}
			set
			{
				Values.ShouldNotifyOnAudioEnd = value;
			}
		}
	
		/// <summary>Applies the same viewport rect to both gameplay cameras and records the resulting pixel size in Values.ScreenSize.</summary>
		public void SetCameraViewportRect(Rect rect)
		{
			if (backgroundCamera != null)
			{
				backgroundCamera.rect = rect;
				Values.ScreenSize = new Vector2(backgroundCamera.pixelWidth, backgroundCamera.pixelHeight);
			}
			if (overlayCamera != null)
			{
				overlayCamera.rect = rect;
			}
		}
	
		public void SetCameraEnabled(bool enable)
		{
			if (backgroundCamera != null)
			{
				backgroundCamera.enabled = enable;
			}
			if (overlayCamera != null)
			{
				overlayCamera.enabled = enable;
			}
		}
	
		public void SetEnableArcDebug(bool enable)
		{
			Services.Judgement.SetDebugDisplayMode(enable);
		}
	
		/// <summary>Direct-boot path that imports the bundled test chart (streaming download on Android), forces keyboard input mode, and waits for the scene to load.</summary>
		public override void OnNoBootScene()
		{
			string path = Path.Combine(Application.streamingAssetsPath, testPlayChartFileName);
			if (Application.platform == RuntimePlatform.Android)
			{
				ImportTestChartAndroid(path).Forget();
			}
			else
			{
				ImportTestChart(path);
			}
			Settings.InputMode.Value = 4;
			Services.Scenecontrol.WaitForSceneLoad();
		}
	
		protected override void OnSceneLoad()
		{
			if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer)
			{
				Settings.InputMode.Value = 2;
			}
			Time.timeScale = 1f;
			Services.Judgement.SetDebugDisplayMode(Settings.ShowGameplayDebug.Value);
			Values.RetryCount = 0;
		}
	
		/// <summary>Downloads the test chart from StreamingAssets via UnityWebRequest since Android cannot read streaming assets directly.</summary>
		private UniTask ImportTestChartAndroid(string path)
		{
			UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
			UnityWebRequest www = UnityWebRequest.Get(path);
			UnityWebRequestAsyncOperation operation = www.SendWebRequest();
			UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = operation.GetAwaiter();
			if (awaiter.IsCompleted)
			{
				awaiter.GetResult();
				FinishImportTestChartAndroid(www, completionSource);
			}
			else
			{
				awaiter.UnsafeOnCompleted(() =>
				{
					awaiter.GetResult();
					FinishImportTestChartAndroid(www, completionSource);
				});
			}
			return completionSource.Task;
		}
	
		private void FinishImportTestChartAndroid(UnityWebRequest www, UniTaskCompletionSource completionSource)
		{
			try
			{
				if (!string.IsNullOrWhiteSpace(www.error))
				{
					completionSource.TrySetException(new Exception("Cannot load test chart file"));
					return;
				}
				byte[] data = www.downloadHandler.data;
				string tempPath = Path.Combine(Application.temporaryCachePath, "test_arc.aff");
				using (FileStream fileStream = new FileStream(tempPath, FileMode.OpenOrCreate, FileAccess.Write))
				{
					fileStream.Write(data, 0, data.Length);
				}
				ImportTestChart(tempPath);
				File.Delete(tempPath);
				completionSource.TrySetResult();
			}
			catch (Exception ex)
			{
				completionSource.TrySetException(ex);
			}
		}
	
		private void ImportTestChart(string path)
		{
			PhysicalFileAccess fileAccess = new PhysicalFileAccess();
			ChartReader reader = ChartReaderFactory.GetReader(fileAccess, path);
			reader.Parse();
			gameplayData.AudioClip.Value = testAudio;
			chartService.LoadChart(reader);
			audioService.PlayWithDelay(0, 2000);
		}
	
		/// <summary>Master gameplay frame loop that advances audio time and dispatches per-frame updates to every service, gated on all services reporting loaded.</summary>
		private void Update()
		{
			if (Services.Chart.IsLoaded && Services.Scenecontrol.IsLoaded && Services.Render.IsLoaded && Services.Hitsound.IsLoaded)
			{
				Services.Audio.UpdateTime();
				Services.Particle.UpdateParticles();
				Services.InputFeedback.UpdateInputFeedback();
				int chartTiming = Services.Audio.ChartTiming;
				Services.Chart.UpdateChartJudgement(chartTiming);
				Services.Judgement.ProcessInput(chartTiming);
				Services.Score.UpdateScore(chartTiming);
				Services.Scenecontrol.UpdateScenecontrol(chartTiming);
				Services.Camera.UpdateCamera(chartTiming);
				Services.Chart.UpdateChartRender(chartTiming);
				Services.Score.UpdateDisplay();
				Services.Hitsound.UpdateHitsoundHistory(chartTiming);
				Services.Render.UpdateRenderers();
				gameplayData.NotifyUpdate(chartTiming);
			}
		}
	}
	
}