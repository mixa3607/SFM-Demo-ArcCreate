using System;
using System.Runtime.CompilerServices;
using ArcCreate.Utility.Extension;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
public class ColorPickerWindow : MonoBehaviour
{
	[SerializeField]
	private GameObject window;

	[SerializeField]
	private RectTransform canvasRect;

	[SerializeField]
	private ColorPicker picker;

	[SerializeField]
	private Slider alphaSlider;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private float minDistanceFromBorder;

	[SerializeField]
	private TMP_InputField redField;

	[SerializeField]
	private TMP_InputField greenField;

	[SerializeField]
	private TMP_InputField blueField;

	[SerializeField]
	private TMP_InputField hueField;

	[SerializeField]
	private TMP_InputField saturationField;

	[SerializeField]
	private TMP_InputField valueField;

	[SerializeField]
	private TMP_InputField alphaField;

	[SerializeField]
	private TMP_InputField hexField;

	[SerializeField]
	private Image sliderGradient;

	[SerializeField]
	private Image colorPreview;

	[SerializeField]
	private Image colorAlphaPreview;

	private RectTransform rect;

	public Action<Color> OnColorChanged { get; set; }

	public Color Color
	{
		get
		{
			return picker.color;
		}
		set
		{
			SetRGBFields(value);
			SetHSVFields(value);
			SetCommon(value);
		}
	}

