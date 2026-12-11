using System;
using UnityEngine;

namespace ArcCreate.Data
{
	/// <summary>Shared gameplay tuning constants and lazily cached Android API level for ArcCreate.Data.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-33-58-899Z-dc02f354", Notes = 0)]
	public class Constants
	{
		public const float DropRateScalar = 30f;
	
		public const float MinDropRate = 30f;
	
		public const float MaxDropRate = 300f;
	
		public const int MinPreviewSegmentLengthMs = 5000;
	
		/// <summary>Score multiplier applied to notes judged Good rather than Perfect.</summary>
		public const float GoodPenaltyMultipler = 0.5f;
	
		/// <summary>Upper bound on the achievable score for a chart.</summary>
		public const int MaxScore = 10000000;
	
		private static int androidVersionCode = -1;
	
		private static bool androidVersionCodeSet = false;
	
		/// <summary>Reads android.os.Build.VERSION.SDK_INT once and caches it; returns -1 until first access.</summary>
		public static int AndroidVersionCode
		{
			get
			{
				if (!androidVersionCodeSet)
				{
					AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION");
					int sdkInt = androidJavaClass.GetStatic<int>("SDK_INT");
					androidVersionCode = sdkInt;
					((IDisposable)androidJavaClass)?.Dispose();
					androidVersionCodeSet = true;
				}
				return androidVersionCode;
			}
		}
	}
	
}