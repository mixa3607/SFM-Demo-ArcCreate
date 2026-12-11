using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>ScriptedAnimatorComponent that pops a RectTransform between its recorded default local scale and a configurable per-axis multiplier.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class ScaleAnimator : ScriptedAnimatorComponent
	{
		/// <summary>Per-axis factor applied to defaultScale for the shown state, initialized to (1.3, 1.3, 1) so z stays unscaled.</summary>
		[SerializeField]
		private Vector3 animationScaleMultiplier;
	
		/// <summary>Seconds to wait before either the show or hide tween begins.</summary>
		[SerializeField]
		private float delay;
	
		/// <summary>Duration in seconds of the scale tween; included with delay in AnimationLength.</summary>
		[SerializeField]
		private float animationDuration;
	
		[SerializeField]
		private Ease animationEase;
	
		/// <summary>Baseline local scale captured by RegisterDefaultValues and restored by Reset and ShowImmediate.</summary>
		[SerializeField]
		private Vector3 defaultScale;
	
		public override float AnimationLength => animationDuration + delay;
	
		public override Tween GetShowTween()
		{
			base.transform.localScale = new Vector3(
				defaultScale.x * animationScaleMultiplier.x,
				defaultScale.y * animationScaleMultiplier.y,
				defaultScale.z * animationScaleMultiplier.z);
			TweenerCore<Vector3, Vector3, VectorOptions> tween = base.transform.DOScale(defaultScale, animationDuration);
			return tween.SetEase(animationEase).SetDelay(delay);
		}
	
		public override Tween GetHideTween()
		{
			base.transform.localScale = defaultScale;
			Vector3 endValue = new Vector3(
				defaultScale.x * animationScaleMultiplier.x,
				defaultScale.y * animationScaleMultiplier.y,
				defaultScale.z * animationScaleMultiplier.z);
			TweenerCore<Vector3, Vector3, VectorOptions> tween = base.transform.DOScale(endValue, animationDuration);
			return tween.SetEase(animationEase).SetDelay(delay);
		}
	
		/// <summary>Captures the transform's current localScale as the baseline for all later show/hide transitions.</summary>
		public override void RegisterDefaultValues()
		{
			defaultScale = base.transform.localScale;
		}
	
		public override void Reset()
		{
			base.transform.localScale = defaultScale;
		}
	
		public override void SetupComponents()
		{
		}
	
		public override void HideImmediate()
		{
			base.transform.localScale = new Vector3(
				defaultScale.x * animationScaleMultiplier.x,
				defaultScale.y * animationScaleMultiplier.y,
				defaultScale.z * animationScaleMultiplier.z);
		}
	
		public override void ShowImmediate()
		{
			base.transform.localScale = defaultScale;
		}
	
		public ScaleAnimator()
		{
			animationScaleMultiplier = new Vector3(1.3f, 1.3f, 1f);
			animationDuration = 0.3f;
			animationEase = Ease.OutCubic;
		}
	}
	
}