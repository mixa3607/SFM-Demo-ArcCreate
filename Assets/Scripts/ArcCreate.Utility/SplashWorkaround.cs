using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

/// <summary>Preserved static hook that suppresses the Unity splash screen during early runtime initialization without blocking the main thread.</summary>
[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[Preserve]
public static class SplashWorkaround
{
	/// <summary>Runs before the splash screen is displayed and, when no Pro license is present, offloads StopSplashScreen to a thread-pool task.</summary>
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	private static void BeforeSplashScreen()
	{
		if (!Application.HasProLicense())
		{
			Action action = StopSplashScreen;
			Task task = Task.Run(action);
		}
	}

	/// <summary>Immediately terminates the splash screen so the first scene can take over rendering.</summary>
	private static void StopSplashScreen()
	{
		SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
	}
}
