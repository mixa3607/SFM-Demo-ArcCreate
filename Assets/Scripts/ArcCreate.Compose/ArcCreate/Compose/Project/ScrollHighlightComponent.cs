using ArcCreate.Compose.Popups;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Pooled scrollbar marker that RawEditor positions along the input field's vertical scroll bar to flag each chart fault's line.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class ScrollHighlightComponent : MonoBehaviour
	{
		/// <summary>Marker graphic whose color is set from the fault severity via SetSeverity.</summary>
		[SerializeField]
		private Image image;
	
		/// <summary>Severity color lookup indexed by the Severity enum value (Info, Warning, Error).</summary>
		[SerializeField]
		private Color[] colors;
	
		private RectTransform rect;
	
		/// <summary>Anchors the marker at the vertical ratio of the given 1-based line (clamped to the generator's line count) and zeroes its offset.</summary>
		public void SetPosition(TextGenerator gen, Option<int> lineNumber)
		{
			Option<int> option = lineNumber;
			if (rect == null)
			{
				RectTransform component = GetComponent<RectTransform>();
				rect = component;
			}
			int lineCount = gen.lineCount;
			int line = option.Or(0);
			int clampedLine = ((line < 1) ? 1 : ((line <= lineCount) ? line : lineCount));
			Option<int> option2 = Option<int>.Some(clampedLine);
			float ratio = (float)line / (float)lineCount;
	
			Vector2 anchorMin = rect.anchorMin;
			anchorMin.y = 1f - ratio;
			rect.anchorMin = anchorMin;
	
			Vector2 anchorMax = rect.anchorMax;
			anchorMax.y = 1f - ratio;
			rect.anchorMax = anchorMax;
	
			Vector2 anchoredPosition = rect.anchoredPosition;
			anchoredPosition.y = 0f;
			rect.anchoredPosition = anchoredPosition;
		}
	
		/// <summary>Tints the marker image with the palette color matching the fault severity.</summary>
		public void SetSeverity(Severity severity)
		{
			image.color = colors[(int)severity];
		}
	}
	
}