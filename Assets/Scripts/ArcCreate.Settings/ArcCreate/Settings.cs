using System;
using System.Globalization;
using UnityEngine;

namespace ArcCreate
{
	/// <summary>Static registry of PlayerPrefs-backed gameplay, UI, audio, and editor settings; all instances are constructed with their persistence keys and defaults in the static constructor.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-39-35-483Z-78b913fe", Notes = 0)]
	public static class Settings
	{
		public static readonly StringSetting Locale;
	
		public static readonly IntSetting DropRate;
	
		public static readonly BoolSetting ShowEarlyLatePerfect;
	
		public static readonly BoolSetting EnableColorblind;
	
		public static readonly BoolSetting ClassicArcParticle;
	
		/// <summary>FR/PM indicator position index, defaulting to 2 on desktop and 0 on mobile.</summary>
		public static readonly IntSetting FrPmIndicatorPosition;
	
		public static readonly BoolSetting DisableAdvancedGraphics;
	
		public static readonly BoolSetting EnableMaxIndicator;
	
		public static readonly IntSetting LateEarlyTextPosition;
	
		public static readonly IntSetting ViewportAspectRatioSetting;
	
		public static readonly BoolSetting ShowGameplayDebug;
	
		public static readonly IntSetting InputMode;
	
		public static readonly IntSetting ForceTheme;
	
		public static readonly IntSetting ScoreDisplayMode;
	
		public static readonly BoolSetting SwitchResumeAndRetryPosition;
	
		public static readonly BoolSetting MirrorNotes;
	
		public static readonly BoolSetting HidePause;
	
		public static readonly IntSetting PauseButtonMode;
	
		public static readonly BoolSetting ShowMaxJudgement;
	
		public static readonly BoolSetting ShowPerfectJudgement;
	
		public static readonly BoolSetting ShowGoodJudgement;
	
		public static readonly BoolSetting ShowMissJudgement;
	
		public static readonly BoolSetting DisplayMsDifference;
	
		public static readonly IntSetting GlobalAudioOffset;
	
		public static readonly FloatSetting MusicAudio;
	
		public static readonly FloatSetting EffectAudio;
	
		/// <summary>Target framerate capped at 360, where the default -1 leaves the platform's native refresh rate in effect.</summary>
		public static readonly IntSetting Framerate;
	
		public static readonly BoolSetting VSync;
	
		public static readonly BoolSetting LimitFrameRate;
	
		public static readonly BoolSetting ShowFPSCounter;
	
		public static readonly IntSetting GridSlot;
	
		public static readonly FloatSetting ScrollSensitivityVertical;
	
		public static readonly FloatSetting ScrollSensitivityHorizontal;
	
		public static readonly FloatSetting ScrollSensitivityTimeline;
	
		public static readonly FloatSetting TrackScrollThreshold;
	
		public static readonly IntSetting TrackScrollMaxMovement;
	
		public static readonly FloatSetting CameraSensitivity;
	
		public static readonly FloatSetting GridBpmLimit;
	
		public static readonly BoolSetting ScenecontrolAutoRebuild;
	
		public static readonly IntSetting ChartSortMode;
	
		public static readonly StringSetting FFmpegPath;
	
		public static readonly StringSetting LastUsedPublisherName;
	
		public static readonly StringSetting SelectionGroupStrategy;
	
		public static readonly StringSetting SelectionSortStrategy;
	
		public static readonly StringSetting SelectionSortPackStrategy;
	
		public static readonly BoolSetting ShouldAutosave;
	
		public static readonly IntSetting AutosaveInterval;
	
		public static readonly BoolSetting ShouldBackup;
	
		public static readonly IntSetting BackupCount;
	
		public static readonly BoolSetting SyncToDSPTime;
	
		public static readonly BoolSetting AllowCreatingNotesBackward;
	
		public static readonly BoolSetting BlockOverlapNoteCreation;
	
		public static readonly BoolSetting EnableEasterEggs;
	
		public static readonly BoolSetting UseNativeFileBrowser;
	
		public static readonly BoolSetting EnableKeybindHintDisplay;
	
		public static readonly BoolSetting EnableArctapWidthEditing;
	
		public static readonly BoolSetting SnapFloorNoteWithGrid;
	
		/// <summary>Applies framerate/vSync preferences at startup, using a mobile-specific targetFrameRate path (60 when LimitFrameRate is on) and wiring change listeners to push updates live.</summary>
		[RuntimeInitializeOnLoadMethod]
		public static void OnInitialize()
		{
			if (Application.isMobilePlatform)
			{
				int maxRefreshRate = Screen.currentResolution.refreshRate;
				LimitFrameRate.OnValueChanged.AddListener(value =>
				{
					Application.targetFrameRate = (value ? 60 : maxRefreshRate);
				});
				Application.targetFrameRate = (LimitFrameRate.Value ? 60 : maxRefreshRate);
				QualitySettings.vSyncCount = 0;
			}
			else
			{
				Framerate.OnValueChanged.AddListener(value => Application.targetFrameRate = value);
				Application.targetFrameRate = Framerate.Value;
				VSync.OnValueChanged.AddListener(value => QualitySettings.vSyncCount = (value ? 1 : 0));
				QualitySettings.vSyncCount = (VSync.Value ? 1 : 0);
			}
			Application.quitting += OnApplicationQuit;
			CultureInfo.CurrentCulture = new CultureInfo("en");
		}
	
