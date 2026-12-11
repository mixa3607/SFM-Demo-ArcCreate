using System;
using System.IO;
using System.Text;
using ArcCreate.ChartFormat;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.Project;
using ArcCreate.Compose.Timeline;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Remote.Common;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Remote
{
	/// <summary>Pushes chart files, timing, and UI toggle state to the connected remote client and serves its file requests.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class RemoteDataSender : MonoBehaviour, IFileProvider
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Toggle showLogToggle;
	
		[SerializeField]
		private Toggle showDebugToggle;
	
		[SerializeField]
		private CanvasGroup canvasGroup;
	
		[SerializeField]
		private Marker remoteCurrentTiming;
	
		[Header("Sync Buttons")]
		[SerializeField]
		private Button syncAllButton;
	
		[SerializeField]
		private Button syncChartButton;
	
		[SerializeField]
		private Button syncAudioButton;
	
		[SerializeField]
		private Button syncJacketButton;
	
		[SerializeField]
		private Button syncBackgroundButton;
	
		[SerializeField]
		private Button syncMetadata;
	
		[Header("Window")]
		[SerializeField]
		private Window remoteWindow;
	
		[SerializeField]
		private Button playButton;
	
		[SerializeField]
		private Button pauseButton;
	
		[SerializeField]
		private Button windowSyncChartButton;
	
		[SerializeField]
		private Button windowSendTimingToCurrentButton;
	
		private MessageChannel channel;
	
		/// <summary>Resolves a remote file key to a stream, generating remote.sc.json and remote.aff files on demand for scenecontrol and chart requests.</summary>
		public Stream RespondToFileRequest(string path, out string extension)
		{
			ProjectSettings currentProject = Services.Project.CurrentProject;
			string directoryName = Path.GetDirectoryName(currentProject.Path);
			string filePath;
			if (path.StartsWith("scenecontrol/"))
			{
				filePath = Path.Combine(Values.ScenecontrolFolder, path.Substring("scenecontrol/".Length));
			}
			else if (path.StartsWith("sfx/"))
			{
				string chartDirectory = Path.GetDirectoryName(Services.Project.CurrentChart.ChartPath);
				filePath = Path.Combine(chartDirectory, path.Substring("sfx/".Length));
			}
			else
			{
				switch (path)
				{
				case "scjson":
				{
					string scenecontrolJson = Services.Gameplay.Scenecontrol.Export();
					File.WriteAllText(Path.Combine(directoryName, "remote.sc.json"), scenecontrolJson ?? "[]");
					filePath = "remote.sc.json";
					break;
				}
				case "chart":
				{
					PhysicalFileAccess fileAccess = new PhysicalFileAccess();
					ChartSerializer chartSerializer = new ChartSerializer(fileAccess, directoryName);
					int audioOffset = gameplayData.AudioOffset.Value;
					float density = gameplayData.TimingPointDensityFactor.Value;
					RawEventsBuilder rawEventsBuilder = new RawEventsBuilder();
					chartSerializer.WriteSingleFile("remote.aff", audioOffset, density, rawEventsBuilder.GetEvents(null));
					filePath = "remote.aff";
					break;
				}
				case "video":
				{
					string videoPath = Services.Project.CurrentChart.VideoPath;
					extension = Path.GetExtension(videoPath);
					return File.OpenRead(videoPath);
				}
				case "audio":
					filePath = Services.Project.CurrentChart.AudioPath;
					break;
				case "jacket":
					filePath = Services.Project.CurrentChart.JacketPath;
					break;
				case "background":
					filePath = Services.Project.CurrentChart.BackgroundPath;
					break;
				case "metadata":
					filePath = currentProject.Path;
					break;
				default:
					throw new FileNotFoundException(path);
				}
			}
			extension = Path.GetExtension(filePath);
			return File.OpenRead(Path.Combine(directoryName, filePath));
		}
	
		public void SetTarget(MessageChannel channel)
		{
			this.channel = channel;
			canvasGroup.interactable = true;
			StartListeningForEvents();
			SendAll();
			remoteCurrentTiming.gameObject.SetActive(value: true);
			remoteWindow.gameObject.SetActive(value: true);
			remoteWindow.IsVisible = true;
		}
	
		public void RemoveTarget()
		{
			channel = null;
			StopListeningForEvents();
			canvasGroup.interactable = false;
			remoteCurrentTiming.gameObject.SetActive(value: false);
			remoteWindow.gameObject.SetActive(value: false);
		}
	
		private void StartListeningForEvents()
		{
			remoteCurrentTiming.OnEndEdit += SendTiming;
			showLogToggle.onValueChanged.AddListener(SendShowLog);
			showDebugToggle.onValueChanged.AddListener(SendShowDebug);
			syncAllButton.onClick.AddListener(SendAll);
			syncChartButton.onClick.AddListener(SendChart);
			syncAudioButton.onClick.AddListener(SendAudio);
			syncJacketButton.onClick.AddListener(SendJacket);
			syncBackgroundButton.onClick.AddListener(SendBackgrond);
			syncMetadata.onClick.AddListener(SendMetadata);
			playButton.onClick.AddListener(SendPlay);
			pauseButton.onClick.AddListener(SendPause);
			windowSyncChartButton.onClick.AddListener(SendChart);
			windowSendTimingToCurrentButton.onClick.AddListener(SendTimingToCurrent);
		}
	
		private void StopListeningForEvents()
		{
			remoteCurrentTiming.OnEndEdit -= SendTiming;
			showLogToggle.onValueChanged.RemoveListener(SendShowLog);
			showDebugToggle.onValueChanged.RemoveListener(SendShowDebug);
			syncAllButton.onClick.RemoveListener(SendAll);
			syncChartButton.onClick.RemoveListener(SendChart);
			syncAudioButton.onClick.RemoveListener(SendAudio);
			syncJacketButton.onClick.RemoveListener(SendJacket);
			syncBackgroundButton.onClick.RemoveListener(SendBackgrond);
			syncMetadata.onClick.RemoveListener(SendMetadata);
			playButton.onClick.RemoveListener(SendPlay);
			pauseButton.onClick.RemoveListener(SendPause);
			windowSyncChartButton.onClick.RemoveListener(SendChart);
			windowSendTimingToCurrentButton.onClick.RemoveListener(SendTimingToCurrent);
		}
	
		private void OnDestroy()
		{
			StopListeningForEvents();
		}
	
		private void SendTiming(Marker marker, int timing)
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.CurrentTiming, BitConverter.GetBytes(timing));
			}
		}
	
		private void SendPause()
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Pause, null);
			}
		}
	
		private void SendPlay()
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Play, null);
			}
		}
	
		private void SendChart()
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Chart, null);
			}
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Scenecontrol, null);
			}
		}
	
		private void SendAudio()
		{
			string extension = Path.GetExtension(Services.Project.CurrentChart.AudioPath);
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Audio, Encoding.ASCII.GetBytes(extension));
			}
		}
	
		private void SendJacket()
		{
			string jacketPath = Services.Project.CurrentChart.JacketPath;
			string directoryName = Path.GetDirectoryName(Services.Project.CurrentProject.Path);
			bool isMissing;
			if (jacketPath == null)
			{
				isMissing = true;
			}
			else
			{
				isMissing = !File.Exists(Path.Combine(directoryName, jacketPath));
			}
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.JacketArt, BitConverter.GetBytes(isMissing));
			}
		}
	
		private void SendBackgrond()
		{
			string backgroundPath = Services.Project.CurrentChart.BackgroundPath;
			string directoryName = Path.GetDirectoryName(Services.Project.CurrentProject.Path);
			bool isMissing;
			if (backgroundPath == null)
			{
				isMissing = true;
			}
			else
			{
				isMissing = !File.Exists(Path.Combine(directoryName, backgroundPath));
			}
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.Background, BitConverter.GetBytes(isMissing));
			}
		}
	
		private void SendShowLog(bool isEnabled)
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.ShowLog, BitConverter.GetBytes(isEnabled));
			}
		}
	
		private void SendShowDebug(bool isEnabled)
		{
			if (channel != null)
			{
				channel.SendMessage(RemoteControl.ShowDebug, BitConverter.GetBytes(isEnabled));
			}
		}
	
		/// <summary>Sends the comma-separated audio extension, jacket/background missing flags, and chart path via ReloadAllFiles.</summary>
		private void SendAll()
		{
			if (channel == null)
			{
				return;
			}
			string directoryName = Path.GetDirectoryName(Services.Project.CurrentProject.Path);
			string audioExtension = Path.GetExtension(Services.Project.CurrentChart.AudioPath);
			string jacketPath = Services.Project.CurrentChart.JacketPath;
			bool jacketMissing;
			if (jacketPath == null)
			{
				jacketMissing = true;
			}
			else
			{
				jacketMissing = !File.Exists(Path.Combine(directoryName, jacketPath));
			}
			string backgroundPath = Services.Project.CurrentChart.BackgroundPath;
			bool backgroundMissing;
			if (backgroundPath == null)
			{
				backgroundMissing = true;
			}
			else
			{
				backgroundMissing = !File.Exists(Path.Combine(directoryName, backgroundPath));
			}
			string chartPath = Services.Project.CurrentChart.ChartPath;
			string message = string.Format("{0},{1},{2},{3}", audioExtension, jacketMissing, backgroundMissing, chartPath);
			channel.SendMessage(RemoteControl.ReloadAllFiles, Encoding.ASCII.GetBytes(message));
		}
	
		private void SendMetadata()
		{
			string chartPath = Services.Project.CurrentChart.ChartPath;
			channel.SendMessage(RemoteControl.Metadata, Encoding.ASCII.GetBytes(chartPath));
		}
	
		private void SendTimingToCurrent()
		{
			if (channel != null)
			{
				int audioTiming = Services.Gameplay.Audio.AudioTiming;
				channel.SendMessage(RemoteControl.CurrentTiming, BitConverter.GetBytes(audioTiming));
			}
		}
	
		private byte[] FromInt(int value)
		{
			return BitConverter.GetBytes(value);
		}
	
		private byte[] FromBool(bool value)
		{
			return BitConverter.GetBytes(value);
		}
	
		private byte[] FromStringASCII(string text)
		{
			return Encoding.ASCII.GetBytes(text);
		}
	}
	
}