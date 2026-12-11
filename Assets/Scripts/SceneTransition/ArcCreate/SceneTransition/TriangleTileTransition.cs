using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition
{
	/// <summary>Scene transition that plays the triangle-tile color and scale animation owned by TransitionScene, optionally using the combined in/out timing variant.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class TriangleTileTransition : ITransition
	{
		/// <summary>Selects the longer in/out scale animation timing instead of the out-only timing when driving TransitionScene.</summary>
		private readonly bool inOutVariant;
	
		public int DurationMs
		{
			get
			{
				if (TransitionScene.Instance == null)
				{
					return 0;
				}
				return TransitionScene.Instance.TriangleTileAnimationDurationMs(inOutVariant);
			}
		}
	
		public TriangleTileTransition(bool inOutVariant = false)
		{
			this.inOutVariant = inOutVariant;
		}
	
		public void DisableGameObject()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.TriangleTileGameObject.SetActive(false);
				TransitionScene.Instance.UpdateCameraStatus();
			}
		}
	
		public void EnableGameObject()
		{
			if (TransitionScene.Instance != null)
			{
				TransitionScene.Instance.TriangleTileGameObject.SetActive(true);
				TransitionScene.Instance.UpdateCameraStatus();
			}
		}
	
		/// <summary>Hides the triangle tile via TransitionScene and completes once its hide animation duration elapses.</summary>
		public async UniTask EndTransition()
		{
			if (TransitionScene.Instance != null)
			{
				await TransitionScene.Instance.HideTriangleTile(inOutVariant);
			}
		}
	
		/// <summary>Shows the triangle tile via TransitionScene and completes once its show animation duration elapses.</summary>
		public async UniTask StartTransition()
		{
			if (TransitionScene.Instance != null)
			{
				await TransitionScene.Instance.ShowTriangleTile(inOutVariant);
			}
		}
	}
	
}