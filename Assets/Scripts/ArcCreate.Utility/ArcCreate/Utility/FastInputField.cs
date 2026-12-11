using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Utility
{
	/// <summary>InputField variant that only renders the currently visible character range and drives custom horizontal/vertical scrollbars from the caret position.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class FastInputField : InputField, IScrollHandler, IEventSystemHandler
	{
		[SerializeField]
		private Scrollbar horizontalScrollbar;
	
		[SerializeField]
		private Scrollbar verticalScrollbar;
	
		[SerializeField]
		private float marginLeft = 10f;
	
		[SerializeField]
		private float marginRight = 10f;
	
		private RectTransform textRect;
	
		private RectTransform rect;
	
		private FieldInfo allowInputProperty;
	
		private int prevDrawStart;
	
		private int prevDrawEnd;
	
		private Vector2 contentSize;
	
		private Vector2 previousSize;
	
		private bool textHasChanged;
	
		/// <summary>Set by SetCurrentPosition so LateUpdate applies the queued caret jump after Unity finishes its own layout pass.</summary>
		private bool shouldJumpToPosition;
	
		private int pendingJumpToPosition;
	
		public event Action<float> OnScrollVerticalChanged;
	
		public event Action<float> OnScrollHorizontalChanged;
	
		public TextGenerator TextGenerator => cachedInputTextGenerator;
	
		public float PixelPerUnit => m_TextComponent.pixelsPerUnit;
	
		private RectTransform Rect
		{
			get
			{
				if (rect == null)
				{
					rect = GetComponent<RectTransform>();
				}
				return rect;
			}
		}
	
		private RectTransform TextRect
		{
			get
			{
				if (textRect == null)
				{
					textRect = m_TextComponent.GetComponent<RectTransform>();
				}
				return textRect;
			}
		}
	
		public int GetCharacterPosition(int line, int charId)
		{
			IList<UILineInfo> lines = cachedInputTextGenerator.lines;
			int lineCount = cachedInputTextGenerator.lineCount;
			line = Mathf.Clamp(line, 0, lineCount - 1);
			return lines[line].startCharIdx + charId;
		}
	
		public void SetCurrentPosition(int position)
		{
			ActivateInputField();
			shouldJumpToPosition = true;
			pendingJumpToPosition = position;
		}
	
		public void OnScroll(PointerEventData eventData)
		{
			float scrollX = eventData.scrollDelta.x;
			float scrollY = eventData.scrollDelta.y;
			if (Mathf.Abs(scrollX) > Mathf.Abs(scrollY) && Mathf.Abs(scrollX) > 0.1f)
			{
				float sensitivity = Settings.ScrollSensitivityHorizontal.Value;
				float scrollableWidth = contentSize.x - Rect.rect.width + marginLeft + marginRight;
				float targetPositionX = Mathf.Clamp(TextRect.anchoredPosition.x + sensitivity * scrollX, 0f - scrollableWidth, 0f);
				TextRect.anchoredPosition = new Vector2(targetPositionX + marginLeft, TextRect.anchoredPosition.y);
				OnScrollHorizontalChanged?.Invoke(targetPositionX + marginLeft);
				horizontalScrollbar.SetValueWithoutNotify((0f - targetPositionX) / scrollableWidth);
				return;
			}
			if (Mathf.Abs(scrollY) > 0.1f)
			{
				float dy = scrollY * Settings.ScrollSensitivityVertical.Value;
				OnScrollVertical(dy);
			}
		}
	
		public int GetStartLine()
		{
			return DetermineCharacterLine(m_DrawStart, cachedInputTextGenerator);
		}
	
		public void SetStartLine(int line)
		{
			int startLine = DetermineCharacterLine(m_DrawStart, cachedInputTextGenerator);
			int endLine = DetermineCharacterLine(m_DrawEnd, cachedInputTextGenerator);
			if (line < 0)
			{
				return;
			}
			int newEndLine = endLine + line - startLine;
			if (newEndLine < 0)
			{
				return;
			}
			if (line >= cachedInputTextGenerator.lineCount)
			{
				return;
			}
			if (newEndLine >= cachedInputTextGenerator.lineCount)
			{
				return;
			}
			m_DrawStart = GetLineStartPosition(cachedInputTextGenerator, line);
			m_DrawEnd = GetLineEndPosition(cachedInputTextGenerator, newEndLine);
			m_DrawStart = Mathf.Clamp(m_DrawStart, 0, m_Text.Length - 1);
			m_DrawEnd = Mathf.Clamp(m_DrawEnd, m_DrawStart, m_Text.Length);
			ForceUnityToNotBeStupid();
		}
	
		public override void OnSelect(BaseEventData eventData)
		{
		}
	
		public override void OnPointerClick(PointerEventData eventData)
		{
		}
	
		public override void OnPointerDown(PointerEventData eventData)
		{
			if (allowInputProperty == null)
			{
				allowInputProperty = GetType().BaseType.GetField("m_AllowInput", BindingFlags.Instance | BindingFlags.NonPublic);
			}
			allowInputProperty.SetValue(this, true);
			base.OnPointerDown(eventData);
		}
	
		protected override void Append(string input)
		{
			if (TouchScreenKeyboard.isSupported)
			{
				return;
			}
			int startIndex = 0;
			int i = 0;
			int length = input.Length;
			while (i < length)
			{
				char ch = input[i];
				if ((ch < ' ' && ch != '\t' && ch != '\n' && ch != '\r') || char.IsSurrogate(ch))
				{
					if (i - startIndex > 0)
					{
						Insert(input.Substring(startIndex, i - startIndex));
					}
					startIndex = i + 1;
				}
				i++;
			}
			Insert(input.Substring(startIndex, i - startIndex));
		}
	
		protected override void Append(char input)
		{
			if (!char.IsSurrogate(input) && !TouchScreenKeyboard.isSupported)
			{
				Insert(input.ToString());
			}
		}
	
		protected override void Awake()
		{
			horizontalScrollbar.onValueChanged.AddListener(OnHorizontalScrollbar);
			verticalScrollbar.onValueChanged.AddListener(OnVerticalScrollbar);
			onValueChanged.AddListener(OnTextChange);
			rect = GetComponent<RectTransform>();
			textRect = m_TextComponent.GetComponent<RectTransform>();
		}
	
		protected override void OnDestroy()
		{
			horizontalScrollbar.onValueChanged.RemoveListener(OnHorizontalScrollbar);
			verticalScrollbar.onValueChanged.RemoveListener(OnVerticalScrollbar);
			onValueChanged.RemoveListener(OnTextChange);
		}
	
		protected override void LateUpdate()
		{
			Text textComponent = m_TextComponent;
			Rect rect = Rect.rect;
			float heightDelta = rect.height - previousSize.y;
			float widthDelta = rect.width - previousSize.x;
			textComponent.enabled = 9.9999994E-11f > heightDelta * heightDelta + widthDelta * widthDelta;
			Rect sizeRect = Rect.rect;
			float widthDelta2 = sizeRect.width - previousSize.x;
			float heightDelta2 = sizeRect.height - previousSize.y;
			if (!(9.9999994E-11f > heightDelta2 * heightDelta2 + widthDelta2 * widthDelta2))
			{
				UpdateScrollbarSizes();
			}
			Rect latestRect = Rect.rect;
			previousSize = new Vector2(latestRect.width, latestRect.height);
			if (m_DrawStart != prevDrawStart || m_DrawEnd != prevDrawEnd)
			{
				prevDrawStart = m_DrawStart;
				prevDrawEnd = m_DrawEnd;
				UpdateScrollbarVerticalPosition();
			}
			if (textHasChanged)
			{
				UpdateContentSizes();
				UpdateScrollbarSizes();
				textHasChanged = false;
			}
			base.LateUpdate();
			if (shouldJumpToPosition)
			{
				caretSelectPositionInternal = pendingJumpToPosition;
				caretPositionInternal = pendingJumpToPosition;
				shouldJumpToPosition = false;
				UpdateLabel();
			}
		}
	
		private void OnTextChange(string txt)
		{
			textHasChanged = true;
		}
	
		private void OnHorizontalScrollbar(float normalizedValue)
		{
			float scrollableWidth = marginRight + (contentSize.x + marginLeft) - Rect.rect.width;
			float offsetX = scrollableWidth * normalizedValue;
			TextRect.anchoredPosition = new Vector2(0f - offsetX + marginLeft, TextRect.anchoredPosition.y);
			OnScrollHorizontalChanged?.Invoke(0f - offsetX);
		}
	
		private void OnVerticalScrollbar(float normalizedValue)
		{
			TextGenerator generator = cachedInputTextGenerator;
			float contentHeight = contentSize.y - generator.rectExtents.height;
			if (generator.lineCount <= 0)
			{
				return;
			}
			if (normalizedValue == 0f)
			{
				SetStartLine(0);
				return;
			}
			float target = contentHeight * normalizedValue;
			UILineInfo firstLine = generator.lines[0];
			if (generator.lineCount <= 0)
			{
				return;
			}
			int line = 0;
			while (line < generator.lineCount)
			{
				UILineInfo lineInfo = generator.lines[line];
				line++;
				if (firstLine.topY - lineInfo.topY + lineInfo.height >= target)
				{
					SetStartLine(line);
					return;
				}
			}
		}
	
		private void OnScrollHorizontal(float dx)
		{
			float scrollableWidth = contentSize.x - Rect.rect.width + marginLeft + marginRight;
			float targetX = Mathf.Clamp(TextRect.anchoredPosition.x + dx, 0f - scrollableWidth, 0f);
			TextRect.anchoredPosition = new Vector2(targetX + marginLeft, TextRect.anchoredPosition.y);
			OnScrollHorizontalChanged?.Invoke(targetX + marginLeft);
			horizontalScrollbar.SetValueWithoutNotify((0f - targetX) / scrollableWidth);
		}
	
		private void OnScrollVertical(float dy)
		{
			int startLine = DetermineCharacterLine(m_DrawStart, cachedInputTextGenerator);
			int endLine = DetermineCharacterLine(m_DrawEnd, cachedInputTextGenerator);
			int direction = (dy >= 0f) ? 1 : (-1);
			int newStartLine = startLine - direction;
			if (newStartLine < 0)
			{
				return;
			}
			int newEndLine = endLine - direction;
			if (newEndLine < 0)
			{
				return;
			}
			if (newStartLine >= cachedInputTextGenerator.lineCount)
			{
				return;
			}
			if (newEndLine >= cachedInputTextGenerator.lineCount)
			{
				return;
			}
			m_DrawStart = GetLineStartPosition(cachedInputTextGenerator, newStartLine);
			m_DrawEnd = GetLineEndPosition(cachedInputTextGenerator, newEndLine);
			m_DrawStart = Mathf.Clamp(m_DrawStart, 0, m_Text.Length - 1);
			m_DrawEnd = Mathf.Clamp(m_DrawEnd, m_DrawStart, m_Text.Length);
			ForceUnityToNotBeStupid();
		}
	
		private void UpdateScrollbarSizes()
		{
			horizontalScrollbar.size = Mathf.Clamp01(Rect.rect.width / contentSize.x);
			verticalScrollbar.size = Mathf.Clamp01(Rect.rect.height / contentSize.y);
		}
	
		private void UpdateContentSizes()
		{
			TextGenerator generator = cachedInputTextGenerator;
			if (generator.lineCount <= 0)
			{
				return;
			}
			UILineInfo firstLine = generator.lines[0];
			int lastLineIndex = generator.lineCount - 1;
			UILineInfo lastLine = generator.lines[lastLineIndex];
			float contentHeight = firstLine.topY - lastLine.topY + lastLine.height;
			float maxX = float.MinValue;
			float minX = float.MaxValue;
			foreach (UICharInfo character in generator.characters)
			{
				maxX = Mathf.Max(maxX, character.cursorPos.x + character.charWidth * 0.5f);
				minX = Mathf.Min(minX, character.cursorPos.x - character.charWidth * 0.5f);
			}
			contentSize.x = maxX - minX;
			contentSize.y = contentHeight;
		}
	
		private void UpdateScrollbarVerticalPosition()
		{
			int line = DetermineCharacterLine(m_DrawStart, cachedInputTextGenerator);
			TextGenerator generator = cachedInputTextGenerator;
			UILineInfo firstLine = generator.lines[0];
			UILineInfo lineInfo = generator.lines[line];
			float offsetY = (firstLine.topY - lineInfo.topY) / m_TextComponent.pixelsPerUnit;
			float scrollableHeight = contentSize.y - generator.rectExtents.height;
			float valueWithoutNotify = offsetY / scrollableHeight;
			OnScrollVerticalChanged?.Invoke(offsetY);
			verticalScrollbar.SetValueWithoutNotify(valueWithoutNotify);
		}
	
		private void Insert(string insertedText)
		{
			string textToInsert = insertedText.ToString();
			Delete();
			if (characterLimit > 0 && m_Text.Length >= characterLimit)
			{
				return;
			}
			m_Text = m_Text.Insert(m_CaretPosition, textToInsert);
			int position = caretPositionInternal + textToInsert.Length;
			caretPositionInternal = position;
			caretSelectPositionInternal = position;
			if (m_Keyboard != null && !TouchScreenKeyboard.isSupported)
			{
				m_Keyboard.text = m_Text;
			}
			UISystemProfilerApi.AddMarker("InputField.value", this);
			onValueChanged?.Invoke(m_Text);
		}
	
		private void Delete()
		{
			if (caretPositionInternal == caretSelectPositionInternal)
			{
				return;
			}
			if (caretPositionInternal < caretSelectPositionInternal)
			{
				string textBeforeCaret = m_Text.Substring(0, caretPositionInternal);
				string textAfterSelection = m_Text.Substring(caretSelectPositionInternal, m_Text.Length - caretSelectPositionInternal);
				m_Text = textBeforeCaret + textAfterSelection;
				caretSelectPositionInternal = caretPositionInternal;
			}
			else
			{
				string textBeforeSelection = m_Text.Substring(0, caretSelectPositionInternal);
				string textAfterCaret = m_Text.Substring(caretPositionInternal, m_Text.Length - caretPositionInternal);
				m_Text = textBeforeSelection + textAfterCaret;
				caretPositionInternal = caretSelectPositionInternal;
			}
		}
	
		private void UpdateTouchKeyboardFromEditChanges()
		{
			if (m_Keyboard != null && !TouchScreenKeyboard.isSupported)
			{
				m_Keyboard.text = m_Text;
			}
		}
	
		private void SendOnValueChanged()
		{
			UISystemProfilerApi.AddMarker("InputField.value", this);
			onValueChanged?.Invoke(m_Text);
		}
	
		private bool InPlaceEditing()
		{
			return !TouchScreenKeyboard.isSupported;
		}
	
		private int DetermineCharacterLine(int charPos, TextGenerator generator)
		{
			for (int i = 0; i < generator.lineCount - 1; i++)
			{
				if (generator.lines[i + 1].startCharIdx > charPos)
				{
					return i;
				}
			}
			return generator.lineCount - 1;
		}
	
		private int GetLineStartPosition(TextGenerator gen, int line)
		{
			line = Mathf.Clamp(line, 0, gen.lines.Count - 1);
			return gen.lines[line].startCharIdx;
		}
	
		private int GetLineEndPosition(TextGenerator gen, int line)
		{
			line = Mathf.Max(line, 0);
			if (line + 1 < gen.lines.Count)
			{
				return gen.lines[line + 1].startCharIdx - 1;
			}
			return gen.characterCountVisible;
		}
	
		/// <summary>Rewrites the Text component with the visible substring while temporarily detaching the dirty layout/vertex callbacks that would otherwise reset the drawn range.</summary>
		private void ForceUnityToNotBeStupid()
		{
			string visibleText = m_Text.Substring(m_DrawStart, Mathf.Min(m_DrawEnd, m_Text.Length) - m_DrawStart);
			m_TextComponent.UnregisterDirtyVerticesCallback(UpdateLabel);
			m_TextComponent.UnregisterDirtyLayoutCallback(UpdateLabel);
			m_TextComponent.text = visibleText;
			m_TextComponent.RegisterDirtyVerticesCallback(UpdateLabel);
			m_TextComponent.RegisterDirtyLayoutCallback(UpdateLabel);
			CanvasUpdateRegistry.RegisterCanvasElementForGraphicRebuild(this);
		}
	}
	
}