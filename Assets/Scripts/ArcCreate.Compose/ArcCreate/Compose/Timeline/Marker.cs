using System;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Draggable timing handle in the timeline that reports audio or chart timing to MarkerRange via OnValueChanged and OnEndEdit.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class Marker : MonoBehaviour, IDragHandler, IEventSystemHandler, IEndDragHandler
	{
		[SerializeField]
		private TMP_InputField timingField;
	
		[SerializeField]
		private RectTransform textArea;
	
		[SerializeField]
		private RectTransform numberBackground;
	
		[SerializeField]
		private float spacing;
	
		/// <summary>When set, reported timings are converted to chart timing by subtracting the global chart audio offset.</summary>
		[SerializeField]
		private bool useChartTiming;
	
		private RectTransform rectTransform;
	
		private RectTransform parentRectTransform;
	
		private RectTransform[] textRectTransform = new RectTransform[0];
	
		/// <summary>Defers syncing the input field text until it loses focus, so edits are not overwritten mid-typing.</summary>
		private bool queueTimingEdit;
	
		private int previousOffset;
	
		public int AudioTiming { get; private set; }
	
		public int ChartTiming => AudioTiming - ArcCreate.Gameplay.Values.ChartAudioOffset;
	
		public bool IsDragging { get; private set; }
	
		public bool UseChartTiming => useChartTiming;
	
		public event Action<Marker, int> OnValueChanged;
	
		public event Action<Marker, int> OnEndEdit;
	
		public void OnDrag(PointerEventData eventData)
		{
			Vector2 position = eventData.position;
			position.x = Mathf.Clamp(position.x, 0f, Screen.width);
			position.y = Mathf.Clamp(position.y, 0f, Screen.height);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRectTransform, position, eventData.pressEventCamera, out var localPoint);
			float width = parentRectTransform.rect.width;
			SetDragPosition(Mathf.Clamp(localPoint.x, 0f - width, width));
			IsDragging = true;
		}
	
		public void OnEndDrag(PointerEventData eventData)
		{
			if (OnEndEdit != null)
			{
				OnEndEdit(this, useChartTiming ? ChartTiming : AudioTiming);
			}
			IsDragging = false;
		}
	
		public void SetTiming(int timing)
		{
			int offset = (useChartTiming ? ArcCreate.Gameplay.Values.ChartAudioOffset : 0);
			AudioTiming = timing + offset;
			SetFieldText(AudioTiming);
			if (gameObject.activeInHierarchy)
			{
				UpdatePosition();
			}
			textRectTransform = textArea.GetComponentsInChildren<RectTransform>();
		}
	
		public void SetDragPosition(float x)
		{
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x = x;
			rectTransform.anchoredPosition = anchoredPosition;
			float halfWidth = parentRectTransform.rect.width * 0.5f;
			int viewFromTiming = Services.Timeline.ViewFromTiming;
			int viewToTiming = Services.Timeline.ViewToTiming;
			float normalized = (halfWidth + x) / (halfWidth + halfWidth);
			normalized = Mathf.Clamp01(normalized);
			int timing = Mathf.RoundToInt((float)(viewToTiming - viewFromTiming) * normalized + (float)viewFromTiming);
			AudioTiming = timing;
			SetFieldText(AudioTiming);
			if (OnValueChanged != null)
			{
				OnValueChanged(this, useChartTiming ? ChartTiming : AudioTiming);
			}
			AlignNumberBackground();
		}
	
		/// <summary>Resizes the background to the field width and shifts the number so it stays visible when the marker nears a timeline edge.</summary>
		private void AlignNumberBackground()
		{
			RectTransform rect = rectTransform;
			float preferredWidth = timingField.preferredWidth;
			Vector2 sizeDelta = numberBackground.sizeDelta;
			sizeDelta.x = spacing + preferredWidth;
			rect.sizeDelta = sizeDelta;
			RectTransform[] textRects = textRectTransform;
			for (int i = 0; i < textRects.Length; i++)
			{
				textRectTransform[i].anchoredPosition = Vector2.zero;
			}
			float numberHalfWidth = numberBackground.rect.width * 0.5f;
			float parentHalfWidth = parentRectTransform.rect.width * 0.5f;
			float anchoredX = rectTransform.anchoredPosition.x;
			float leftBound = 0f - parentHalfWidth + numberHalfWidth;
			float rightBound = parentHalfWidth - numberHalfWidth;
			Vector2 numberPosition = numberBackground.anchoredPosition;
			if (anchoredX <= leftBound)
			{
				numberPosition.x = leftBound - anchoredX;
			}
			else if (anchoredX >= rightBound)
			{
				numberPosition.x = rightBound - anchoredX;
			}
			else
			{
				numberPosition.x = 0f;
			}
			numberBackground.anchoredPosition = numberPosition;
		}
	
		private void Awake()
		{
			rectTransform = GetComponent<RectTransform>();
			timingField.onEndEdit.AddListener(OnTimingField);
			parentRectTransform = transform.parent.GetComponent<RectTransform>();
			textRectTransform = textArea.GetComponentsInChildren<RectTransform>();
		}
	
		private void OnDestroy()
		{
			timingField.onEndEdit.RemoveListener(OnTimingField);
		}
	
		/// <summary>Parses the input field text as a float, clamps it to the audio length, and broadcasts the resulting timing.</summary>
		private void OnTimingField(string fieldText)
		{
			if (Evaluator.TryFloat(fieldText, out float value))
			{
				int timing = Mathf.RoundToInt(value);
				int audioLength = Services.Gameplay.Audio.AudioLength;
				timing = Mathf.Clamp(timing, 0, audioLength);
				AudioTiming = timing;
				if (OnValueChanged != null)
				{
					OnValueChanged(this, useChartTiming ? ChartTiming : AudioTiming);
				}
				if (OnEndEdit != null)
				{
					OnEndEdit(this, useChartTiming ? ChartTiming : AudioTiming);
				}
			}
			timingField.text = value.ToString();
		}
	
		private void SetFieldText(int timing)
		{
			if (timingField.isFocused)
			{
				queueTimingEdit = true;
			}
			else
			{
				timingField.text = timing.ToString();
			}
		}
	
		private void Update()
		{
			UpdatePosition();
			if ((!timingField.isFocused && queueTimingEdit) || ArcCreate.Gameplay.Values.ChartAudioOffset != previousOffset)
			{
				if (useChartTiming)
				{
					AudioTiming = AudioTiming - previousOffset + ArcCreate.Gameplay.Values.ChartAudioOffset;
				}
				timingField.text = AudioTiming.ToString();
				queueTimingEdit = false;
			}
			previousOffset = ArcCreate.Gameplay.Values.ChartAudioOffset;
		}
	
		private void UpdatePosition()
		{
			int viewFromTiming = Services.Timeline.ViewFromTiming;
			int viewToTiming = Services.Timeline.ViewToTiming;
			float normalized = (float)(AudioTiming - viewFromTiming) / (float)(viewToTiming - viewFromTiming);
			float halfWidth = parentRectTransform.rect.width * 0.5f;
			normalized = Mathf.Clamp01(normalized);
			Vector2 anchoredPosition = rectTransform.anchoredPosition;
			anchoredPosition.x = halfWidth * 2f * normalized - halfWidth;
			rectTransform.anchoredPosition = anchoredPosition;
			AlignNumberBackground();
		}
	}
	
}