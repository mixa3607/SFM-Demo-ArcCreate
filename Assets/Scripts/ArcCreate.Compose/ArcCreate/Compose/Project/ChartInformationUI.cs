using System.Collections.Generic;
using ArcCreate.Compose.Components;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Binds the chart information fields (metadata, BPM, preview range and timing offsets) and syncs edits between the UI and the project's chart settings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class ChartInformationUI : ChartMetadataUI
	{
		[SerializeField]
		private TMP_InputField title;
	
		[SerializeField]
		private TMP_InputField composer;
	
		[SerializeField]
		private TMP_InputField illustrator;
	
		[SerializeField]
		private TMP_InputField charter;
	
		[SerializeField]
		private TMP_InputField alias;
	
		[SerializeField]
		private TMP_InputField baseBpm;
	
		[SerializeField]
		private Toggle syncBaseBpm;
	
		[SerializeField]
		private TMP_InputField bpmText;
	
		[SerializeField]
		private TMP_InputField previewStart;
	
		[SerializeField]
		private TMP_InputField previewEnd;
	
		[SerializeField]
		private TMP_InputField chartOffset;
	
		[SerializeField]
		private TMP_InputField timingPointDensityFactor;
	
		[SerializeField]
		private TMP_InputField chartConstant;
	
		[SerializeField]
		private TMP_InputField difficultyName;
	
		[SerializeField]
		private TMP_InputField searchTags;
	
		[SerializeField]
		private ColorInputField difficultyColor;
	
		[SerializeField]
		private List<Button> diffColorPresets;
	
		protected override void ApplyChartSettings(ChartSettings chart)
		{
			title.text = chart.Title ?? "";
			composer.text = chart.Composer ?? "";
			illustrator.text = chart.Illustrator ?? "";
			charter.text = chart.Charter ?? "";
			alias.text = chart.Alias ?? "";
			baseBpm.text = chart.BaseBpm.ToString();
			syncBaseBpm.isOn = chart.SyncBaseBpm;
			chartConstant.text = chart.ChartConstant.ToString();
			difficultyName.text = chart.Difficulty ?? "";
			chartOffset.text = GameplayData.AudioOffset.Value.ToString();
			searchTags.text = chart.SearchTags ?? "";
			chart.DifficultyColor.ConvertHexToColor(out Color color);
			difficultyColor.SetValue(color);
			if (!chart.SyncBaseBpm)
			{
				GameplayData.BaseBpm.Value = chart.BaseBpm;
			}
			else
			{
				TimingEvent timingEvent = Services.Gameplay.Chart.GetTimingGroup(0).Timings[0];
				GameplayData.BaseBpm.Value = timingEvent.Bpm;
				chart.BaseBpm = timingEvent.Bpm;
			}
			bpmText.text = (string.IsNullOrEmpty(chart.BpmText) ? chart.BaseBpm.ToString() : chart.BpmText);
			Target.BpmText = bpmText.text;
			previewStart.text = chart.PreviewStart.ToString();
			previewEnd.text = chart.PreviewEnd.ToString();
			GameplayData.Title.Value = chart.Title ?? "";
			GameplayData.Composer.Value = chart.Composer ?? "";
			GameplayData.Illustrator.Value = chart.Illustrator ?? "";
			GameplayData.Charter.Value = chart.Charter ?? "";
			GameplayData.Alias.Value = chart.Alias ?? "";
			GameplayData.DifficultyName.Value = chart.Difficulty ?? "";
			GameplayData.DifficultyColor.Value = color;
		}
	
		private new void Start()
		{
			base.Start();
			title.onEndEdit.AddListener(OnTitle);
			composer.onEndEdit.AddListener(OnComposer);
			illustrator.onEndEdit.AddListener(OnIllustrator);
			charter.onEndEdit.AddListener(OnCharter);
			alias.onEndEdit.AddListener(OnAlias);
			baseBpm.onEndEdit.AddListener(OnBaseBpm);
			syncBaseBpm.onValueChanged.AddListener(OnSyncBaseBPM);
			chartConstant.onEndEdit.AddListener(OnChartConstant);
			difficultyName.onEndEdit.AddListener(OnDifficultyName);
			difficultyColor.OnValueChange += OnDifficultyColor;
			bpmText.onEndEdit.AddListener(OnBpmText);
			previewStart.onEndEdit.AddListener(OnPreviewRange);
			previewEnd.onEndEdit.AddListener(OnPreviewRange);
			searchTags.onEndEdit.AddListener(OnSearchTags);
			GameplayData.AudioOffset.OnValueChange += OnGameplayAudioOffset;
			chartOffset.onEndEdit.AddListener(OnChartOffset);
			GameplayData.TimingPointDensityFactor.OnValueChange += OnGameplayDensityFactor;
			timingPointDensityFactor.onEndEdit.AddListener(OnDensityFactor);
			GameplayData.OnChartTimingEdit += OnChartTimingEdit;
			GameplayData.BaseBpm.OnValueChange += OnGameplayBaseBpm;
			GameplayData.AudioClip.OnValueChange += OnAudioClip;
			foreach (Button button in diffColorPresets)
			{
				Button preset = button;
				preset.onClick.AddListener(() => OnDiffColorPreset(preset));
			}
		}
	
		private void OnDestroy()
		{
			title.onEndEdit.RemoveListener(OnTitle);
			composer.onEndEdit.RemoveListener(OnComposer);
			illustrator.onEndEdit.RemoveListener(OnIllustrator);
			charter.onEndEdit.RemoveListener(OnCharter);
			alias.onEndEdit.RemoveListener(OnAlias);
			baseBpm.onEndEdit.RemoveListener(OnBaseBpm);
			syncBaseBpm.onValueChanged.RemoveListener(OnSyncBaseBPM);
			chartConstant.onEndEdit.RemoveListener(OnChartConstant);
			difficultyName.onEndEdit.RemoveListener(OnDifficultyName);
			difficultyColor.OnValueChange -= OnDifficultyColor;
			bpmText.onEndEdit.RemoveListener(OnBpmText);
			previewStart.onEndEdit.RemoveListener(OnPreviewRange);
			previewEnd.onEndEdit.RemoveListener(OnPreviewRange);
			searchTags.onEndEdit.RemoveListener(OnSearchTags);
			GameplayData.AudioOffset.OnValueChange -= OnGameplayAudioOffset;
			chartOffset.onEndEdit.RemoveListener(OnChartOffset);
			GameplayData.TimingPointDensityFactor.OnValueChange -= OnGameplayDensityFactor;
			timingPointDensityFactor.onEndEdit.RemoveListener(OnDensityFactor);
			GameplayData.OnChartTimingEdit -= OnChartTimingEdit;
			GameplayData.BaseBpm.OnValueChange -= OnGameplayBaseBpm;
			GameplayData.AudioClip.OnValueChange -= OnAudioClip;
			foreach (Button button in diffColorPresets)
			{
				button.onClick.RemoveAllListeners();
			}
		}
	
		private void OnChartOffset(string value)
		{
			if (Evaluator.TryInt(value, out int offset))
			{
				GameplayData.AudioOffset.Value = offset;
				Values.ProjectModified = true;
			}
		}
	
		private void OnGameplayDensityFactor(float densityFactor)
		{
			timingPointDensityFactor.SetTextWithoutNotify(densityFactor.ToString());
		}
	
		private void OnDensityFactor(string value)
		{
			if (Evaluator.TryFloat(value, out float density) && density > 0f)
			{
				GameplayData.TimingPointDensityFactor.Value = density;
				Values.ProjectModified = true;
			}
			timingPointDensityFactor.SetTextWithoutNotify(GameplayData.TimingPointDensityFactor.Value.ToString());
		}
	
		private void OnTitle(string value)
		{
			Target.Title = value;
			GameplayData.Title.Value = value;
			Values.ProjectModified = true;
		}
	
		private void OnComposer(string value)
		{
			Target.Composer = value;
			GameplayData.Composer.Value = value;
			Values.ProjectModified = true;
			if (!Settings.EnableEasterEggs.Value)
			{
				return;
			}
			if (Target.ChartConstant >= 11.0 && Target.Composer.Contains("xi"))
			{
				EasterEggs.TryTrigger("xixi");
			}
			if (Target.Composer.ToLower() == "bts")
			{
				EasterEggs.TryTrigger("btstan");
			}
			if (Target.Composer.ToLower().Contains("camellia") || Target.Composer.Contains("かめりあ"))
			{
				EasterEggs.TryTrigger("camellia");
			}
		}
	
		private void OnIllustrator(string value)
		{
			Target.Illustrator = value;
			GameplayData.Illustrator.Value = value;
			Values.ProjectModified = true;
		}
	
		private void OnCharter(string value)
		{
			Target.Charter = value;
			GameplayData.Charter.Value = value;
			Values.ProjectModified = true;
		}
	
		private void OnAlias(string value)
		{
			Target.Alias = value;
			GameplayData.Alias.Value = value;
			Values.ProjectModified = true;
		}
	
		private void OnGameplayBaseBpm(float bpm)
		{
			Target.BaseBpm = bpm;
			baseBpm.SetTextWithoutNotify(bpm.ToString());
			Values.ProjectModified = true;
			if (Target.SyncBaseBpm)
			{
				MirrorBaseBpmToTimingList();
			}
		}
	
		private void OnBaseBpm(string value)
		{
			if (Evaluator.TryFloat(value, out float bpm))
			{
				Target.BaseBpm = bpm;
				GameplayData.BaseBpm.Value = bpm;
				Values.ProjectModified = true;
			}
			if (Settings.EnableEasterEggs.Value && Target.BaseBpm >= 300f)
			{
				EasterEggs.TryTrigger("sdvx");
			}
		}
	
		private void OnSyncBaseBPM(bool value)
		{
			Target.SyncBaseBpm = value;
			Values.ProjectModified = true;
			if (value)
			{
				MirrorBaseBpmToTimingList();
			}
		}
	
		private void OnChartConstant(string value)
		{
			if (Evaluator.TryFloat(value, out float chartConstant))
			{
				Target.ChartConstant = Mathf.RoundToInt(chartConstant * 100f) / 100.0;
				Values.ProjectModified = true;
			}
			if (Settings.EnableEasterEggs.Value)
			{
				if (Target.ChartConstant >= 11.0 && Target.Composer.Contains("xi"))
				{
					EasterEggs.TryTrigger("xixi");
				}
				if (Target.ChartConstant >= 13.0)
				{
					EasterEggs.TryTrigger("overshart");
				}
			}
		}
	
		private void OnDifficultyName(string value)
		{
			Target.Difficulty = value;
			GameplayData.DifficultyName.Value = value;
			Values.ProjectModified = true;
		}
	
		private void OnDifficultyColor(Color color)
		{
			Target.DifficultyColor = color.ConvertToHexCode();
			GameplayData.DifficultyColor.Value = color;
			Values.ProjectModified = true;
		}
	
		private void OnDiffColorPreset(Button button)
		{
			int index = 0;
			for (int i = 0; i < diffColorPresets.Count; i++)
			{
				if (diffColorPresets[i] == button)
				{
					index = i;
					break;
				}
			}
			Color color = Services.Project.DefaultDifficultyColors[index];
			Target.DifficultyColor = color.ConvertToHexCode();
			GameplayData.DifficultyColor.Value = color;
			Values.ProjectModified = true;
			difficultyColor.SetValueWithoutNotify(color);
			Values.ProjectModified = true;
		}
	
		private void OnChartTimingEdit()
		{
			if (Target.SyncBaseBpm)
			{
				TimingEvent timingEvent = Services.Gameplay.Chart.GetTimingGroup(0).Timings[0];
				GameplayData.BaseBpm.Value = timingEvent.Bpm;
				Values.ProjectModified = true;
			}
		}
	
		private void MirrorBaseBpmToTimingList()
		{
			float bpm = Target.BaseBpm;
			TimingEvent timingEvent = Services.Gameplay.Chart.GetTimingGroup(0).Timings[0];
			float oldBpm = timingEvent.Bpm;
			timingEvent.Bpm = bpm;
			GameplayData.OnChartTimingEdit -= OnChartTimingEdit;
			if (oldBpm != bpm)
			{
				Services.Gameplay.Chart.UpdateEvents(new List<TimingEvent> { timingEvent });
			}
			GameplayData.OnChartTimingEdit += OnChartTimingEdit;
		}
	
		private void OnBpmText(string bpmTextValue)
		{
			Target.BpmText = bpmTextValue;
			Values.ProjectModified = true;
		}
	
		/// <summary>Clamps the parsed preview boundaries to the audio clip length while preserving a minimum 5-second preview window.</summary>
		private void OnPreviewRange(string editedText)
		{
			if (Evaluator.TryInt(previewStart.text, out int start) && Evaluator.TryInt(previewEnd.text, out int end))
			{
				int max = Mathf.RoundToInt(GameplayData.AudioClip.Value.length * 1000f);
				start = Mathf.Clamp(start, 0, max);
				end = Mathf.Clamp(end, 0, max);
				Target.PreviewStart = Mathf.Min(start, end);
				Target.PreviewEnd = Mathf.Max(start, end);
				Target.PreviewEnd = Mathf.Clamp(Target.PreviewEnd, Mathf.Min(Target.PreviewStart + 5000, max), max);
				Target.PreviewStart = Mathf.Clamp(Target.PreviewStart, 0, Mathf.Max(Target.PreviewEnd - 5000, 0));
				Values.ProjectModified = true;
			}
			previewStart.text = Target.PreviewStart.ToString();
			previewEnd.text = Target.PreviewEnd.ToString();
		}
	
		private void OnSearchTags(string tags)
		{
			Target.SearchTags = tags;
			Values.ProjectModified = true;
		}
	
		private void OnAudioClip(AudioClip clip)
		{
			int max = Mathf.RoundToInt(clip.length * 1000f);
			if (Target != null)
			{
				Target.PreviewEnd = Mathf.Clamp(Target.PreviewEnd, Mathf.Min(Target.PreviewStart + 5000, max), max);
				Target.PreviewStart = Mathf.Clamp(Target.PreviewStart, 0, Mathf.Max(Target.PreviewEnd - 5000, 0));
				previewStart.text = Target.PreviewStart.ToString();
				previewEnd.text = Target.PreviewEnd.ToString();
			}
		}
	
		private void OnGameplayAudioOffset(int offsetMs)
		{
			chartOffset.SetTextWithoutNotify(offsetMs.ToString());
		}
	}
	
}