using System;
using UnityEngine;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class OnFullscreen : MonoBehaviour
{
	[SerializeField]
	private bool enableOnFullScreen;

	private void Awake()
	{
		Action<bool> value = OnFullScreenChange;
		Values.FullScreen.OnValueChange += value;
	}

	private void OnDestroy()
	{
		Action<bool> value = OnFullScreenChange;
		Values.FullScreen.OnValueChange -= value;
	}

	private void OnFullScreenChange(bool fullScreen)
	{
		if (!fullScreen)
		{
			GameObject gameObject = base.gameObject;
			bool active = !enableOnFullScreen;
			gameObject.SetActive(active);
		}
		else
		{
			GameObject gameObject2 = base.gameObject;
			gameObject2.SetActive(enableOnFullScreen);
		}
	}
}
