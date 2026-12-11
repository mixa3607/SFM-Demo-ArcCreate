using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Gameplay.Audio.Practice;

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

	[SerializeField]
	private RectTransform fillRect;

	[SerializeField]
	private Camera gameplayCamera;

	[SerializeField]
	private Button incrementButtton;

	[SerializeField]
	private Button decrementButtton;

	private float value = 1f;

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

	public void OnDrag(PointerEventData ev)
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		float num = lastDown + ClickDuration;
		if (num > realtimeSinceStartup)
		{
			return;
		}

		RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, ev.position, gameplayCamera, out var localPoint);
		Rect rectBounds = this.rect.rect;
		float num2 = Mathf.Clamp(localPoint.x / rectBounds.width, -0.5f, 0.5f);
		RectTransform rectTransform = this.rect;
		float num3 = Mathf.Abs(localPoint.y);
		float num4 = num2 + 0.5f;
		float num5 = rectTransform.rect.height * 1.5f;
		float num6 = ((num5 >= num3) ? IncrementLarge : Increment);
		float num7 = Mathf.Clamp(num4, 0f, 1f);
		float num8 = num7 + num7;
		float num9 = num8 / num6;
		float num10 = Mathf.Round(num9) * num6;
		float num11 = Mathf.Clamp(num10, AbsoluteMin, MaxValue);
		SetValue(num11);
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
		float num = this.value * 0.5f;
		fillRect.anchorMax = new Vector2(num, 1f);
		OnValueChanged(value);
	}

	public void SetValueWithoutNotify(float value)
	{
		this.value = value;
		fillRect.anchorMin = default(Vector2);
		float num = this.value * 0.5f;
		fillRect.anchorMax = new Vector2(num, 1f);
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

		float num = value / Increment;
		float num2 = num + 1f;
		float num3 = Mathf.Round(num2) * Increment;
		float num4 = Mathf.Clamp(num3, AbsoluteMin, MaxValue);
		SetValue(num4);
	}

	private void DecrementSpeed()
	{
		float num = value / Increment;
		float num2 = num - 1f;
		float num3 = Mathf.Round(num2) * Increment;
		float num4 = Mathf.Clamp(num3, AbsoluteMin, MaxValue);
		SetValue(num4);
	}

	private void UpdateUI()
	{
		fillRect.anchorMin = default(Vector2);
		float num = value * 0.5f;
		fillRect.anchorMax = new Vector2(num, 1f);
	}
}
