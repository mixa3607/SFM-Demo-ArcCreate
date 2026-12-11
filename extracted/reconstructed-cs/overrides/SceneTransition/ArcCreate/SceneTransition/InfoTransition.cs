using Cysharp.Threading.Tasks;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
public class InfoTransition : ITransition
{
	public int DurationMs
	{
		get
		{
			if (TransitionScene.Instance == null)
			{
				return 0;
			}
			return TransitionScene.Instance.InfoAnimationDurationMs;
		}
	}

	public void DisableGameObject()
	{
		if (TransitionScene.Instance != null)
		{
			TransitionScene.Instance.InfoGameObject.SetActive(value: false);
			TransitionScene.Instance.UpdateCameraStatus();
		}
	}

	public void EnableGameObject()
	{
		if (TransitionScene.Instance != null)
		{
			TransitionScene.Instance.InfoGameObject.SetActive(value: true);
			TransitionScene.Instance.UpdateCameraStatus();
		}
	}

	public async UniTask EndTransition()
	{
		if (TransitionScene.Instance != null)
		{
			await TransitionScene.Instance.HideInfo();
		}
	}

	public async UniTask StartTransition()
	{
		if (TransitionScene.Instance != null)
		{
			await TransitionScene.Instance.ShowInfo();
		}
	}
}
