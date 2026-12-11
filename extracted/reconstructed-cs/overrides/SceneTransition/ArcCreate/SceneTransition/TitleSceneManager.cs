using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
public class TitleSceneManager : MonoBehaviour
{
	public async void LoadPlayer()
	{
		print("Loading Player...");
		SceneManager.UnloadSceneAsync(1);
		await SceneTransitionManager.Instance.LoadSceneAdditive("Select");
	}

	public async void LoadRemote()
	{
		print("Loading Remote...");
		SceneManager.UnloadSceneAsync(1);
		await SceneTransitionManager.Instance.LoadSceneAdditive("Remote");
	}
}
