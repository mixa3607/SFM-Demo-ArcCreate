using System;
using UnityEngine;

namespace ArcCreate.Compose.Components
{
	/// <summary>Enables or disables this GameObject in response to changes of the shared Values.FullScreen state.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class OnFullscreen : MonoBehaviour
	{
		/// <summary>Whether this object should be active while fullscreen is enabled; the object is deactivated otherwise.</summary>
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
	
		/// <summary>Applies enableOnFullScreen to this object's active state whenever fullscreen mode is toggled.</summary>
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
				GameObject selfObject = base.gameObject;
				selfObject.SetActive(enableOnFullScreen);
			}
		}
	}
	
}