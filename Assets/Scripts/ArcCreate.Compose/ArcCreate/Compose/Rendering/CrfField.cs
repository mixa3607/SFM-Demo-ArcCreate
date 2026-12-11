using System;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace ArcCreate.Compose.Rendering
{
	/// <summary>Drag/click widget for selecting the video render CRF quality (0-51), reporting changes to VideoRenderService via OnValueChanged.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class CrfField : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler
	{
		public class CrfEvent : UnityEvent<int>
		{
		}
	
		/// <summary>CRF value with the neutral "Default" label; also the initial value before any settings are applied.</summary>
		public const int DefaultValue = 23;
	
		public const int MaxValue = 51;
	
		public const int MinValue = 0;
	
		/// <summary>Maximum pointer-down duration, in seconds, that still counts as a click and opens the text input instead of dragging.</summary>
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
	
		/// <summary>Refreshes the fill bar and maps the CRF value into a localized quality label band (Lossless/Default/VeryLow/Low/Medium/High).</summary>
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
	
		/// <summary>Parses the submitted text as a CRF value, clamps it to the min/max range, and then hides the input field.</summary>
		private void OnEndEdit(string inputText)
		{
			if (Evaluator.TryInt(inputText, out var parsedValue))
			{
				int clamped = ((parsedValue >= 52) ? MaxValue : ((parsedValue >= 0) ? parsedValue : MinValue));
				value = clamped;
				UpdateUI();
				OnValueChanged.Invoke(clamped);
			}
			inputField.gameObject.SetActive(value: false);
			text.gameObject.SetActive(value: true);
		}
	
		private void DisableInputField(string inputText)
		{
			inputField.gameObject.SetActive(value: false);
			text.gameObject.SetActive(value: true);
		}
	}
	
}