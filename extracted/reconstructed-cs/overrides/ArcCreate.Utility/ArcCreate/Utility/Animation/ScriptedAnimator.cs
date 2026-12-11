using DG.Tweening;
using UnityEngine;

namespace ArcCreate.Utility.Animation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public class ScriptedAnimator : MonoBehaviour
{
	[SerializeField]
	private ScriptedAnimatorComponent[] components = new ScriptedAnimatorComponent[0];

	[SerializeField]
	private bool disableGameObject;

	private float length;

	private bool isSetup;

	public float Length => length;

	public bool IsShown { get; private set; }

	public void ShowImmediate()
	{
		foreach (ScriptedAnimatorComponent component in components)
		{
			component.ShowImmediate();
		}
	}

	public void HideImmediate()
	{
		foreach (ScriptedAnimatorComponent component in components)
		{
			component.HideImmediate();
		}
	}

	public void Show()
	{
		if (disableGameObject)
		{
			gameObject.SetActive(value: true);
		}
		IsShown = true;
		if (!isSetup)
		{
			SetupComponents();
		}
		Sequence sequence = DOTween.Sequence();
		foreach (ScriptedAnimatorComponent component in components)
		{
			sequence = sequence.Insert(0f, component.GetShowTween());
		}
		sequence.Play();
	}

	public void Hide()
	{
		if (!isSetup)
		{
			SetupComponents();
		}
		Sequence sequence = DOTween.Sequence();
		foreach (ScriptedAnimatorComponent component in components)
		{
			sequence = sequence.Insert(0f, component.GetHideTween());
		}
		sequence.Play().OnComplete(delegate
		{
			if (disableGameObject)
			{
				gameObject.SetActive(value: false);
			}
			IsShown = false;
		});
	}

	public void Reset()
	{
		if (!isSetup)
		{
			SetupComponents();
		}
		foreach (ScriptedAnimatorComponent component in components)
		{
			component.Reset();
		}
	}

	public void RegisterDefaultValues()
	{
		if (!isSetup)
		{
			SetupComponents();
		}
		foreach (ScriptedAnimatorComponent component in components)
		{
			component.RegisterDefaultValues();
		}
	}

	public Tween GetShowTween(out float duration)
	{
		if (!isSetup)
		{
			SetupComponents();
		}
		Sequence sequence = DOTween.Sequence();
		foreach (ScriptedAnimatorComponent component in components)
		{
			sequence = sequence.Insert(0f, component.GetShowTween());
		}
		duration = length;
		return sequence;
	}

	public Tween GetHideTween(out float duration)
	{
		if (!isSetup)
		{
			SetupComponents();
		}
		Sequence sequence = DOTween.Sequence();
		foreach (ScriptedAnimatorComponent component in components)
		{
			sequence = sequence.Insert(0f, component.GetHideTween());
		}
		duration = length;
		return sequence;
	}

	public void SetupComponents()
	{
		foreach (ScriptedAnimatorComponent component in components)
		{
			component.SetupComponents();
			length = Mathf.Max(length, component.AnimationLength);
		}
		isSetup = true;
	}

	private void Awake()
	{
		SetupComponents();
	}
}
