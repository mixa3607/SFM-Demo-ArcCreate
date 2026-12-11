using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice
{
	/// <summary>Drag-controlled practice playback-speed slider that maps horizontal drag position to a value between AbsoluteMin and MaxValue snapped to Increment steps and feeds it to PracticeMenu via OnValueChanged.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class SpeedSlider : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
	{
		public const int DefaultValue = 1;
	
		public const float MaxValue = 2f;
	
		public const float MinValue = 0f;
	
		public const float AbsoluteMin = 0.01f;
	
		public const float Increment = 0.05f;
	
		public const float IncrementLarge = 0.25f;
	
		public const float ClickDuration = 0.25f;
	
		/// <summary>Fill image whose horizontal anchorMax is driven by the normalized speed to visualize the value.</summary>
		[SerializeField]
		private RectTransform fillRect;
	
		[SerializeField]
		private Camera gameplayCamera;
	
		[SerializeField]
		private Button incrementButtton;
	
		[SerializeField]
		private Button decrementButtton;
	
		private float value = 1f;
	
		/// <summary>Timestamp of the last pointer-down; drags within ClickDuration of it are ignored so a tap does not move the slider.</summary>
		private float lastDown = float.MinValue;
	
		private RectTransform rect;
	
		public event Action<float> OnValueChanged;
	
		public float Value
		{
			get
			{
				return value;
			}
			set
			{
				SetValue(value);
			}
		}
	
		/// <summary>Maps the drag's local x to a 0..2 speed, snapping to Increment (or IncrementLarge when raised above the rect) and clamping to the valid range.</summary>
		public void OnDrag(PointerEventData ev)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			float dragGuardEnd = lastDown + ClickDuration;
			if (dragGuardEnd > realtimeSinceStartup)
			{
				return;
			}
	
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, ev.position, gameplayCamera, out var localPoint);
			Rect rectBounds = this.rect.rect;
			float xOffsetRatio = Mathf.Clamp(localPoint.x / rectBounds.width, -0.5f, 0.5f);
			RectTransform rectTransform = this.rect;
			float pointerHeight = Mathf.Abs(localPoint.y);
			float normalizedX = xOffsetRatio + 0.5f;
			float largeIncrementHeightThreshold = rectTransform.rect.height * 1.5f;
			float incrementStep = ((largeIncrementHeightThreshold >= pointerHeight) ? IncrementLarge : Increment);
			float clampedX = Mathf.Clamp(normalizedX, 0f, 1f);
			float scaledValue = clampedX + clampedX;
			float stepCount = scaledValue / incrementStep;
			float snappedValue = Mathf.Round(stepCount) * incrementStep;
			float clampedValue = Mathf.Clamp(snappedValue, AbsoluteMin, MaxValue);
			SetValue(clampedValue);
		}
	
		public void OnPointerUp(PointerEventData eventData)
		{
		}
	
		public void OnPointerDown(PointerEventData eventData)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			lastDown = realtimeSinceStartup;
		}
	
		public void SetValue(float value)
		{
			this.value = value;
			fillRect.anchorMin = default(Vector2);
			float fillAnchorX = this.value * 0.5f;
			fillRect.anchorMax = new Vector2(fillAnchorX, 1f);
			OnValueChanged(value);
		}
	
		public void SetValueWithoutNotify(float value)
		{
			this.value = value;
			fillRect.anchorMin = default(Vector2);
			float fillAnchorX = this.value * 0.5f;
			fillRect.anchorMax = new Vector2(fillAnchorX, 1f);
		}
	
		private void Awake()
		{
			RectTransform component = GetComponent<RectTransform>();
			rect = component;
			incrementButtton.onClick.AddListener(IncrementSpeed);
			decrementButtton.onClick.AddListener(DecrementSpeed);
		}
	
		private void OnDestroy()
		{
			incrementButtton.onClick.RemoveListener(IncrementSpeed);
			decrementButtton.onClick.RemoveListener(DecrementSpeed);
		}
	
		private void IncrementSpeed()
		{
			if (value <= AbsoluteMin)
			{
				SetValue(Increment);
			}
	
			float stepUnits = value / Increment;
			float nextStepUnits = stepUnits + 1f;
			float snappedValue = Mathf.Round(nextStepUnits) * Increment;
			float clampedValue = Mathf.Clamp(snappedValue, AbsoluteMin, MaxValue);
			SetValue(clampedValue);
		}
	
		private void DecrementSpeed()
		{
			float stepUnits = value / Increment;
			float previousStepUnits = stepUnits - 1f;
			float snappedValue = Mathf.Round(previousStepUnits) * Increment;
			float clampedValue = Mathf.Clamp(snappedValue, AbsoluteMin, MaxValue);
			SetValue(clampedValue);
		}
	
		private void UpdateUI()
		{
			fillRect.anchorMin = default(Vector2);
			float fillAnchorX = value * 0.5f;
			fillRect.anchorMax = new Vector2(fillAnchorX, 1f);
		}
	}
	
}