using System;
using System.IO;
using ArcCreate.Gameplay;
using ArcCreate.Utility;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Wires the compose settings UI widgets to the arcade Settings/Values config values and keeps them in sync in both directions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class SettingFields : MonoBehaviour
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[Header("Common")]
		[SerializeField]
		private TMP_InputField playbackSpeedField;
	
		[SerializeField]
		private TMP_InputField densityField;
	
		[SerializeField]
		private TimingGroupField groupField;
	
		[SerializeField]
		private SettingsDropdown inputModeDropdown;
	
		[Header("Gameplay")]
		[SerializeField]
		private TMP_InputField speedField;
	
		[SerializeField]
		private TMP_Dropdown aspectRatioDropdown;
	
		[SerializeField]
		private SettingsDropdown indicatorPositionDropdown;
	
		[SerializeField]
		private SettingsToggle maxIndicatorToggle;
	
		[SerializeField]
		private SettingsToggle colorblindModeToggle;
	
		[SerializeField]
		private SettingsToggle classicArcParticleToggle;
	
		[SerializeField]
		private SettingsDropdown scoreDisplayDropdown;
	
		[Header("Judgement")]
		[SerializeField]
		private SettingsDropdown lateEarlyPositionDropdown;
	
		[SerializeField]
		private SettingsToggle showMsDifferenceToggle;
	
		[SerializeField]
		private SettingsToggle showMaxToggle;
	
		[SerializeField]
		private SettingsToggle showPerfectToggle;
	
		[SerializeField]
		private SettingsToggle showGoodToggle;
	
		[SerializeField]
		private SettingsToggle showMissToggle;
	
		[SerializeField]
		[Header("Audio")]
		private SettingsInputFieldFloat musicAudioField;
	
		[SerializeField]
		private SettingsInputFieldFloat effectAudioField;
	
		[SerializeField]
		private SettingsInputFieldInteger globalOffsetField;
	
		[SerializeField]
		private SettingsToggle syncToDspTime;
	
		[Header("Display")]
		[SerializeField]
		private SettingsInputFieldInteger framerateField;
	
		[SerializeField]
		private SettingsToggle vsyncField;
	
		[SerializeField]
		private SettingsToggle showFramerateToggle;
	
		[Header("Input")]
		[SerializeField]
		private Button reloadHotkeysButton;
	
		[SerializeField]
		private Button openHotkeySettingsButton;
	
		[SerializeField]
		private SettingsToggle showHotkeyHintsToggle;
	
		[SerializeField]
		private SettingsToggle useNativeFileBrowserToggle;
	
		[SerializeField]
		private SettingsToggle allowCreatingNotesBackwardToggle;
	
		[SerializeField]
		private SettingsToggle blockCreatingOverlappedNotesToggle;
	
		[SerializeField]
		private SettingsToggle enableEditingArctapWidthToggle;
	
		[SerializeField]
		private SettingsToggle snapFloorNoteWithGrid;
	
		[SerializeField]
		private SettingsInputFieldFloat scrollVerticalField;
	
		[SerializeField]
		private SettingsInputFieldFloat scrollHorizontalField;
	
		[SerializeField]
		private SettingsInputFieldFloat scrollTimelineField;
	
		[SerializeField]
		private SettingsInputFieldFloat trackThresholdField;
	
		[SerializeField]
		private SettingsInputFieldInteger trackMaxTimingField;
	
		[SerializeField]
		[Header("Saving")]
		private SettingsToggle shouldAutosave;
	
		[SerializeField]
		private SettingsInputFieldInteger autosaveInterval;
	
		[SerializeField]
		private TMP_InputField autosaveIntervalObject;
	
		[SerializeField]
		private SettingsToggle shouldSaveBackup;
	
		[SerializeField]
		private SettingsInputFieldInteger backupCount;
	
		[SerializeField]
		private TMP_InputField backupCountObject;
	
		[Header("Credits")]
		[SerializeField]
		private Button openCreditsButton;
	
		[SerializeField]
		private Dialog creditsDialog;
	
		private void Awake()
		{
			aspectRatioDropdown.onValueChanged.AddListener(OnAspectRatioDropdown);
			reloadHotkeysButton.onClick.AddListener(OnReloadHotkeysButton);
			openHotkeySettingsButton.onClick.AddListener(OnOpenHotkeySettingsButton);
			densityField.onEndEdit.AddListener(OnDensityField);
			openCreditsButton.onClick.AddListener(creditsDialog.Open);
			playbackSpeedField.onEndEdit.AddListener(OnPlaybackSpeedField);
			speedField.onEndEdit.AddListener(OnSpeedField);
			Settings.ViewportAspectRatioSetting.OnValueChanged.AddListener(OnAspectRatioSetting);
			Settings.ShouldAutosave.OnValueChanged.AddListener(OnAutosaveSetting);
			Settings.ShouldBackup.OnValueChanged.AddListener(OnBackupSetting);
			Settings.DropRate.OnValueChanged.AddListener(OnDropRateSetting);
			gameplayData.PlaybackSpeed.OnValueChange += OnPlaybackSpeedGameplayChange;
			Values.BeatlineDensity.OnValueChange += OnDensity;
			aspectRatioDropdown.value = Settings.ViewportAspectRatioSetting.Value;
			autosaveIntervalObject.interactable = Settings.ShouldAutosave.Value;
			backupCountObject.interactable = Settings.ShouldBackup.Value;
			speedField.SetTextWithoutNotify((Settings.DropRate.Value / 30f).ToString("F1"));
			playbackSpeedField.SetTextWithoutNotify(gameplayData.PlaybackSpeed.Value.ToString());
			densityField.SetTextWithoutNotify(Values.BeatlineDensity.Value.ToString());
			musicAudioField.Setup(Settings.MusicAudio, 2);
			effectAudioField.Setup(Settings.EffectAudio, 2);
			globalOffsetField.Setup(Settings.GlobalAudioOffset);
			framerateField.Setup(Settings.Framerate);
			vsyncField.Setup(Settings.VSync);
			showFramerateToggle.Setup(Settings.ShowFPSCounter);
			scrollVerticalField.Setup(Settings.ScrollSensitivityVertical, 2);
			scrollHorizontalField.Setup(Settings.ScrollSensitivityHorizontal, 2);
			scrollTimelineField.Setup(Settings.ScrollSensitivityTimeline, 2);
			trackThresholdField.Setup(Settings.TrackScrollThreshold, 2);
			trackMaxTimingField.Setup(Settings.TrackScrollMaxMovement);
			maxIndicatorToggle.Setup(Settings.EnableMaxIndicator);
			shouldAutosave.Setup(Settings.ShouldAutosave);
			autosaveInterval.Setup(Settings.AutosaveInterval);
			shouldSaveBackup.Setup(Settings.ShouldBackup);
			backupCount.Setup(Settings.BackupCount);
			syncToDspTime.Setup(Settings.SyncToDSPTime);
			inputModeDropdown.Setup(Settings.InputMode, typeof(InputMode), "Compose.UI.Top.Label.InputModeOptions");
			indicatorPositionDropdown.Setup(Settings.FrPmIndicatorPosition, typeof(FrPmPosition), "Gameplay.Selection.Settings.FrPmPosition");
			showHotkeyHintsToggle.Setup(Settings.EnableKeybindHintDisplay);
			useNativeFileBrowserToggle.Setup(Settings.UseNativeFileBrowser);
			allowCreatingNotesBackwardToggle.Setup(Settings.AllowCreatingNotesBackward);
			enableEditingArctapWidthToggle.Setup(Settings.EnableArctapWidthEditing);
			snapFloorNoteWithGrid.Setup(Settings.SnapFloorNoteWithGrid);
			blockCreatingOverlappedNotesToggle.Setup(Settings.BlockOverlapNoteCreation);
			colorblindModeToggle.Setup(Settings.EnableColorblind);
			classicArcParticleToggle.Setup(Settings.ClassicArcParticle);
			scoreDisplayDropdown.Setup(Settings.ScoreDisplayMode, typeof(ScoreDisplayMode), "Gameplay.Selection.Settings.ScoreDisplay");
			lateEarlyPositionDropdown.Setup(Settings.LateEarlyTextPosition, typeof(EarlyLateTextPosition), "Gameplay.Selection.Settings.EarlyLateTextPosition");
			showMsDifferenceToggle.Setup(Settings.DisplayMsDifference);
			showMaxToggle.Setup(Settings.ShowMaxJudgement);
			showPerfectToggle.Setup(Settings.ShowPerfectJudgement);
			showGoodToggle.Setup(Settings.ShowGoodJudgement);
			showMissToggle.Setup(Settings.ShowMissJudgement);
		}
	
		private void OnDestroy()
		{
			aspectRatioDropdown.onValueChanged.RemoveListener(OnAspectRatioDropdown);
			reloadHotkeysButton.onClick.RemoveListener(OnReloadHotkeysButton);
			openHotkeySettingsButton.onClick.RemoveListener(OnOpenHotkeySettingsButton);
			densityField.onEndEdit.RemoveListener(OnDensityField);
			openCreditsButton.onClick.RemoveListener(creditsDialog.Open);
			playbackSpeedField.onEndEdit.RemoveListener(OnPlaybackSpeedField);
			speedField.onEndEdit.RemoveListener(OnSpeedField);
			Settings.ViewportAspectRatioSetting.OnValueChanged.RemoveListener(OnAspectRatioSetting);
			Settings.ShouldAutosave.OnValueChanged.RemoveListener(OnAutosaveSetting);
			Settings.ShouldBackup.OnValueChanged.RemoveListener(OnBackupSetting);
			Settings.DropRate.OnValueChanged.RemoveListener(OnDropRateSetting);
			gameplayData.PlaybackSpeed.OnValueChange -= OnPlaybackSpeedGameplayChange;
			Values.BeatlineDensity.OnValueChange -= OnDensity;
		}
	
		private void OnReloadHotkeysButton()
		{
			Services.Navigation.ReloadHotkeys();
		}
	
		private void OnOpenHotkeySettingsButton()
		{
			string directoryName = Path.GetDirectoryName(Services.Navigation.ConfigFilePath);
			Shell.OpenExplorer(directoryName);
		}
	
		/// <summary>Parses the playback-speed input, clamps it to a minimum of 0.1, and rewrites the field from the stored value.</summary>
		private void OnPlaybackSpeedField(string text)
		{
			if (Evaluator.TryFloat(text, out var value))
			{
				gameplayData.PlaybackSpeed.Value = Mathf.Max(value, 0.1f);
			}
			playbackSpeedField.SetTextWithoutNotify(gameplayData.PlaybackSpeed.Value.ToString());
		}
	
		private void OnPlaybackSpeedGameplayChange(float playbackSpeed)
		{
			playbackSpeedField.SetTextWithoutNotify(gameplayData.PlaybackSpeed.Value.ToString());
		}
	
		private void OnAspectRatioDropdown(int value)
		{
			Settings.ViewportAspectRatioSetting.Value = value;
		}
	
		private void OnAspectRatioSetting(int value)
		{
			aspectRatioDropdown.value = value;
		}
	
		/// <summary>Converts the drop-rate input to internal units (field value x 30, minimum 0.1) and rounds it into Settings.DropRate.</summary>
		private void OnSpeedField(string value)
		{
			if (Evaluator.TryFloat(value, out var parsedDropRate))
			{
				float dropRate = Mathf.Max(parsedDropRate, 0.1f) * 30f;
				Settings.DropRate.Value = (int)Math.Round(dropRate);
			}
			speedField.SetTextWithoutNotify((Settings.DropRate.Value / 30f).ToString());
		}
	
		private void OnDropRateSetting(int value)
		{
			speedField.SetTextWithoutNotify((value / 30f).ToString("F1"));
		}
	
		private void OnDensityField(string value)
		{
			if (!EasterEggs.TryTrigger(value) && Evaluator.TryFloat(value, out var density))
			{
				Values.BeatlineDensity.Value = density;
			}
			densityField.SetTextWithoutNotify(Values.BeatlineDensity.Value.ToString());
		}
	
		private void OnDensity(float density)
		{
			densityField.SetTextWithoutNotify(Values.BeatlineDensity.Value.ToString());
		}
	
		private void OnBackupSetting(bool on)
		{
			backupCountObject.interactable = on;
		}
	
		private void OnAutosaveSetting(bool on)
		{
			autosaveIntervalObject.interactable = on;
		}
	}
	
}