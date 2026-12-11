using ArcCreate.Utility.Animation;
using TMPro;
using UnityEngine;

namespace ArcCreate.SceneTransition
{
	/// <summary>Resizes its RectTransform to the text's preferred size clamped to min/max bounds, and hides the host when the ReactiveText value is empty.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
	public class FitToContentText : ReactiveText
	{
		/// <summary>Extra horizontal and vertical space added to the text's preferred size before clamping.</summary>
		[SerializeField]
		private Vector2 padding;
	
		/// <summary>Upper bound for the computed width and height.</summary>
		[SerializeField]
		private Vector2 maxSize;
	
		/// <summary>Lower bound for the computed width and height.</summary>
		[SerializeField]
		private Vector2 minSize;
	
		[SerializeField]
		private RectTransform rect;
	
		/// <summary>Transform whose horizontal scale is squeezed between 0.25 and 1 to fit text into the clamped width.</summary>
		[SerializeField]
		private RectTransform textRect;
	
		/// <summary>Optional animator whose default size is kept in sync with the computed content size.</summary>
		[SerializeField]
		private RectSizeAnimator animator;
	
		/// <summary>Applies the new string, clamps the preferred size plus padding to min/max, then scales the text horizontally to fit.</summary>
		protected override void OnTextChange(string newText)
		{
			TMP_Text content = CachedText;
			content.text = newText;
	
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
			target.SetActive(!string.IsNullOrEmpty(newText));
	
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
	
}