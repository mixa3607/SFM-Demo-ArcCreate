using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation
{
	/// <summary>Slides a RectTransform between its registered default position and an offset by animationMoveVector, driving the show/hide tween contract of ScriptedAnimatorComponent.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class PositionAnimator : ScriptedAnimatorComponent
	{
		/// <summary>Offset from defaultPosition that the RectTransform is hidden at; also subtracted to compute the show tween's start position.</summary>
		[SerializeField]
		private Vector2 animationMoveVector = default;
	
		/// <summary>Seconds to wait after the show/hide tween is created before it starts playing.</summary>
		[SerializeField]
		private float delay;
	
		[SerializeField]
		private float animationDuration;
	
		/// <summary>Easing curve applied to the anchored-position tween.</summary>
		[SerializeField]
		private Ease animationEase;
	
		/// <summary>Anchored position captured by RegisterDefaultValues and treated as the fully shown position.</summary>
		[SerializeField]
		private Vector2 defaultPosition;
	
		private RectTransform rect;
	
		public override float AnimationLength => animationDuration + delay;
	
		public override Tween GetShowTween()
		{
			Vector2 startPosition = defaultPosition - animationMoveVector;
			rect.anchoredPosition = startPosition;
			TweenerCore<Vector2, Vector2, VectorOptions> moveTween = rect.DOAnchorPos(defaultPosition, animationDuration);
			TweenerCore<Vector2, Vector2, VectorOptions> easedTween = moveTween.SetEase(animationEase);
			return easedTween.SetDelay(delay);
		}
	
		public override Tween GetHideTween()
		{
			rect.anchoredPosition = defaultPosition;
			Vector2 endPosition = defaultPosition - animationMoveVector;
			TweenerCore<Vector2, Vector2, VectorOptions> moveTween = rect.DOAnchorPos(endPosition, animationDuration);
			TweenerCore<Vector2, Vector2, VectorOptions> easedTween = moveTween.SetEase(animationEase);
			return easedTween.SetDelay(delay);
		}
	
		public override void SetupComponents()
		{
			RectTransform component = GetComponent<RectTransform>();
			rect = component;
		}
	
		public override void RegisterDefaultValues()
		{
			Vector2 anchoredPosition = rect.anchoredPosition;
			defaultPosition = anchoredPosition;
		}
	
		public override void Reset()
		{
			rect.anchoredPosition = defaultPosition;
		}
	
		public override void HideImmediate()
		{
			Vector2 hiddenPosition = defaultPosition - animationMoveVector;
			rect.anchoredPosition = hiddenPosition;
		}
	
		public override void ShowImmediate()
		{
			rect.anchoredPosition = defaultPosition;
		}
	
		public PositionAnimator()
		{
			animationMoveVector = new Vector2(0f, 300f);
			animationDuration = 0.3f;
			animationEase = Ease.OutCubic;
		}
	}
	
}