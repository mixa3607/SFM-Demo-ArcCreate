using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcCreate.SceneTransition
{
	/// <summary>Title-screen menu entry points that unload the title scene (build index 1) and additively load the scene for the chosen play mode via SceneTransitionManager.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class TitleSceneManager : MonoBehaviour
	{
		/// <summary>Unloads the title scene (index 1) and additively loads the "Select" scene so the player can pick a chart.</summary>
		public async void LoadPlayer()
		{
			print("Loading Player...");
			SceneManager.UnloadSceneAsync(1);
			await SceneTransitionManager.Instance.LoadSceneAdditive("Select");
		}
	
		/// <summary>Unloads the title scene (index 1) and additively loads the "Remote" scene for remote-play mode.</summary>
		public async void LoadRemote()
		{
			print("Loading Remote...");
			SceneManager.UnloadSceneAsync(1);
			await SceneTransitionManager.Instance.LoadSceneAdditive("Remote");
		}
	}
	
}