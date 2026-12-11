using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>CanvasGroup animator whose "show" tween fades alpha from fully opaque down to transparent, while "hide" fades back up to the alpha captured at registration time.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[RequireComponent(typeof(CanvasGroup))]
	public class FadeReverseAnimator : ScriptedAnimatorComponent
	{
		[SerializeField]
		private float animationDuration = 0.3f;
	
		[SerializeField]
		private float delay;
	
		[SerializeField]
		private Ease animationEase = Ease.OutCubic;
	
		/// <summary>Alpha captured by RegisterDefaultValues and restored as the end state of the hide tween and by HideImmediate.</summary>
		[SerializeField]
		private float defaultAlpha;
	
		private CanvasGroup canvasGroup;
	
		public override float AnimationLength => delay + animationDuration;
	
		/// <summary>Starts fully opaque and fades to transparent, then delays before completion.</summary>
		public override Tween GetShowTween()
		{
			canvasGroup.alpha = 1f;
			TweenerCore<float, float, FloatOptions> fadeTween = canvasGroup.DOFade(0f, animationDuration);
			TweenerCore<float, float, FloatOptions> easedTween = fadeTween.SetEase(animationEase);
			return easedTween.SetDelay(delay);
		}
	
		/// <summary>Starts transparent and fades to the captured default alpha, then delays before completion.</summary>
		public override Tween GetHideTween()
		{
			canvasGroup.alpha = 0f;
			TweenerCore<float, float, FloatOptions> fadeTween = canvasGroup.DOFade(defaultAlpha, animationDuration);
			TweenerCore<float, float, FloatOptions> easedTween = fadeTween.SetEase(animationEase);
			return easedTween.SetDelay(delay);
		}
	
		public override void SetupComponents()
		{
			CanvasGroup component = GetComponent<CanvasGroup>();
			canvasGroup = component;
		}
	
		public override void RegisterDefaultValues()
		{
			float alpha = canvasGroup.alpha;
			defaultAlpha = alpha;
		}
	
		public override void Reset()
		{
			canvasGroup.alpha = 0f;
		}
	
		public override void HideImmediate()
		{
			canvasGroup.alpha = defaultAlpha;
		}
	
		public override void ShowImmediate()
		{
			canvasGroup.alpha = 0f;
		}
	}
	
}