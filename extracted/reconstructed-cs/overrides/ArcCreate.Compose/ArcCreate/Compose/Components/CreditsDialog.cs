using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class CreditsDialog : Dialog
{
	[SerializeField]
	private RectTransform contentRect;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private Vector3 animationStartScale;

	[SerializeField]
	private float animationScaleDuration;

	[SerializeField]
	private float animationAlphaDuration;

	[SerializeField]
	private Ease animationScaleEasing;

	[SerializeField]
	private Ease animationAlphaEasing;

	public override void Open()
	{
		base.Open();
		contentRect.localScale = animationStartScale;
		contentRect.DOScale(Vector3.one, animationScaleDuration).SetEase(animationScaleEasing);
		canvasGroup.alpha = 0f;
		canvasGroup.DOFade(1f, animationAlphaDuration).SetEase(animationAlphaEasing);
	}

	public override void Close()
	{
		contentRect.DOScale(animationStartScale, animationScaleDuration).SetEase(animationScaleEasing);
		canvasGroup.DOFade(0f, animationAlphaDuration).SetEase(animationAlphaEasing).OnComplete(base.Close);
	}

	private void Awake()
	{
		closeButton.onClick.AddListener(Close);
	}

	private void OnDestroy()
	{
		closeButton.onClick.RemoveListener(Close);
	}
}
