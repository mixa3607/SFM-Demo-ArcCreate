using System.Collections.Generic;
using ArcCreate.Compose.Popups;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Highlight bar over a single chart-fault line in the RawEditor, colored by severity and showing the fault description as a popup hint on hover.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public class LineHighlightComponent : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		/// <summary>Fallback horizontal width used when the end character index falls outside the generated text.</summary>
		private const float MinWidth = 10f;
	
		[SerializeField]
		private Image background;
	
		/// <summary>Background palette indexed by Severity (Info, Warning, Error).</summary>
		[SerializeField]
		private Color[] colors;
	
		private RectTransform rect;
	
		private string text;
	
		private Severity severity;
	
		public void SetPosition(TextGenerator gen, float pixelPerUnit, Option<int> lineNumber, Option<int> startCharPos, Option<int> length)
		{
			if (rect == null)
			{
				rect = GetComponent<RectTransform>();
			}
	
			int lineIndex = lineNumber.Or(0);
			IList<UILineInfo> lines = gen.lines;
			if (lines.Count <= 0)
			{
				return;
			}
	
			int clampedLineIndex;
			if (lineIndex >= 0)
			{
				clampedLineIndex = lines.Count - 1;
				if (lineIndex <= clampedLineIndex)
				{
					clampedLineIndex = lineIndex;
				}
			}
			else
			{
				clampedLineIndex = 0;
			}
	
			UILineInfo lineInfo = lines[clampedLineIndex];
			UILineInfo firstLineInfo = lines[0];
			float lineOffsetY = (firstLineInfo.topY - lineInfo.topY) / pixelPerUnit;
	
			if (!startCharPos.HasValue)
			{
				rect.anchorMin = new Vector2(0f, 1f);
				rect.anchorMax = Vector2.one;
				rect.offsetMin = new Vector2(0f, rect.offsetMin.y);
				rect.offsetMax = new Vector2(0f, rect.offsetMax.y);
				rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, -lineOffsetY);
				rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, lineInfo.height / pixelPerUnit);
				return;
			}
	
			IList<UICharInfo> characters = gen.characters;
			int characterCount = gen.characterCount;
			int nextLineIndex = clampedLineIndex + 1;
			int lineEnd;
			if (nextLineIndex < gen.lineCount)
			{
				lineEnd = lines[clampedLineIndex + 1].startCharIdx - 1;
			}
			else
			{
				lineEnd = characterCount - 1;
			}
	
			int startCharIndex = lineInfo.startCharIdx + startCharPos.Value;
			if (length.HasValue && length.Value > 0)
			{
				lineEnd = startCharIndex + length.Value - 1;
			}
	
			int endCharIndex = startCharIndex + 1;
			if (endCharIndex <= lineEnd)
			{
				endCharIndex = lineEnd;
			}
	
			float startX = 0f;
			if (startCharIndex >= 0 && startCharIndex < characters.Count)
			{
				startX = characters[startCharIndex].cursorPos.x;
			}
	
			float endX;
			if (endCharIndex >= 0 && endCharIndex < characters.Count)
			{
				endX = characters[endCharIndex].cursorPos.x + characters[endCharIndex].charWidth;
			}
			else
			{
				endX = startX + MinWidth;
			}
	
			float startPosition = startX / pixelPerUnit;
			float endPosition = endX / pixelPerUnit;
			rect.anchorMin = new Vector2(0f, 1f);
			rect.anchorMax = new Vector2(0f, 1f);
			rect.anchoredPosition = new Vector2((endPosition + startPosition) * 0.5f, -lineOffsetY);
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, lineInfo.height / pixelPerUnit);
			rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Abs(endPosition - startPosition));
		}
	
		public void SetContent(Severity severity, string hintText)
		{
			this.text = hintText;
			Color[] severityColors = colors;
			this.severity = severity;
			Color color = severityColors[(int)severity];
			background.color = color;
		}
	
		public void OnPointerEnter(PointerEventData eventData)
		{
			Severity severity = this.severity;
			string hintText = this.text;
			Vector2 screenPosition = eventData.position;
			RectTransform rectTransform = rect;
			IPopupsService popupsService = Services.Popups;
			Camera enterEventCamera = eventData.enterEventCamera;
			popupsService.ShowHint(screenPosition, severity, hintText, rectTransform, enterEventCamera);
		}
	}
	
}