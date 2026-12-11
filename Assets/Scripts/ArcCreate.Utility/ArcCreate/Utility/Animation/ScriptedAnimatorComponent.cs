using DG.Tweening;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>Abstract base for a single tween-driven UI transition; ScriptedAnimator composites its subclasses' show/hide tweens into one sequence and takes the longest AnimationLength as the overall duration.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public abstract class ScriptedAnimatorComponent : MonoBehaviour
	{
		public abstract float AnimationLength { get; }
	
		/// <summary>Builds a fresh DOTween tween that animates this component into its shown state; the caller plays it as part of a combined sequence.</summary>
		public abstract Tween GetShowTween();
	
		/// <summary>Builds a fresh DOTween tween that animates this component into its hidden state; the caller plays it as part of a combined sequence.</summary>
		public abstract Tween GetHideTween();
	
		/// <summary>Caches component references required by the tweens; ScriptedAnimator invokes this once lazily before any animation call.</summary>
		public abstract void SetupComponents();
	
		/// <summary>Snapshots the current visual state as the value restored by Reset and ShowImmediate.</summary>
		public abstract void RegisterDefaultValues();
	
		public abstract void Reset();
	
		/// <summary>Applies the hidden state instantly with no tween, used when ScriptedAnimator is shown/hidden without animation.</summary>
		public abstract void HideImmediate();
	
		public abstract void ShowImmediate();
	}
	
}