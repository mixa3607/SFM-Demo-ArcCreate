using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition
{
	/// <summary>ITransition adapter that toggles and animates the play-retry count overlay through the TransitionScene singleton.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class PlayRetryCountTransition : ITransition
	{
		public int DurationMs
		{
			get
			{
				if (TransitionScene.Instance == null)
				{
					return 0;
				}
				return TransitionScene.Instance.PlayRetryCountAnimationDurationMs;
			}
		}
	
		public void DisableGameObject()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.PlayRetryCountGameObject.SetActive(value: false);
				TransitionScene.Instance.UpdateCameraStatus();
			}
		}
	
		public void EnableGameObject()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.PlayRetryCountGameObject.SetActive(value: true);
				TransitionScene.Instance.UpdateCameraStatus();
			}
		}
	
		public async UniTask EndTransition()
		{
			if (TransitionScene.Instance != null)
			{
				await TransitionScene.Instance.HidePlayRetryCount();
			}
		}
	
		public async UniTask StartTransition()
		{
			if (TransitionScene.Instance != null)
			{
				await TransitionScene.Instance.ShowPlayRetryCount();
			}
		}
	}
	
}