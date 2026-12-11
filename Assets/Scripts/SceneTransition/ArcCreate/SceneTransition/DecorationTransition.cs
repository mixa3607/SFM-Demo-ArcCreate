using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition
{
	/// <summary>ITransition implementation that shows and hides the decoration panel owned by the TransitionScene singleton.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class DecorationTransition : ITransition
	{
		public int DurationMs
		{
			get
			{
				if (TransitionScene.Instance == null)
				{
					return 0;
				}
				return TransitionScene.Instance.DecorationAnimationDurationMs;
			}
		}
	
		public void DisableGameObject()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.DecorationGameObject.SetActive(false);
				TransitionScene.Instance.UpdateCameraStatus();
			}
		}
	
		public void EnableGameObject()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.DecorationGameObject.SetActive(true);
				TransitionScene.Instance.UpdateCameraStatus();
			}
		}
	
		/// <summary>Awaits the decoration hide animation; does nothing when no TransitionScene instance exists.</summary>
		public async UniTask EndTransition()
		{
			if (TransitionScene.Instance != null)
			{
				await TransitionScene.Instance.HideDecoration();
			}
		}
	
		/// <summary>Awaits the decoration show animation; does nothing when no TransitionScene instance exists.</summary>
		public async UniTask StartTransition()
		{
			if (TransitionScene.Instance != null)
			{
				await TransitionScene.Instance.ShowDecoration();
			}
		}
	}
	
}