using System;
using UnityEngine;

namespace ArcCreate.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-33-58-899Z-dc02f354", Notes = 0)]
public class Constants
{
	public const float DropRateScalar = 30f;

	public const float MinDropRate = 30f;

	public const float MaxDropRate = 300f;

	public const int MinPreviewSegmentLengthMs = 5000;

	public const float GoodPenaltyMultipler = 0.5f;

	public const int MaxScore = 10000000;

	private static int androidVersionCode = -1;

	private static bool androidVersionCodeSet = false;

	public static int AndroidVersionCode
	{
		get
		{
			if (!androidVersionCodeSet)
			{
				AndroidJavaClass androidJavaClass = new AndroidJavaClass("android.os.Build$VERSION");
				int num = androidJavaClass.GetStatic<int>("SDK_INT");
				androidVersionCode = num;
				((IDisposable)androidJavaClass)?.Dispose();
				androidVersionCodeSet = true;
			}
			return androidVersionCode;
		}
	}
}
