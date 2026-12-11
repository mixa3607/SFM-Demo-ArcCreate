using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-21-39-426Z-92d9d848", Notes = 0)]
public class SceneRepresentative : MonoBehaviour
{
	public virtual void PassData(params object[] args)
	{
	}

	public virtual void OnUnloadScene()
	{
	}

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

	protected virtual void OnTransitionComplete()
	{
	}

	protected virtual void OnSceneLoad()
	{
	}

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

	private void NotifyManager()
	{
		SceneTransitionManager.Instance.LoadSceneComplete(this);
		SceneTransitionManager.Instance.OnTransitionEnd += OnTransitionComplete;
	}
}
