using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Scripting;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[Preserve]
public static class SplashWorkaround
{
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
	private static void BeforeSplashScreen()
	{
		if (!Application.HasProLicense())
		{
			Action action = StopSplashScreen;
			Task task = Task.Run(action);
		}
	}

	private static void StopSplashScreen()
	{
		SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
	}
}
