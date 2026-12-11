using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[RequireComponent(typeof(RectTransform))]
public class PositionAnimator : ScriptedAnimatorComponent
{
	[SerializeField]
	private Vector2 animationMoveVector = default;

	[SerializeField]
	private float delay;

	[SerializeField]
	private float animationDuration;

	[SerializeField]
	private Ease animationEase;

	[SerializeField]
	private Vector2 defaultPosition;

	private RectTransform rect;

	public override float AnimationLength => animationDuration + delay;

	public override Tween GetShowTween()
	{
		Vector2 startPosition = defaultPosition - animationMoveVector;
		rect.anchoredPosition = startPosition;
		TweenerCore<Vector2, Vector2, VectorOptions> t = rect.DOAnchorPos(defaultPosition, animationDuration);
		TweenerCore<Vector2, Vector2, VectorOptions> t2 = t.SetEase(animationEase);
		return t2.SetDelay(delay);
	}

	public override Tween GetHideTween()
	{
		rect.anchoredPosition = defaultPosition;
		Vector2 endPosition = defaultPosition - animationMoveVector;
		TweenerCore<Vector2, Vector2, VectorOptions> t = rect.DOAnchorPos(endPosition, animationDuration);
		TweenerCore<Vector2, Vector2, VectorOptions> t2 = t.SetEase(animationEase);
		return t2.SetDelay(delay);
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
