using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.ChartFormat;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Storage.Data;
using ArcCreate.Utility.Extension;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Storage
{
	/// <summary>Streams a selected level's chart, audio, background, scenecontrol and skin metadata into IGameplayControl/GameplayData while the Gameplay scene is being entered.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
	public class GameplayLoader
	{
		private readonly IGameplayControl gameplayControl;
	
		private readonly GameplayData gameplayData;
	
		public GameplayLoader(IGameplayControl gameplayControl, GameplayData gameplayData)
		{
			this.gameplayControl = gameplayControl;
			this.gameplayData = gameplayData;
		}
	
		/// <summary>Runs the full load sequence after a 5-frame delay, loading audio and background concurrently and finishing once the gameplay control reports IsLoaded.</summary>
		public async UniTask Load(LevelStorage level, ChartSettings chart)
		{
			await UniTask.DelayFrame(5);
			LoadMetadata(level, chart);
			LoadChart(level, chart);
			LoadScenecontrol(level, chart);
			await UniTask.WhenAll(LoadAudio(level, chart), LoadBackground(level, chart));
			await UniTask.WaitUntil(() => gameplayControl.IsLoaded);
		}
	
		private async UniTask LoadAudio(LevelStorage level, ChartSettings chart)
		{
			Option<string> realPath = level.GetRealPath(chart.AudioPath);
			if (!realPath.HasValue)
			{
				throw new Exception("Audio file does not exist");
			}
			Uri uri = new Uri(realPath.Value);
			await gameplayData.LoadAudioFromHttp(uri, Path.GetExtension(realPath.Value));
		}
	
		/// <summary>Falls back to the default background when the chart has no resolvable background file.</summary>
		private async UniTask LoadBackground(LevelStorage level, ChartSettings chart)
		{
			Option<string> realPath = level.GetRealPath(chart.BackgroundPath);
			if (!realPath.HasValue)
			{
				gameplayData.SetDefaultBackground();
				return;
			}
			Uri uri = new Uri(realPath.Value);
			await gameplayData.LoadBackgroundFromHttp(uri);
		}
	
		private void LoadScenecontrol(LevelStorage level, ChartSettings chart)
		{
			StorageFileAccessWrapper fileAccess = new StorageFileAccessWrapper(level);
			string relativePath = Path.ChangeExtension(chart.ChartPath, ".sc.json");
			Option<string> realPath = level.GetRealPath(relativePath);
			if (realPath.HasValue)
			{
				string json = File.ReadAllText(realPath.Value);
				gameplayControl.Scenecontrol.Import(json, fileAccess);
			}
			gameplayControl.Scenecontrol.WaitForSceneLoad();
		}
	
		private void LoadChart(LevelStorage level, ChartSettings chart)
		{
			StorageFileAccessWrapper fileAccess = new StorageFileAccessWrapper(level);
			ChartReader reader = ChartReaderFactory.GetReader(fileAccess, chart.ChartPath);
			reader.Parse();
			gameplayData.LoadChart(reader, "", fileAccess);
		}
	
		/// <summary>Applies chart skin names, arc/trace/shadow colors, difficulty color and optional video background, extending the chart's arc colors with the skin defaults up to the default count.</summary>
		private void LoadMetadata(LevelStorage level, ChartSettings chart)
		{
			gameplayData.BaseBpm.Value = chart.BaseBpm;
	
			gameplayControl.Skin.AlignmentSkin = chart.Skin?.Side ?? string.Empty;
			gameplayControl.Skin.AccentSkin = chart.Skin?.Accent ?? string.Empty;
			gameplayControl.Skin.NoteSkin = chart.Skin?.Note ?? string.Empty;
			gameplayControl.Skin.ParticleSkin = chart.Skin?.Particle ?? string.Empty;
			gameplayControl.Skin.SingleLineSkin = chart.Skin?.SingleLine ?? string.Empty;
			gameplayControl.Skin.TrackSkin = chart.Skin?.Track ?? string.Empty;
	
			List<string> arcColors = new List<string>();
			List<string> arcLowColors = new List<string>();
			List<Color> arcColorList = new List<Color>();
			List<Color> arcLowColorList = new List<Color>();
	
			List<Color> defaultArcColors = gameplayControl.Skin.DefaultArcColors;
			List<Color> defaultArcLowColors = gameplayControl.Skin.DefaultArcLowColors;
			Color traceColor = gameplayControl.Skin.DefaultTraceColor;
			Color shadowColor = gameplayControl.Skin.DefaultShadowColor;
	
			if (chart.Colors != null)
			{
				arcLowColors = chart.Colors.ArcLow;
				arcColors = chart.Colors.Arc;
				chart.Colors.Trace.ConvertHexToColor(out traceColor);
				chart.Colors.Shadow.ConvertHexToColor(out shadowColor);
			}
	
			int colorCount = Math.Min(arcColors.Count, arcLowColors.Count);
			for (int i = 0; i < colorCount; i++)
			{
				arcColors[i].ConvertHexToColor(out Color arcColor);
				arcLowColors[i].ConvertHexToColor(out Color arcLowColor);
				arcColorList.Add(arcColor);
				arcLowColorList.Add(arcLowColor);
			}
			for (int i = colorCount; i < defaultArcColors.Count; i++)
			{
				arcColorList.Add(defaultArcColors[i]);
				arcLowColorList.Add(defaultArcLowColors[i]);
			}
	
			gameplayControl.Skin.SetTraceColor(traceColor);
			gameplayControl.Skin.SetArcColors(arcColorList, arcLowColorList);
			gameplayControl.Skin.SetShadowColor(shadowColor);
	
			ColorUtility.TryParseHtmlString(chart.DifficultyColor, out Color difficultyColor);
			gameplayData.DifficultyColor.Value = difficultyColor;
	
			Option<string> videoPath = ((chart.VideoPath != null) ? level.GetRealPath(chart.VideoPath) : Option<string>.Some(null));
			string path = ((!string.IsNullOrEmpty(chart.VideoPath) && videoPath.HasValue) ? videoPath.Value.Replace("\\", "/") : null);
			gameplayData.LoadVideoBackground(path, false);
		}
	}
	
}