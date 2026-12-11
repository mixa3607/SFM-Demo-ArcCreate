using System;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ArcCreate.Compose.Rendering;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class CrfField : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
{
	public class CrfEvent : UnityEvent<int>
	{
	}

	public const int DefaultValue = 23;

	public const int MaxValue = 51;

	public const int MinValue = 0;

	public const float ClickDuration = 0.1f;

	[SerializeField]
	private Camera editorCamera;

	[SerializeField]
	private TMP_InputField inputField;

	[SerializeField]
	private TMP_Text text;

	[SerializeField]
	private RectTransform fillRect;

	private int value = DefaultValue;

	private RectTransform rect;

	private float lastDown = float.MinValue;

	public int Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
			UpdateUI();
			OnValueChanged.Invoke(value);
		}
	}

	public CrfEvent OnValueChanged { get; private set; } = new CrfEvent();

	public void OnDrag(PointerEventData ev)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, ev.position, editorCamera, out var localPoint);
		float ratio = localPoint.x / rect.rect.width;
		if (ratio < -0.5f)
		{
			ratio = -0.5f;
		}
		else if (ratio > 0.5f)
		{
			ratio = 0.5f;
		}
		float normalized = ratio + 0.5f;
		int newValue = (int)Math.Round(normalized * (float)MaxValue);
		value = newValue;
		UpdateUI();
		OnValueChanged.Invoke(newValue);
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (Time.realtimeSinceStartup <= lastDown + ClickDuration)
		{
			inputField.SetTextWithoutNotify(value.ToString());
			inputField.gameObject.SetActive(value: true);
			text.gameObject.SetActive(value: false);
			EventSystem.current.SetSelectedGameObject(inputField.gameObject);
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		lastDown = Time.realtimeSinceStartup;
	}

	public void SetValue(int value)
	{
		this.value = value;
		UpdateUI();
		OnValueChanged.Invoke(value);
	}

	public void SetValueWithoutNotify(int value)
	{
		this.value = value;
		UpdateUI();
	}

	private void UpdateUI()
	{
		fillRect.anchorMin = Vector2.zero;
		fillRect.anchorMax = new Vector2((float)value / (float)MaxValue, 1f);
		string label;
		if (value == 0)
		{
			label = "Lossless";
		}
		else if (value == DefaultValue)
		{
			label = "Default";
		}
		else if (value <= 18)
		{
			label = "VeryLow";
		}
		else if (value <= 28)
		{
			label = "Low";
		}
		else if (value > 38)
		{
			label = "High";
		}
		else
		{
			label = "Medium";
		}
		string key = "Compose.UI.Export.Render.Settings.CRF." + label;
		string sourceText = I18n.S(key, value);
		text.SetText(sourceText);
	}

	private void Awake()
	{
		rect = GetComponent<RectTransform>();
		inputField.onDeselect.AddListener(DisableInputField);
		inputField.onEndEdit.AddListener(OnEndEdit);
		inputField.onSubmit.AddListener(OnEndEdit);
	}

	private void OnDestroy()
	{
		inputField.onDeselect.RemoveListener(DisableInputField);
		inputField.onEndEdit.RemoveListener(OnEndEdit);
		inputField.onSubmit.RemoveListener(OnEndEdit);
	}

	private void OnEndEdit(string s)
	{
		if (Evaluator.TryInt(s, out var num))
		{
			int clamped = ((num >= 52) ? MaxValue : ((num >= 0) ? num : MinValue));
			value = clamped;
			UpdateUI();
			OnValueChanged.Invoke(clamped);
		}
		inputField.gameObject.SetActive(value: false);
		text.gameObject.SetActive(value: true);
	}

	private void DisableInputField(string s)
	{
		inputField.gameObject.SetActive(value: false);
		text.gameObject.SetActive(value: true);
	}
}
