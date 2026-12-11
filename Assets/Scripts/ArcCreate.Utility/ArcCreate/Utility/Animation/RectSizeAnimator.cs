using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>Scripted animator that tweens a RectTransform's sizeDelta between its default size and a multiplied hidden size.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class RectSizeAnimator : ScriptedAnimatorComponent
	{
		/// <summary>Per-axis factor applied to the default size to produce the hidden/start size.</summary>
		[SerializeField]
		private Vector2 animationSizeMultiplier = new Vector2(1.3f, 1.3f);
	
		/// <summary>Seconds to wait before the size tween begins; included in AnimationLength.</summary>
		[SerializeField]
		private float delay;
	
		[SerializeField]
		private float animationDuration;
	
		[SerializeField]
		private Ease animationEase;
	
		[SerializeField]
		private Vector2 defaultSize;
	
		private RectTransform rect;
	
		public override float AnimationLength => animationDuration + delay;
	
		public override Tween GetShowTween()
		{
			rect.sizeDelta = new Vector2(defaultSize.x * animationSizeMultiplier.x, defaultSize.y * animationSizeMultiplier.y);
			TweenerCore<Vector2, Vector2, VectorOptions> sizeTween = rect.DOSizeDelta(defaultSize, animationDuration);
			TweenerCore<Vector2, Vector2, VectorOptions> easedTween = sizeTween.SetEase(animationEase);
			return easedTween.SetDelay(delay);
		}
	
		public override Tween GetHideTween()
		{
			rect.sizeDelta = defaultSize;
			Vector2 endValue = new Vector2(defaultSize.x * animationSizeMultiplier.x, defaultSize.y * animationSizeMultiplier.y);
			TweenerCore<Vector2, Vector2, VectorOptions> sizeTween = rect.DOSizeDelta(endValue, animationDuration);
			TweenerCore<Vector2, Vector2, VectorOptions> easedTween = sizeTween.SetEase(animationEase);
			return easedTween.SetDelay(delay);
		}
	
		public override void RegisterDefaultValues()
		{
			Vector2 sizeDelta = rect.sizeDelta;
			defaultSize = sizeDelta;
		}
	
		public void SetDefaultSize(Vector2 size)
		{
			defaultSize = size;
		}
	
		public override void Reset()
		{
			rect.sizeDelta = defaultSize;
		}
	
		public override void SetupComponents()
		{
			RectTransform component = GetComponent<RectTransform>();
			rect = component;
		}
	
		public override void HideImmediate()
		{
			rect.sizeDelta = new Vector2(defaultSize.x * animationSizeMultiplier.x, defaultSize.y * animationSizeMultiplier.y);
		}
	
		public override void ShowImmediate()
		{
			rect.sizeDelta = defaultSize;
		}
	
		public RectSizeAnimator()
		{
			animationDuration = 0.3f;
			animationEase = Ease.OutCubic;
		}
	}
	
}