		/// <summary>Flushes PlayerPrefs on quit outside the editor; setting writes during play are otherwise not guaranteed to persist.</summary>
		private static void OnApplicationQuit()
		{
			if (!Application.isEditor)
			{
				PlayerPrefs.Save();
			}
		}
	
		static Settings()
		{
			Locale = new StringSetting("System.Locale", null);
			DropRate = new IntSetting("DropRate", 150, 0, int.MaxValue);
			ShowEarlyLatePerfect = new BoolSetting("ShowEarlyLate", true);
			EnableColorblind = new BoolSetting("EnableColorblind", false);
			ClassicArcParticle = new BoolSetting("ClassicArcParticle", false);
			FrPmIndicatorPosition = new IntSetting("IndicatorPosition", Application.isMobilePlatform ? 0 : 2);
			DisableAdvancedGraphics = new BoolSetting("DisableAdvancedGraphics", false);
			EnableMaxIndicator = new BoolSetting("EnableMaxIndicator", false);
			LateEarlyTextPosition = new IntSetting("LateEarlyTextPosition", 0);
			ViewportAspectRatioSetting = new IntSetting("ViewportAspectRatioSetting", 0);
			ShowGameplayDebug = new BoolSetting("ShowGameplayDebug", false);
			InputMode = new IntSetting("Gameplay.InputMode", 0);
			ForceTheme = new IntSetting("UI.ForceTheme", 0);
			ScoreDisplayMode = new IntSetting("UI.ScoreDisplayMode", 0);
			SwitchResumeAndRetryPosition = new BoolSetting("UI.SwitchResumeAndRetryPosition", false);
			MirrorNotes = new BoolSetting("Gameplay.Mirror", false);
			HidePause = new BoolSetting("Gameplay.HidePause", false);
			PauseButtonMode = new IntSetting("Gameplay.PauseMode", 0);
			ShowMaxJudgement = new BoolSetting("Gameplay.Judgement.ShowMax", true);
			ShowPerfectJudgement = new BoolSetting("Gameplay.Judgement.ShowPerfect", true);
			ShowGoodJudgement = new BoolSetting("Gameplay.Judgement.ShowGood", true);
			ShowMissJudgement = new BoolSetting("Gameplay.Judgement.ShowMiss", true);
			DisplayMsDifference = new BoolSetting("Gameplay.Judgement.DisplayMsDifference", false);
			GlobalAudioOffset = new IntSetting("GlobalAudioOffset", 0);
			MusicAudio = new FloatSetting("SoundPreferences.ChartAudio", 1f, 0f, 1f);
			EffectAudio = new FloatSetting("SoundPreferences.EffectAudio", 0.4f, 0f, 2f);
			Framerate = new IntSetting("DisplayFramerate", -1, 0, 360);
			VSync = new BoolSetting("EnableVSync", false);
			LimitFrameRate = new BoolSetting("LimitFrameRate", false);
			ShowFPSCounter = new BoolSetting("ShowFrameCounter", false);
			GridSlot = new IntSetting("GridSlot", 0);
			ScrollSensitivityVertical = new FloatSetting("Scroll.Vertical", 200f);
			ScrollSensitivityHorizontal = new FloatSetting("Scroll.Hozirontal", 100f);
			ScrollSensitivityTimeline = new FloatSetting("Scroll.Timeline", 0.2f);
			TrackScrollThreshold = new FloatSetting("Scroll.TrackThreshold", 0.2f);
			TrackScrollMaxMovement = new IntSetting("Scroll.MaxTiming", 200);
			CameraSensitivity = new FloatSetting("CameraSensitivity", 10f);
			GridBpmLimit = new FloatSetting("GridBpmLimit", 1000f);
			ScenecontrolAutoRebuild = new BoolSetting("ScenecontrolAutoRebuild", false);
			ChartSortMode = new IntSetting("ChartSortMode", 0);
			FFmpegPath = new StringSetting("RenderPreferences.FFmpegPath", "ffmpeg");
			LastUsedPublisherName = new StringSetting("Editor.Export.LastUsedPublisherName", null);
			SelectionGroupStrategy = new StringSetting("Selection.Group", "none");
			SelectionSortStrategy = new StringSetting("Selection.Sort", "title");
			SelectionSortPackStrategy = new StringSetting("Selection.SortPack", "addeddate");
			ShouldAutosave = new BoolSetting("Editor.Autosave.Enable", true);
			AutosaveInterval = new IntSetting("Editor.Autosave.Interval", 300, 10, int.MaxValue);
			ShouldBackup = new BoolSetting("Editor.Backup.Enable", true);
			BackupCount = new IntSetting("Editor.Backup.Count", 10, 1, int.MaxValue);
			SyncToDSPTime = new BoolSetting("Editor.SyncToDSPTime", false);
			AllowCreatingNotesBackward = new BoolSetting("Editor.AllowCreatingNotesBackward", true);
			BlockOverlapNoteCreation = new BoolSetting("Editor.BlockOverlapNote", true);
			EnableEasterEggs = new BoolSetting("Fun.EasterEggs", Application.isEditor);
			UseNativeFileBrowser = new BoolSetting("Editor.UseNativeFileBrowser", false);
			EnableKeybindHintDisplay = new BoolSetting("Editor.Navigation.KeybindHint", true);
			EnableArctapWidthEditing = new BoolSetting("Editor.Secret.ArctapWidth", false);
			SnapFloorNoteWithGrid = new BoolSetting("Editor.Secret.SnapFloorNoteWithGrid", false);
		}
	}
	
}