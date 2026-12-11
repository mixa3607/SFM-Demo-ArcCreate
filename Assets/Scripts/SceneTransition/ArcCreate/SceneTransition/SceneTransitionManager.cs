using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace ArcCreate.SceneTransition
{
	/// <summary>Singleton that coordinates additive scene loading, transition playback, and hand-off of each scene's SceneRepresentative.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 1)]
	public class SceneTransitionManager : MonoBehaviour
	{
		private static SceneRepresentative currentSceneRepresentative;
	
		private static string currentScene;
	
		private TransitionSequence transition;
	
		private TransitionState transitionState;
	
		/// <summary>Set by LoadSceneComplete and polled by LoadScene to await the freshly loaded scene's representative.</summary>
		private SceneRepresentative loadingSceneRep;
	
		private readonly List<(string sceneName, SceneRepresentative representative)> additivelyLoadedScenes = new List<(string, SceneRepresentative)>();
	
		public static SceneTransitionManager Instance { get; private set; }
	
		public Action OnTransitionEnd { get; set; }
	
		public TransitionState TransitionState => transitionState;
	
		public bool IsTransitioning => transitionState != TransitionState.Idle;
	
		public bool SceneRegistered => currentSceneRepresentative != null;
	
		public static void StartBootSceneDev(SceneRepresentative rep)
		{
			currentSceneRepresentative = rep;
			currentScene = rep.gameObject.scene.name;
		}
	
		public void SetTransition(TransitionSequence transition)
		{
			this.transition = transition;
		}
	
		/// <summary>Loads sceneName additively, passes it to passData, unloads the previous scene, and drives the TransitionState machine; failures unload the new scene and are routed to onException.</summary>
		public async UniTask SwitchScene(string sceneName, Func<SceneRepresentative, UniTask> passData = null, Action<Exception> onException = null)
		{
			await UniTask.WaitUntil(() => transitionState == TransitionState.Idle);
			transitionState = TransitionState.Starting;
			if (transition != null)
			{
				await transition.Show();
				transitionState = TransitionState.Waiting;
			}
			UniTask waitTask = UniTask.Delay((transition != null) ? transition.WaitDurationMs : 0);
			SceneRepresentative rep = await LoadScene(sceneName);
			Exception ex = null;
			try
			{
				if (passData != null)
				{
					await passData(rep);
				}
				UnloadCurrentScene();
				currentScene = sceneName;
				currentSceneRepresentative = rep;
			}
			catch (Exception e)
			{
				ex = e;
				Debug.LogError(ex);
				AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(sceneName);
				if (unloadOperation is UnityWebRequestAsyncOperation unityWebRequestOperation)
				{
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter unityWebRequestAwaiter = UnityAsyncExtensions.GetAwaiter(unityWebRequestOperation);
					if (!unityWebRequestAwaiter.IsCompleted)
					{
						UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
						unityWebRequestAwaiter.UnsafeOnCompleted(() => completionSource.TrySetResult());
						await completionSource.Task;
					}
					unityWebRequestAwaiter.GetResult();
				}
				else
				{
					UnityAsyncExtensions.AsyncOperationAwaiter unloadAwaiter = UnityAsyncExtensions.GetAwaiter(unloadOperation);
					if (!unloadAwaiter.IsCompleted)
					{
						UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
						unloadAwaiter.UnsafeOnCompleted(() => completionSource.TrySetResult());
						await completionSource.Task;
					}
					unloadAwaiter.GetResult();
				}
			}
			finally
			{
				await UniTask.WaitUntil(() => waitTask.Status == UniTaskStatus.Succeeded);
				transitionState = TransitionState.Ending;
				await UniTask.NextFrame();
				if (transition != null)
				{
					await transition.Hide();
				}
				if (ex != null)
				{
					onException?.Invoke(ex);
				}
				OnTransitionEnd?.Invoke();
				OnTransitionEnd = null;
				transitionState = TransitionState.Idle;
			}
		}
	
		public async UniTask LoadSceneAdditive(string sceneName, Action<SceneRepresentative> passData = null)
		{
			await LoadScene(sceneName).ContinueWith(rep =>
			{
				passData?.Invoke(rep);
				additivelyLoadedScenes.Add((sceneName, rep));
			});
		}
	
		/// <summary>Called by SceneRepresentative.NotifyManager to hand its instance back to the pending LoadScene or SwitchScene operation.</summary>
		public void LoadSceneComplete(SceneRepresentative rep)
		{
			loadingSceneRep = rep;
		}
	
		private void Awake()
		{
			Instance = this;
			Time.timeScale = 1f;
			LoadDefaultScene().Forget();
		}
	
		private async UniTask LoadDefaultScene()
		{
			await I18n.Initialize();
			string[] requiredScenes = SceneNames.RequiredScenes;
			for (int i = 0; i < requiredScenes.Length; i++)
			{
				SceneManager.LoadScene(requiredScenes[i], LoadSceneMode.Additive);
			}
			if (SceneManager.sceneCount == SceneNames.RequiredScenes.Length + 1)
			{
				SceneManager.LoadScene("Compose", LoadSceneMode.Additive);
				currentScene = "Compose";
			}
		}
	
		private async UniTask<SceneRepresentative> LoadScene(string sceneName)
		{
			loadingSceneRep = null;
			AsyncOperation load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
			while (!load.isDone)
			{
				await UniTask.Yield();
			}
			while (loadingSceneRep == null)
			{
				await UniTask.Yield();
			}
			return loadingSceneRep;
		}
	
		private void UnloadCurrentScene()
		{
			foreach ((string sceneName, SceneRepresentative representative) in additivelyLoadedScenes)
			{
				representative.OnUnloadScene();
				SceneManager.UnloadSceneAsync(sceneName);
			}
			additivelyLoadedScenes.Clear();
			if (currentSceneRepresentative != null)
			{
				currentSceneRepresentative.OnUnloadScene();
			}
			if (currentScene != null)
			{
				SceneManager.UnloadSceneAsync(currentScene);
			}
		}
	}
	
}