	public void OpenAt(Vector2 screenPosition, Color setColor)
	{
		window.SetActive(value: true);
		closeButton.gameObject.SetActive(value: true);
		SetRGBFields(setColor);
		SetHSVFields(setColor);
		SetCommon(setColor);
		RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out var localPoint);
		float canvasWidth = canvasRect.rect.width;
		float canvasHeight = canvasRect.rect.height;
		float rectWidth = rect.rect.width;
		float rectHeight = rect.rect.height;
		Vector2 pivot = rect.pivot;
		float minX = (0f - canvasWidth * 0.5f) + minDistanceFromBorder + pivot.x * rectWidth;
		float maxX = canvasWidth * 0.5f - minDistanceFromBorder - (1f - pivot.x) * rectWidth;
		float minY = (0f - canvasHeight * 0.5f) + minDistanceFromBorder + pivot.y * rectHeight;
		float maxY = canvasHeight * 0.5f - minDistanceFromBorder - (1f - pivot.y) * rectHeight;
		Vector2 anchoredPosition = default;
		if (minX > localPoint.x)
		{
			anchoredPosition.x = minX;
		}
		else if (localPoint.x > maxX)
		{
			anchoredPosition.x = maxX;
		}
		else
		{
			anchoredPosition.x = localPoint.x;
		}
		if (minY > localPoint.y)
		{
			anchoredPosition.y = minY;
		}
		else if (localPoint.y > maxY)
		{
			anchoredPosition.y = maxY;
		}
		else
		{
			anchoredPosition.y = localPoint.y;
		}
		rect.anchoredPosition = anchoredPosition;
	}

	private void OnPicker(Color color)
	{
		if (Evaluator.TryFloat(alphaField.text, out var value))
		{
			Color color2 = new Color(color.r, color.g, color.b, value / 255f);
			SetRGBFields(color2);
			SetHSVFields(color2);
			SetCommon(color2);
			OnColorChanged?.Invoke(color2);
		}
	}

	private void OnAlphaSlider(float val)
	{
		Color color = picker.color;
		Color color2 = new Color(color.r, color.g, color.b, val);
		SetRGBFields(color2);
		SetHSVFields(color2);
		SetCommon(color2);
		OnColorChanged?.Invoke(color2);
	}

	private Color ReadFromRGBField()
	{
		Evaluator.TryFloat(redField.text, out var value);
		Evaluator.TryFloat(greenField.text, out var value2);
		Evaluator.TryFloat(blueField.text, out var value3);
		Evaluator.TryFloat(alphaField.text, out var value4);
		float num;
		if (0f > value)
		{
			num = 0f;
		}
		else
		{
			num = ((!(value > 255f)) ? value : 255f);
		}
		float num2;
		if (0f > value2)
		{
			num2 = 0f;
		}
		else
		{
			num2 = ((!(value2 > 255f)) ? value2 : 255f);
		}
		float num3;
		if (0f > value3)
		{
			num3 = 0f;
		}
		else
		{
			num3 = ((!(value3 > 255f)) ? value3 : 255f);
		}
		float num4;
		if (0f > value4)
		{
			num4 = 0f;
		}
		else
		{
			num4 = ((!(value4 > 255f)) ? value4 : 255f);
		}
		return new Color(num / 255f, num2 / 255f, num3 / 255f, num4 / 255f);
	}

	private Color ReadFromHSVField()
	{
		Evaluator.TryFloat(hueField.text, out var value);
		Evaluator.TryFloat(saturationField.text, out var value2);
		Evaluator.TryFloat(valueField.text, out var value3);
		Evaluator.TryFloat(alphaField.text, out var value4);
		float h;
		if (0f > value)
		{
			h = 0f;
		}
		else
		{
			h = ((!(value > 1f)) ? value : 1f);
		}
		float s;
		if (0f > value2)
		{
			s = 0f;
		}
		else
		{
			s = ((!(value2 > 1f)) ? value2 : 1f);
		}
		float v;
		if (0f > value3)
		{
			v = 0f;
		}
		else
		{
			v = ((value3 > 1f) ? 1f : value3);
		}
		float num;
		if (0f > value4)
		{
			num = 0f;
		}
		else
		{
			num = ((!(value4 > 255f)) ? value4 : 255f);
		}
		Color result = Color.HSVToRGB(h, s, v, hdr: true);
		result.a = num / 255f;
		return result;
	}

	private void SetRGBFields(Color color)
	{
		redField.SetTextWithoutNotify(Mathf.RoundToInt(color.r * 255f).ToString());
		greenField.SetTextWithoutNotify(Mathf.RoundToInt(color.g * 255f).ToString());
		blueField.SetTextWithoutNotify(Mathf.RoundToInt(color.b * 255f).ToString());
		alphaField.SetTextWithoutNotify(Mathf.RoundToInt(color.a * 255f).ToString());
	}

	private void SetHSVFields(Color color)
	{
		Color.RGBToHSV(color, out var H, out var S, out var V);
		hueField.SetTextWithoutNotify(H.ToString("F4"));
		saturationField.SetTextWithoutNotify(S.ToString("F4"));
		valueField.SetTextWithoutNotify(V.ToString("F4"));
	}

	private void SetCommon(Color color)
	{
		picker.SetColorWithoutNotify(color);
		alphaSlider.SetValueWithoutNotify(color.a);
		hexField.text = color.ConvertToHexCode();
		colorAlphaPreview.color = color;
		color.a = 1f;
		colorPreview.color = color;
		sliderGradient.color = color;
	}

	private void OnRGBFieldChange(string val)
	{
		Color color = ReadFromRGBField();
		SetHSVFields(color);
		SetCommon(color);
		OnColorChanged?.Invoke(color);
	}

	private void OnRGBFieldConfirm(string val)
	{
		Color color = ReadFromRGBField();
		SetRGBFields(color);
		SetHSVFields(color);
		SetCommon(color);
		OnColorChanged?.Invoke(color);
	}

	private void OnHSVFieldChange(string val)
	{
		if (Evaluator.TryFloat(alphaField.text, out var value))
		{
			Color color = ReadFromHSVField();
			color.a = value / 255f;
			SetRGBFields(color);
			SetCommon(color);
			OnColorChanged?.Invoke(color);
		}
	}

	private void OnHSVFieldConfirm(string val)
	{
		Color color = ReadFromHSVField();
		SetRGBFields(color);
		SetHSVFields(color);
		SetCommon(color);
		OnColorChanged?.Invoke(color);
	}

	private void OnHexFieldConfirm(string hex)
	{
		if (!hex.ConvertHexToColor(out var color))
		{
			hexField.text = picker.color.ConvertToHexCode();
			return;
		}
		SetRGBFields(color);
		SetHSVFields(color);
		SetCommon(color);
		OnColorChanged?.Invoke(color);
	}

	private void Awake()
	{
		picker.onColorChanged += OnPicker;
		rect = window.GetComponent<RectTransform>();
		rect.anchorMin = new Vector2(0.5f, 0.5f);
		rect.anchorMax = new Vector2(0.5f, 0.5f);
		closeButton.onClick.AddListener(CloseWindow);
		redField.onValueChanged.AddListener(OnRGBFieldChange);
		greenField.onValueChanged.AddListener(OnRGBFieldChange);
		blueField.onValueChanged.AddListener(OnRGBFieldChange);
		alphaSlider.onValueChanged.AddListener(OnAlphaSlider);
		alphaField.onValueChanged.AddListener(OnRGBFieldChange);
		redField.onEndEdit.AddListener(OnRGBFieldConfirm);
		greenField.onEndEdit.AddListener(OnRGBFieldConfirm);
		blueField.onEndEdit.AddListener(OnRGBFieldConfirm);
		alphaField.onEndEdit.AddListener(OnRGBFieldConfirm);
		hueField.onValueChanged.AddListener(OnHSVFieldChange);
		saturationField.onValueChanged.AddListener(OnHSVFieldChange);
		valueField.onValueChanged.AddListener(OnHSVFieldChange);
		hueField.onEndEdit.AddListener(OnHSVFieldConfirm);
		saturationField.onEndEdit.AddListener(OnHSVFieldConfirm);
		valueField.onEndEdit.AddListener(OnHSVFieldConfirm);
		hexField.onEndEdit.AddListener(OnHexFieldConfirm);
	}

	private void OnDestroy()
	{
		closeButton.onClick.RemoveAllListeners();
		picker.onColorChanged -= OnPicker;
		redField.onValueChanged.RemoveAllListeners();
		greenField.onValueChanged.RemoveAllListeners();
		blueField.onValueChanged.RemoveAllListeners();
		alphaSlider.onValueChanged.RemoveAllListeners();
		alphaField.onValueChanged.RemoveAllListeners();
		redField.onEndEdit.RemoveAllListeners();
		greenField.onEndEdit.RemoveAllListeners();
		blueField.onEndEdit.RemoveAllListeners();
		alphaField.onEndEdit.RemoveAllListeners();
		hueField.onValueChanged.RemoveAllListeners();
		saturationField.onValueChanged.RemoveAllListeners();
		valueField.onValueChanged.RemoveAllListeners();
		hueField.onEndEdit.RemoveAllListeners();
		saturationField.onEndEdit.RemoveAllListeners();
		valueField.onEndEdit.RemoveAllListeners();
		hexField.onEndEdit.RemoveAllListeners();
	}

	private void CloseWindow()
	{
		window.SetActive(value: false);
		closeButton.gameObject.SetActive(value: false);
	}
}
