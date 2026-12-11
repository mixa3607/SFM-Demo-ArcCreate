using System;
using System.Collections.Generic;
using ArcCreate.Compose.Popups;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Utility.Extension;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components
{
	/// <summary>Palette/inspector widget that previews an arc color as a two-tone swatch and opens the arc color picker popup when pressed.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ArcColorSelector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		[SerializeField]
		private UIGradient gradient;
	
		[SerializeField]
		private TMP_Text text;
	
		/// <summary>Selected arc color index; int.MinValue denotes a mixed selection across notes that have no single shared color.</summary>
		private int value;
	
		/// <summary>Picker popup opened by this selector, kept so external color changes can be forwarded back into it without re-notifying.</summary>
		private ArcColorPickerWindow window;
	
		public event Action<int> OnColorChanged;
	
		/// <summary>Bright arc color resolved from the chart color palette, falling back to the gameplay skin's default arc colors when the chart defines none.</summary>
		public Color PreviewColor { get; private set; }
	
		/// <summary>Dim arc color paired with PreviewColor to form the gradient's second stop.</summary>
		public Color PreviewColorLow { get; private set; }
	
		public int Value => value;
	
		public void SetValueWithoutNotify(int color)
		{
			value = color;
			SetPreview(color);
		}
	
		public void SetValue(int color)
		{
			value = color;
			SetPreview(color);
			OnColorChanged?.Invoke(color);
		}
	
		public void OnPointerDown(PointerEventData eventData)
		{
			window = Services.Popups.OpenArcColorPicker(eventData.position, value, this);
			window.OnColorChanged = OnWindow;
		}
	
		private void OnWindow(int color)
		{
			value = color;
			SetPreview(color);
			OnColorChanged?.Invoke(color);
		}
	
		/// <summary>Resolves the color index against the chart palette or skin defaults, refreshes the label and gradient, and syncs the open picker without raising OnColorChanged.</summary>
		private void SetPreview(int color)
		{
			string displayText;
			if (color == int.MinValue)
			{
				displayText = I18n.S("Compose.UI.Inspector.Mixed");
			}
			else if (color == 0)
			{
				displayText = I18n.S("Compose.UI.Project.Label.Blue");
			}
			else if (color - 1 == 0)
			{
				displayText = I18n.S("Compose.UI.Project.Label.Red");
			}
			else if (color - 1 == 1)
			{
				displayText = I18n.S("Compose.UI.Project.Label.Green");
			}
			else
			{
				displayText = color.ToString();
			}
	
			text.text = displayText;
			gradient.gameObject.SetActive(color != int.MinValue);
	
			ChartSettings currentChart = Services.Project.CurrentChart;
			if (currentChart.Colors != null)
			{
				ColorSettings colorSettings = currentChart.Colors;
				List<string> arcColors = colorSettings.Arc;
				int arcIndex;
				if (color < 0 || color > arcColors.Count - 1)
				{
					arcIndex = ((color >= 0) ? (arcColors.Count - 1) : 0);
				}
				else
				{
					arcIndex = color;
				}
	
				arcColors[arcIndex].ConvertHexToColor(out Color previewColor);
	
				ColorSettings colorSettingsLow = currentChart.Colors;
				List<string> arcLowColors = colorSettingsLow.ArcLow;
				int arcLowIndex;
				if (color < 0 || color > arcLowColors.Count - 1)
				{
					arcLowIndex = ((color >= 0) ? (arcLowColors.Count - 1) : 0);
				}
				else
				{
					arcLowIndex = color;
				}
	
				arcLowColors[arcLowIndex].ConvertHexToColor(out Color previewColorLow);
	
				gradient.m_color1 = previewColor;
				gradient.m_color2 = previewColorLow;
				gradient.enabled = false;
				gradient.enabled = true;
				PreviewColor = previewColor;
				PreviewColorLow = previewColorLow;
			}
			else
			{
				ISkinControl skin = Services.Gameplay.Skin;
				List<Color> defaultArcColors = skin.DefaultArcColors;
				int index;
				if (color >= 3)
				{
					index = 2;
				}
				else if (color >= 0)
				{
					index = color;
				}
				else
				{
					index = 0;
				}
	
				Color previewColor = defaultArcColors[index];
	
				ISkinControl skinLow = Services.Gameplay.Skin;
				List<Color> defaultArcLowColors = skinLow.DefaultArcLowColors;
				int lowIndex;
				if (color >= 3)
				{
					lowIndex = 2;
				}
				else if (color >= 0)
				{
					lowIndex = color;
				}
				else
				{
					lowIndex = 0;
				}
	
				Color previewColorLow = defaultArcLowColors[lowIndex];
	
				gradient.m_color1 = previewColor;
				gradient.m_color2 = previewColorLow;
				gradient.enabled = false;
				gradient.enabled = true;
				PreviewColor = previewColor;
				PreviewColorLow = previewColorLow;
			}
	
			if (window != null && window.Owner == this)
			{
				window.SetColorWithoutNotify(color);
			}
		}
	}
	
}