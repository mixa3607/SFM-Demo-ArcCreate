using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Central static store of gameplay tuning constants, judgement windows, render alphas and shared runtime state consumed by the gameplay services.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public static class Values
	{
		public const float TrackLengthForward = 100f;
	
		public const float TrackLengthBackward = 53.5f;
	
		public const float MinInputLaneZ = 5f;
	
		public const float LaneWidth = 4.25f;
	
		public const float NoteFadeOutLength = 20f;
	
		public const float ArcY0 = 1f;
	
		public const float ArcY1 = 5.5f;
	
		public const float MinVerticalFeedbackY = 2.125f;
	
		public const float MaxLaneFeedbackY = 3.25f;
	
		public const float LaneFeedbackFadeoutDuration = 0.15f;
	
		public const float LaneFeedbackMaxAlpha = 0.15f;
	
		public const int MissJudgeWindow = 120;
	
		public const int GoodJudgeWindow = 100;
	
		public const int PerfectJudgeWindow = 50;
	
		public const int MaxJudgeWindow = 25;
	
		public const int HoldMissLateJudgeWindow = 240;
	
		public const int LongNoteMaxJudgeWindow = 2000;
	
		public const int HoldFlashCycle = 4;
	
		public const int ArcFlashCycle = 5;
	
		public const float MaxHoldAlpha = 220f / 255f;
	
		public const float MaxArcAlpha = 0.8823592f;
	
		public const float FlashArcAlphaScalar = 0.85f;
	
		public const float FlashHoldAlphaScalar = 0.85f;
	
		public const float MissedArcAlphaScalar = 0.75f;
	
		public const float MissedHoldAlphaScalar = 0.5f;
	
		public const int FadingHoldsFadeDelay = 500;
	
		public const int FadingHoldsFadeDuration = 500;
	
		public const float HoldLengthScalar = 0.26385224f;
	
		public const float ArcTapMiddleWorldXRange = 0.5f;
	
		public const float TraceMeshOffset = 0.15f;
	
		public const float ArcMeshOffset = 0.9f;
	
		public const float TraceAlphaScalar = 0.4779405f;
	
		public const float ShortTraceAlphaScalar = 0.23897025f;
	
		public const float TextParticleYOffset = 60f;
	
		public const float ArcSegmentLength = 71.42857f;
	
		public const float ArcCapSize = 0.35f;
	
		public const float ArcCapSizeAdditionMax = 0.5f;
	
		public const float TraceCapSize = 0.21f;
	
		public const float ArcCapAlpha = 1f;
	
		public const int ArcCapFadeoutDuration = 120;
	
		public const float TraceCapAlpha = 0.5f;
	
		public const float TraceAlpha = 0.4779405f;
	
		public const int HoldHighlightPersistDuration = 50;
	
		public const int HoldParticlePersistDuration = 100;
	
		public const int BeatlineThickness = 20;
	
		public const int ScoreModifyDelay = 500;
	
		public const int ArcLockDuration = 500;
	
		public const int ArcGraceDuration = 600;
	
		public const int ArcRedFlashCycle = 500;
	
		public const float ComboLostFlashDuration = 0.1f;
	
		public const float ArcHitboxX = 1.9f;
	
		public const float ArcHitboxY = 2.5f;
	
		public const float ArcTapHitboxX = 3.02f;
	
		public const float ArcTapHitboxYDown = 3.1f;
	
		public const float ArcTapHitboxYUp = 2.5f;
	
		public const float MinLongNoteTimeIncrement = 0.1f;
	
		public const float CameraY = 9f;
	
		public const float CameraZ = 9f;
	
		public const float CameraZTablet = 8f;
	
		public const float CameraRotX = 26.565f;
	
		public const float CameraRotXTablet = 27.378f;
	
		public const float SkyInputLabelX = -7.1f;
	
		public const float SkyInputLabelXTablet = -6.5f;
	
		public const float CameraTiltSpeed = 6f;
	
		public const float CameraArcPosScalar = 0.05f;
	
		public const string EarlyText = "EARLY";
	
		public const string LateText = "LATE";
	
		public const string BeatlinePoolName = "beatline";
	
		public const string TapParticlePoolName = "tapparticle";
	
		public const string ArcParticlePoolName = "arcparticle";
	
		public const string OldArcParticlePoolName = "oldarcparticle";
	
		public const string HoldParticlePoolName = "holdparticle";
	
		public const int InvalidLane = int.MinValue;
	
		public const int DelayBeforeAudioStart = 2000;
	
		public const int DelayBeforeAudioResume = 200;
	
		public static int ChartAudioOffset { get; internal set; } = 0;
	
		public static float BaseBpm { get; set; } = 100f;
	
		public static float TimingPointDensity { get; set; } = 1f;
	
		public static Color[] DefaultDifficultyColors { get; set; }
	
		public static float LaneFrom { get; set; }
	
		public static float LaneTo { get; set; }
	
		public static bool EnableArcRebuildSegment { get; set; }
	
		public static Vector2 LaneScreenHitboxBase { get; set; }
	
		public static Vector2 ScreenSizeBase { get; set; }
	
		/// <summary>Current camera viewport size in pixels, assigned by GameplayManager.SetCameraViewportRect and used to rescale lane hitboxes.</summary>
		public static Vector2 ScreenSize { get; set; }
	
		/// <summary>Lane hitbox width in screen pixels, obtained by scaling LaneScreenHitboxBase.x from ScreenSizeBase to the current ScreenSize.</summary>
		public static float LaneScreenHitboxHorizontal
		{
			get
			{
				float scaledHitboxWidth = ScreenSize.x * LaneScreenHitboxBase.x;
				return scaledHitboxWidth / ScreenSizeBase.x;
			}
		}
	
		/// <summary>Lane hitbox height in screen pixels, obtained by scaling LaneScreenHitboxBase.y from ScreenSizeBase to the current ScreenSize.</summary>
		public static float LaneScreenHitboxVertical
		{
			get
			{
				float scaledHitboxHeight = ScreenSize.y * LaneScreenHitboxBase.y;
				return scaledHitboxHeight / ScreenSizeBase.y;
			}
		}
	
		public static bool EnablePauseMenu { get; internal set; }
	
		public static bool ShouldNotifyOnAudioEnd { get; internal set; }
	
		public static int RetryCount { get; internal set; }
	
		static Values()
		{
			Color[] defaultColors = new Color[0];
			DefaultDifficultyColors = defaultColors;
			LaneFrom = 1f;
			LaneTo = 4f;
			EnableArcRebuildSegment = true;
			LaneScreenHitboxBase = Vector2.one;
			ScreenSizeBase = Vector2.one;
			ScreenSize = Vector2.one;
			EnablePauseMenu = true;
			ShouldNotifyOnAudioEnd = false;
			RetryCount = 0;
		}
	}
	
}