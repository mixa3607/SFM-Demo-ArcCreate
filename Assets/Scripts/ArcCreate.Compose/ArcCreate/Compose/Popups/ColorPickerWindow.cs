using System;
using System.Runtime.CompilerServices;
using ArcCreate.Utility.Extension;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Color picker popup that keeps RGB, HSV, alpha and hex fields in sync and raises OnColorChanged for the owning PopupsService caller.</summary>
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
	
		/// <summary>Minimum gap kept between the popup and the canvas border when OpenAt clamps its anchored position.</summary>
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
				Color newColor = new Color(color.r, color.g, color.b, value / 255f);
				SetRGBFields(newColor);
				SetHSVFields(newColor);
				SetCommon(newColor);
				OnColorChanged?.Invoke(newColor);
			}
		}
	
		private void OnAlphaSlider(float alpha)
		{
			Color color = picker.color;
			Color newColor = new Color(color.r, color.g, color.b, alpha);
			SetRGBFields(newColor);
			SetHSVFields(newColor);
			SetCommon(newColor);
			OnColorChanged?.Invoke(newColor);
		}
	
		private Color ReadFromRGBField()
		{
			Evaluator.TryFloat(redField.text, out var value);
			Evaluator.TryFloat(greenField.text, out var green);
			Evaluator.TryFloat(blueField.text, out var blue);
			Evaluator.TryFloat(alphaField.text, out var alpha);
			float clampedRed;
			if (0f > value)
			{
				clampedRed = 0f;
			}
			else
			{
				clampedRed = ((!(value > 255f)) ? value : 255f);
			}
			float clampedGreen;
			if (0f > green)
			{
				clampedGreen = 0f;
			}
			else
			{
				clampedGreen = ((!(green > 255f)) ? green : 255f);
			}
			float clampedBlue;
			if (0f > blue)
			{
				clampedBlue = 0f;
			}
			else
			{
				clampedBlue = ((!(blue > 255f)) ? blue : 255f);
			}
			float clampedAlpha;
			if (0f > alpha)
			{
				clampedAlpha = 0f;
			}
			else
			{
				clampedAlpha = ((!(alpha > 255f)) ? alpha : 255f);
			}
			return new Color(clampedRed / 255f, clampedGreen / 255f, clampedBlue / 255f, clampedAlpha / 255f);
		}
	
		private Color ReadFromHSVField()
		{
			Evaluator.TryFloat(hueField.text, out var value);
			Evaluator.TryFloat(saturationField.text, out var saturation);
			Evaluator.TryFloat(valueField.text, out var valueInput);
			Evaluator.TryFloat(alphaField.text, out var alpha);
			float hue;
			if (0f > value)
			{
				hue = 0f;
			}
			else
			{
				hue = ((!(value > 1f)) ? value : 1f);
			}
			float clampedSaturation;
			if (0f > saturation)
			{
				clampedSaturation = 0f;
			}
			else
			{
				clampedSaturation = ((!(saturation > 1f)) ? saturation : 1f);
			}
			float clampedValue;
			if (0f > valueInput)
			{
				clampedValue = 0f;
			}
			else
			{
				clampedValue = ((valueInput > 1f) ? 1f : valueInput);
			}
			float clampedAlpha;
			if (0f > alpha)
			{
				clampedAlpha = 0f;
			}
			else
			{
				clampedAlpha = ((!(alpha > 255f)) ? alpha : 255f);
			}
			Color result = Color.HSVToRGB(hue, clampedSaturation, clampedValue, hdr: true);
			result.a = clampedAlpha / 255f;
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
	
		private void OnRGBFieldChange(string text)
		{
			Color color = ReadFromRGBField();
			SetHSVFields(color);
			SetCommon(color);
			OnColorChanged?.Invoke(color);
		}
	
		private void OnRGBFieldConfirm(string text)
		{
			Color color = ReadFromRGBField();
			SetRGBFields(color);
			SetHSVFields(color);
			SetCommon(color);
			OnColorChanged?.Invoke(color);
		}
	
		private void OnHSVFieldChange(string text)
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
	
		private void OnHSVFieldConfirm(string text)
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
	
}