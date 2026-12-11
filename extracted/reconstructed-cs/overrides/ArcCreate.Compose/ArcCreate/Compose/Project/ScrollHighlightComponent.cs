using ArcCreate.Compose.Popups;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[RequireComponent(typeof(RectTransform))]
public class ScrollHighlightComponent : MonoBehaviour
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private Color[] colors;

	private RectTransform rect;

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

	public void SetSeverity(Severity severity)
	{
		image.color = colors[(int)severity];
	}
}
