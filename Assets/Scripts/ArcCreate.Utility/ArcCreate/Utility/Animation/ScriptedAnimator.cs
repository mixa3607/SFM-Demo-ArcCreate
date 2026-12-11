using DG.Tweening;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>Drives a set of ScriptedAnimatorComponent children in parallel, exposing combined show/hide tweens and a shared maximum animation length.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class ScriptedAnimator : MonoBehaviour
	{
		[SerializeField]
		private ScriptedAnimatorComponent[] components = new ScriptedAnimatorComponent[0];
	
		/// <summary>When true, the owning GameObject is activated on Show and deactivated once the Hide sequence completes.</summary>
		[SerializeField]
		private bool disableGameObject;
	
		/// <summary>Longest AnimationLength across all components, cached during setup and reported as the tween duration.</summary>
		private float length;
	
		/// <summary>Guards against re-running SetupComponents, which accumulates the maximum component animation length.</summary>
		private bool isSetup;
	
		public float Length => length;
	
		/// <summary>Tracks the intended visibility state; set true on Show and false when the Hide sequence finishes.</summary>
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
	
		/// <summary>Initializes every child component and computes the maximum animation length across them.</summary>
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
	
}