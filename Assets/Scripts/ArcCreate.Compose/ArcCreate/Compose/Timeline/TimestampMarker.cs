using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Draggable timeline marker bound to a Timestamp; owning TimestampDisplay pools these via SetContent and reads Timestamp/IsFocused.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TimestampMarker : MonoBehaviour, IDragHandler, IEventSystemHandler
	{
		[SerializeField]
		private TMP_InputField text;
	
		[SerializeField]
		private RectTransform textArea;
	
		[SerializeField]
		private RectTransform background;
	
		/// <summary>Horizontal padding added to the preferred text width when sizing the marker background.</summary>
		[SerializeField]
		private float spacing;
	
		/// <summary>Seconds after the input field loses focus during which IsFocused still reports true, guarding against accidental deselection.</summary>
		[SerializeField]
		private double unfocusDelay = 0.5;
	
		private RectTransform rectTransform;
	
		private RectTransform parentRectTransform;
	
		private RectTransform[] textRectTransform = new RectTransform[0];
	
		private Timestamp timestamp;
	
		private double lastFocusedTime;
	
		public Timestamp Timestamp => timestamp;
	
		public int AudioTiming
		{
			get
			{
				return timestamp.Timing;
			}
			set
			{
				timestamp.Timing = value;
				if (gameObject.activeInHierarchy)
				{
					UpdatePosition();
				}
			}
		}
	
		public bool IsFocused => lastFocusedTime + unfocusDelay >= Time.realtimeSinceStartup;
	
		/// <summary>Binds this pooled marker to the given timestamp and refreshes position and message text.</summary>
		public void SetContent(Timestamp timestamp)
		{
			this.timestamp = timestamp;
			timestamp.Timing = timestamp.Timing;
			if (gameObject.activeInHierarchy)
			{
				UpdatePosition();
			}
			text.text = timestamp.Message ?? string.Empty;
		}
	
		public void OnDrag(PointerEventData eventData)
		{
			if (Values.LockTimestampEditing)
			{
				return;
			}
	
			Vector2 position = eventData.position;
			float x = position.x;
			float screenWidth = Screen.width;
			if (x < 0f)
			{
				x = 0f;
			}
			else if (x > screenWidth)
			{
				x = screenWidth;
			}
	
			float y = position.y;
			float screenHeight = Screen.height;
			if (y < 0f)
			{
				y = 0f;
			}
			else if (y > screenHeight)
			{
				y = screenHeight;
			}
	
			RectTransform rect = parentRectTransform;
			RectTransformUtility.ScreenPointToLocalPointInRectangle(
				rect,
				new Vector2(x, y),
				eventData.pressEventCamera,
				out Vector2 localPoint);
	
			float width = parentRectTransform.rect.width;
			float dragX;
			if (0f - width > localPoint.x)
			{
				dragX = 0f - width;
			}
			else if (localPoint.x <= width)
			{
				dragX = localPoint.x;
			}
			else
			{
				dragX = width;
			}
	
			SetDragPosition(dragX);
		}
	
		private void Awake()
		{
			text.onValueChanged.AddListener(OnTextChange);
			rectTransform = GetComponent<RectTransform>();
			parentRectTransform = transform.parent.GetComponent<RectTransform>();
		}
	
		private void OnDestroy()
		{
			text.onValueChanged.RemoveListener(OnTextChange);
		}
	
		private void OnTextChange(string txt)
		{
			timestamp.Message = string.IsNullOrWhiteSpace(txt) ? null : txt;
			textRectTransform = textArea.GetComponentsInChildren<RectTransform>();
		}
	
		/// <summary>Clamps the local X position to the timeline view, converts it to a normalized ratio, and maps it back to an audio timing.</summary>
		private void SetDragPosition(float x)
		{
			rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
	
			float width = parentRectTransform.rect.width;
			int viewFromTiming = Services.Timeline.ViewFromTiming;
			int viewToTiming = Services.Timeline.ViewToTiming;
	
			float normalized = (width * 0.5f + x) / (width * 0.5f + width * 0.5f);
			if (normalized < 0f)
			{
				normalized = 0f;
			}
			else if (normalized > 1f)
			{
				normalized = 1f;
			}
	
			timestamp.Timing = Mathf.RoundToInt((float)(viewToTiming - viewFromTiming) * normalized + (float)viewFromTiming);
			if (gameObject.activeInHierarchy)
			{
				UpdatePosition();
			}
			timestamp.Timing = timestamp.Timing;
			AlignNumberBackground();
		}
	
		/// <summary>Resizes the marker to fit its text and shifts the background inward so it stays inside the timeline bounds.</summary>
		private void AlignNumberBackground()
		{
			rectTransform.sizeDelta = new Vector2(
				spacing + text.preferredWidth,
				background.sizeDelta.y);
	
			for (int i = 0; i < textRectTransform.Length; i++)
			{
				textRectTransform[i].anchoredPosition = Vector2.zero;
			}
	
			float backgroundHalfWidth = background.rect.width * 0.5f;
			float parentHalfWidth = parentRectTransform.rect.width * 0.5f;
			float x = rectTransform.anchoredPosition.x;
	
			float newX;
			if (backgroundHalfWidth - parentHalfWidth >= x)
			{
				newX = backgroundHalfWidth - parentHalfWidth - x;
			}
			else if (x >= parentHalfWidth - backgroundHalfWidth)
			{
				newX = parentHalfWidth - backgroundHalfWidth - x;
			}
			else
			{
				newX = 0f;
			}
	
			background.anchoredPosition = new Vector2(newX, background.anchoredPosition.y);
		}
	
		private void Update()
		{
			UpdatePosition();
			if (text.isFocused)
			{
				lastFocusedTime = Time.realtimeSinceStartup;
			}
		}
	
		private void UpdatePosition()
		{
			int viewFromTiming = Services.Timeline.ViewFromTiming;
			int viewToTiming = Services.Timeline.ViewToTiming;
			float normalized = (float)(timestamp.Timing - viewFromTiming) / (float)(viewToTiming - viewFromTiming);
	
			float halfWidth = parentRectTransform.rect.width * 0.5f;
			if (normalized < 0f)
			{
				normalized = 0f;
			}
			else if (normalized > 1f)
			{
				normalized = 1f;
			}
	
			float x = halfWidth * 2f * normalized - halfWidth;
			rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
			AlignNumberBackground();
		}
	}
	
}