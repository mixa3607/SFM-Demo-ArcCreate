using ArcCreate.Compose.Navigation;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Reparents the gameplay viewport between default and full-screen transforms, mirroring the state in Values.FullScreen and bound to F11.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[EditorScope("Display")]
	public class FullScreenToggle : MonoBehaviour
	{
		[SerializeField]
		private Button fullScreenButton;
	
		[SerializeField]
		private RectTransform gameplayViewport;
	
		[SerializeField]
		private RectTransform fullScreenTransform;
	
		[SerializeField]
		private RectTransform defaultTransform;
	
		[SerializeField]
		private GameplayViewport viewportResizer;
	
		[SerializeField]
		private GameObject fullScreenBackground;
	
		[SerializeField]
		private CanvasGroup toggleFullScreenHint;
	
		/// <summary>Dialogs/game objects hidden or closed when entering full screen so they do not overlay the viewport.</summary>
		[SerializeField]
		private GameObject[] forceCloseOnFullScreen;
	
		/// <summary>Seconds to wait before fading out the full-screen hint after entering full screen.</summary>
		[SerializeField]
		private float hideHintDelay;
	
		/// <summary>Duration in seconds of the hint fade-out tween.</summary>
		[SerializeField]
		private float hideHintDuration;
	
		[EditorAction("FullScreen", true, new string[] { "<f11>" })]
		[KeybindHint(null, Exclude = true)]
		public void Toggle()
		{
			if (!Values.FullScreen.Value)
			{
				ToFullScreen();
				return;
			}
	
			gameplayViewport.SetParent(defaultTransform, worldPositionStays: false);
			toggleFullScreenHint.DOKill();
			toggleFullScreenHint.alpha = 0f;
			fullScreenBackground.SetActive(value: false);
			Values.FullScreen.Value = false;
		}
	
		private void Awake()
		{
			fullScreenButton.onClick.AddListener(ToFullScreen);
			fullScreenBackground.SetActive(value: false);
		}
	
		private void OnDestroy()
		{
			fullScreenButton.onClick.RemoveListener(ToFullScreen);
		}
	
		private void ToFullScreen()
		{
			gameplayViewport.SetParent(fullScreenTransform, worldPositionStays: false);
			toggleFullScreenHint.alpha = 1f;
			toggleFullScreenHint.DOFade(0f, hideHintDuration).SetDelay(hideHintDelay);
			fullScreenBackground.SetActive(value: true);
			Values.FullScreen.Value = true;
	
			foreach (GameObject target in forceCloseOnFullScreen)
			{
				if (target.TryGetComponent<Dialog>(out Dialog dialog))
				{
					dialog.Close();
				}
				else
				{
					target.SetActive(value: false);
				}
			}
		}
	
		private void ToDefault()
		{
			gameplayViewport.SetParent(defaultTransform, worldPositionStays: false);
			toggleFullScreenHint.DOKill();
			toggleFullScreenHint.alpha = 0f;
			fullScreenBackground.SetActive(value: false);
			Values.FullScreen.Value = false;
		}
	}
	
}