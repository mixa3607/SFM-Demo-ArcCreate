using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace ArcCreate.Utility.Animation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
[RequireComponent(typeof(RectTransform))]
public class ScaleAnimator : ScriptedAnimatorComponent
{
	[SerializeField]
	private Vector3 animationScaleMultiplier;

	[SerializeField]
	private float delay;

	[SerializeField]
	private float animationDuration;

	[SerializeField]
	private Ease animationEase;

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
