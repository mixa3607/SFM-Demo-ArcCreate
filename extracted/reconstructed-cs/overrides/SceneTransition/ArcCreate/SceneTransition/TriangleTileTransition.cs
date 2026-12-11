using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
public class TriangleTileTransition : ITransition
{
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

	public async UniTask EndTransition()
	{
		if (TransitionScene.Instance != null)
		{
			await TransitionScene.Instance.HideTriangleTile(inOutVariant);
		}
	}

	public async UniTask StartTransition()
	{
		if (TransitionScene.Instance != null)
		{
			await TransitionScene.Instance.ShowTriangleTile(inOutVariant);
		}
	}
}
