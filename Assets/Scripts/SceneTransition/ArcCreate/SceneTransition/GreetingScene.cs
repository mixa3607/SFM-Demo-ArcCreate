using ArcCreate.Utility.Animation;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.SceneTransition
{
	/// <summary>Title scene representative that plays the greeting tile animation, waits for the player to click, then hands control to the Select scene via SceneTransitionManager.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 1)]
	public class GreetingScene : SceneRepresentative
	{
		[SerializeField]
		private Button button;
	
		[SerializeField]
		private GameObject clickToStartText;
	
		[SerializeField]
		private ScriptedAnimator startupAnimator;
	
		[SerializeField]
		private ScriptedAnimator proceedAnimator;
	
		protected override void OnSceneLoad()
		{
			TransitionScene.Instance.TriangleTileGameObject.SetActive(value: true);
			TransitionScene.Instance.UpdateCameraStatus();
			startupAnimator.Show();
			TransitionScene.Instance.EnterGreetingScene();
			button.onClick.AddListener(new UnityAction(Transition));
		}
	
		private void OnDestroy()
		{
			button.onClick.RemoveListener(new UnityAction(Transition));
		}
	
		/// <summary>Hides the click prompt, starts the Select-scene color/scale transition, and kicks off the proceed animation before the actual scene switch.</summary>
		private void Transition()
		{
			button.gameObject.SetActive(value: false);
			clickToStartText.SetActive(value: false);
			TransitionScene.Instance.EnterSelectScene();
			StartTransition().Forget();
		}
	
		private async UniTask StartTransition()
		{
			proceedAnimator.Hide();
			await UniTask.Delay((int)(proceedAnimator.Length * 1000f));
			SceneTransitionManager.Instance.SwitchScene("Select").Forget();
		}
	}
	
}