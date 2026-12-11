using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcCreate.SceneTransition
{
	/// <summary>Per-scene MonoBehaviour whose lifecycle hooks are driven by SceneTransitionManager during additive scene loads, switches, and unloads.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
	public class SceneRepresentative : MonoBehaviour
	{
		/// <summary>Override to consume the payload passed to SceneTransitionManager.SwitchScene before the outgoing scene is unloaded.</summary>
		public virtual void PassData(params object[] args)
		{
		}
	
		/// <summary>Called by SceneTransitionManager just before this scene is unloaded; release or persist scene state here.</summary>
		public virtual void OnUnloadScene()
		{
		}
	
		/// <summary>Called when this scene awakens without a Boot scene present, before the manager additively loads Boot.</summary>
		public virtual void OnNoBootScene()
		{
		}
	
		protected IEnumerator NextFrame(Action action)
		{
			yield return null;
			action();
		}
	
		protected IEnumerator EndOfFrame(Action action)
		{
			yield return new WaitForEndOfFrame();
			action();
		}
	
		/// <summary>Invoked once when the active transition finishes, after this representative is registered with the manager.</summary>
		protected virtual void OnTransitionComplete()
		{
		}
	
		/// <summary>Invoked one frame after Awake so scene initialization can run after all Awake calls in the scene have completed.</summary>
		protected virtual void OnSceneLoad()
		{
		}
	
		/// <summary>Ensures a SceneTransitionManager and a Boot scene exist, then registers this scene with the manager.</summary>
		private void Awake()
		{
			StartCoroutine(NextFrame(OnSceneLoad));
			if (SceneTransitionManager.Instance == null)
			{
				bool bootSceneLoaded = false;
				for (int i = 0; i < SceneManager.sceneCount; i++)
				{
					Scene scene = SceneManager.GetSceneAt(i);
					bootSceneLoaded |= scene.name == "Boot";
				}
				if (!bootSceneLoaded)
				{
					StartCoroutine(NextFrame(OnNoBootScene));
					SceneManager.LoadScene("Boot", LoadSceneMode.Additive);
				}
				SceneTransitionManager.StartBootSceneDev(this);
				return;
			}
			if (SceneTransitionManager.Instance.SceneRegistered)
			{
				NotifyManager();
				return;
			}
			SceneTransitionManager.StartBootSceneDev(this);
		}
	
		/// <summary>Reports this scene as the loaded representative and subscribes to the transition-end callback.</summary>
		private void NotifyManager()
		{
			SceneTransitionManager.Instance.LoadSceneComplete(this);
			SceneTransitionManager.Instance.OnTransitionEnd += OnTransitionComplete;
		}
	}
	
}