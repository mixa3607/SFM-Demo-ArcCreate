using System;
using ArcCreate.Compose.Components;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Compose.Project
{
	/// <summary>Chart metadata panel that binds the audio, jacket, background, and video file fields to ChartSettings and pushes the selected assets into the gameplay loaders.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class ChartFilesUI : ChartMetadataUI
	{
		[SerializeField]
		private FileSelectField audioFile;
	
		[SerializeField]
		private ImageFileSelectField jacket;
	
		[SerializeField]
		private ImageFileSelectField background;
	
		[SerializeField]
		private FileSelectField video;
	
		/// <summary>Loads the given chart's file paths into the fields without firing change events, then reloads audio, jacket, background, and video in the gameplay layer.</summary>
		protected override void ApplyChartSettings(ChartSettings chart)
		{
			audioFile.SetPathWithoutNotify(chart.AudioPath);
			jacket.SetPathWithoutNotify(chart.JacketPath);
			background.SetPathWithoutNotify(chart.BackgroundPath);
			video.SetPathWithoutNotify(chart.VideoPath);
	
			GameplayData.LoadAudio(audioFile.CurrentPath?.FullPath);
			GameplayData.LoadJacket(jacket.CurrentPath?.FullPath);
			GameplayData.LoadBackground(background.CurrentPath?.FullPath);
	
			if (video.CurrentPath == null)
			{
				GameplayData.LoadVideoBackground(null, isUri: false);
				return;
			}
	
			GameplayData.LoadVideoBackground(video.CurrentPath.FullPath.Replace("\\", "/"), isUri: false);
		}
	
		/// <summary>Invokes the base metadata initialization and subscribes each file field's change callback.</summary>
		private new void Start()
		{
			base.Start();
	
			audioFile.OnValueChanged += OnAudioFile;
			jacket.OnValueChanged += OnJacket;
			background.OnValueChanged += OnBackground;
			video.OnValueChanged += OnVideo;
		}
	
		private void OnDestroy()
		{
			audioFile.OnValueChanged -= OnAudioFile;
			jacket.OnValueChanged -= OnJacket;
			background.OnValueChanged -= OnBackground;
			video.OnValueChanged -= OnVideo;
		}
	
		private void OnAudioFile(FilePath path)
		{
			ChartSettings chart = Target;
			if (path != null)
			{
				chart.AudioPath = path.ShortenedPath;
				GameplayData.LoadAudio(path.FullPath);
				Values.ProjectModified = true;
			}
			else
			{
				audioFile.SetPathWithoutNotify(chart.AudioPath);
			}
		}
	
		/// <summary>Commits the jacket path to the chart, or restores the default jacket when the selection is cleared.</summary>
		private void OnJacket(FilePath path)
		{
			ChartSettings chart = Target;
			if (path != null)
			{
				chart.JacketPath = path.ShortenedPath;
				GameplayData.LoadJacket(path.FullPath);
				Values.ProjectModified = true;
			}
			else
			{
				chart.JacketPath = null;
				GameplayData.SetDefaultJacket();
			}
		}
	
		private void OnBackground(FilePath path)
		{
			ChartSettings chart = Target;
			if (path != null)
			{
				chart.BackgroundPath = path.ShortenedPath;
				GameplayData.LoadBackground(path.FullPath);
				Values.ProjectModified = true;
			}
			else
			{
				chart.BackgroundPath = null;
				GameplayData.SetDefaultBackground();
			}
		}
	
		/// <summary>Commits the video background path (normalized to forward slashes), or unloads the video background when cleared.</summary>
		private void OnVideo(FilePath path)
		{
			ChartSettings chart = Target;
			if (path != null)
			{
				chart.VideoPath = path.ShortenedPath;
				GameplayData.LoadVideoBackground(path.FullPath.Replace("\\", "/"), isUri: false);
				Values.ProjectModified = true;
			}
			else
			{
				chart.VideoPath = null;
				GameplayData.LoadVideoBackground(null, isUri: false);
			}
		}
	}
	
}