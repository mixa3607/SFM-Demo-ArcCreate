using ArcCreate.Utility.Animation;
using TMPro;
using UnityEngine;

namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
public class FitToContentText : ReactiveText
{
	[SerializeField]
	private Vector2 padding;

	[SerializeField]
	private Vector2 maxSize;

	[SerializeField]
	private Vector2 minSize;

	[SerializeField]
	private RectTransform rect;

	[SerializeField]
	private RectTransform textRect;

	[SerializeField]
	private RectSizeAnimator animator;

	protected override void OnTextChange(string text)
	{
		TMP_Text content = CachedText;
		content.text = text;

		float preferredWidth = content.preferredWidth;
		float paddedWidth = preferredWidth + padding.x;
		float targetWidth;
		if (minSize.x > paddedWidth)
		{
			targetWidth = minSize.x;
		}
		else
		{
			targetWidth = ((paddedWidth > maxSize.x) ? maxSize.x : paddedWidth);
		}

		float preferredHeight = content.preferredHeight;
		float paddedHeight = preferredHeight + padding.y;
		float targetHeight;
		if (minSize.y > paddedHeight)
		{
			targetHeight = minSize.y;
		}
		else
		{
			targetHeight = ((paddedHeight > maxSize.y) ? maxSize.y : paddedHeight);
		}

		rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, targetWidth);
		rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, targetHeight);

		GameObject target = rect.gameObject;
		target.SetActive(!string.IsNullOrEmpty(text));

		float preferredWidthForScale = content.preferredWidth;
		float paddedWidthForScale = preferredWidthForScale + padding.x;
		float scale = targetWidth / paddedWidthForScale;
		if (0.25f > scale)
		{
			scale = 0.25f;
		}
		else if (scale > 1f)
		{
			scale = 1f;
		}

		textRect.localScale = new Vector3(scale, 1f, 1f);

		if (animator != null)
		{
			animator.SetDefaultSize(new Vector2(targetWidth, targetHeight));
		}
	}
}
