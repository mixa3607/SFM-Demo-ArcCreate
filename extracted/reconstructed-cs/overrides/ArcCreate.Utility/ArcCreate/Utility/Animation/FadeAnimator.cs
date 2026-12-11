using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[RequireComponent(typeof(CanvasGroup))]
public class FadeAnimator : ScriptedAnimatorComponent
{
	[SerializeField]
	private float animationDuration = 0.3f;

	[SerializeField]
	private float delay;

	[SerializeField]
	private Ease animationEase = Ease.OutCubic;

	[SerializeField]
	private float defaultAlpha;

	private CanvasGroup canvasGroup;

	public override float AnimationLength => delay + animationDuration;

	public override Tween GetShowTween()
	{
		canvasGroup.alpha = 0f;
		TweenerCore<float, float, FloatOptions> t = canvasGroup.DOFade(defaultAlpha, animationDuration);
		TweenerCore<float, float, FloatOptions> t2 = t.SetEase(animationEase);
		return t2.SetDelay(delay);
	}

	public override Tween GetHideTween()
	{
		canvasGroup.alpha = defaultAlpha;
		TweenerCore<float, float, FloatOptions> t = canvasGroup.DOFade(0f, animationDuration);
		TweenerCore<float, float, FloatOptions> t2 = t.SetEase(animationEase);
		return t2.SetDelay(delay);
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
		canvasGroup.alpha = defaultAlpha;
	}

	public override void HideImmediate()
	{
		canvasGroup.alpha = 0f;
	}

	public override void ShowImmediate()
	{
		canvasGroup.alpha = defaultAlpha;
	}
}
