using System;
using System.Collections.Generic;
using ArcCreate.Compose.Components;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Utility.Extension;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Popup table for choosing one of the chart's arc color indices; opened by PopupsService/ArcColorSelector and reports picks through OnColorChanged, with Owner identifying the requesting selector.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ArcColorPickerWindow : Table<ColorSetting>
	{
		/// <summary>Button that hides the window without changing the current color selection.</summary>
		[SerializeField]
		private Button closeButton;
	
		[SerializeField]
		private GameObject window;
	
		/// <summary>Canvas RectTransform used to convert screen click positions into local coordinates for placement.</summary>
		[SerializeField]
		private RectTransform canvasRect;
	
		/// <summary>Padding in canvas units kept between the window and each canvas edge when clamping its position.</summary>
		[SerializeField]
		private float minDistanceFromBorder;
	
		/// <summary>Cached RectTransform of the window GameObject, recentered on the canvas pivot in Awake.</summary>
		private RectTransform rect;
	
		public Action<int> OnColorChanged { get; set; }
	
		public object Owner { get; private set; }
	
		public int Color
		{
			get
			{
				return Selected.Id;
			}
			set
			{
				List<ColorSetting> data = Data;
				int index;
				if (value < 0)
				{
					index = 0;
				}
				else
				{
					index = data.Count - 1;
					if (value <= index)
					{
						index = value;
					}
				}
	
				Selected = data[index];
				OnColorChanged?.Invoke(index);
			}
		}
	
		public override ColorSetting Selected
		{
			get
			{
				return base.Selected;
			}
			set
			{
				base.Selected = value;
				OnColorChanged?.Invoke(value.Id);
				window.SetActive(false);
			}
		}
	
		/// <summary>Shows the window at the clamped screen position, rebuilds the color table, and optionally selects the given color index without firing OnColorChanged; caller becomes Owner.</summary>
		public void OpenAt(Vector2 screenPosition, int? setColor, object caller)
		{
			window.SetActive(true);
			Owner = caller;
			EventSystem.current.SetSelectedGameObject(gameObject);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPosition, null, out Vector2 localPoint);
	
			Rect canvasBounds = canvasRect.rect;
			Rect windowBounds = rect.rect;
			Vector2 pivot = rect.pivot;
	
			float halfCanvasWidth = canvasBounds.width * 0.5f;
			float halfCanvasHeight = canvasBounds.height * 0.5f;
			float minX = (0f - halfCanvasWidth) + minDistanceFromBorder + pivot.x * windowBounds.width;
			float maxX = halfCanvasWidth - minDistanceFromBorder - (1f - pivot.x) * windowBounds.width;
			float minY = (0f - halfCanvasHeight) + minDistanceFromBorder + pivot.y * windowBounds.height;
			float maxY = halfCanvasHeight - minDistanceFromBorder - (1f - pivot.y) * windowBounds.height;
	
			rect.anchoredPosition = new Vector2(
				Mathf.Clamp(localPoint.x, minX, maxX),
				Mathf.Clamp(localPoint.y, minY, maxY));
	
			UpdateTable();
			if (!setColor.HasValue)
			{
				return;
			}
	
			List<ColorSetting> data = Data;
			int value = setColor.Value;
			int index;
			if (value < 0)
			{
				index = 0;
			}
			else
			{
				index = data.Count - 1;
				if (value <= index)
				{
					index = value;
				}
			}
	
			base.Selected = data[index];
		}
	
		/// <summary>Selects the clamped color index without invoking OnColorChanged, used to mirror a selector's own value.</summary>
		public void SetColorWithoutNotify(int value)
		{
			List<ColorSetting> data = Data;
			int index;
			if (value < 0)
			{
				index = 0;
			}
			else
			{
				index = data.Count - 1;
				if (value <= index)
				{
					index = value;
				}
			}
	
			base.Selected = data[index];
		}
	
		protected override void Awake()
		{
			base.Awake();
			rect = window.GetComponent<RectTransform>();
			rect.anchorMin = new Vector2(0.5f, 0.5f);
			rect.anchorMax = new Vector2(0.5f, 0.5f);
			closeButton.onClick.AddListener(CloseWindow);
		}
	
		protected override void OnDestroy()
		{
			base.OnDestroy();
			closeButton.onClick.RemoveListener(CloseWindow);
		}
	
		protected override void UpdateRowHighlight()
		{
			foreach (Row<ColorSetting> row in Rows)
			{
				row.Highlighted = row.Reference.Equals(Selected);
			}
		}
	
		private void CloseWindow()
		{
			window.SetActive(false);
		}
	
		/// <summary>Rebuilds rows from the current chart's Arc/ArcLow hex colors, falling back to the gameplay skin's default arc and arc-low colors when the chart defines none.</summary>
		private void UpdateTable()
		{
			ChartSettings currentChart = Services.Project.CurrentChart;
			List<ColorSetting> data = Data;
			if (currentChart.Colors != null)
			{
				ColorSettings colors = currentChart.Colors;
				List<string> arcs = colors.Arc;
				List<string> arcLows = colors.ArcLow;
				int count = Mathf.Min(arcs.Count, arcLows.Count);
				data.Clear();
				for (int i = 0; i < count; i++)
				{
					arcs[i].ConvertHexToColor(out Color high);
					arcLows[i].ConvertHexToColor(out Color low);
					data.Add(new ColorSetting
					{
						Id = i,
						Low = low,
						High = high,
					});
				}
			}
			else
			{
				ISkinControl skin = Services.Gameplay.Skin;
				List<Color> defaultArcColors = skin.DefaultArcColors;
				List<Color> defaultArcLowColors = skin.DefaultArcLowColors;
				int count = defaultArcColors.Count;
				data.Clear();
				for (int i = 0; i < count; i++)
				{
					data.Add(new ColorSetting
					{
						Id = i,
						Low = defaultArcLowColors[i],
						High = defaultArcColors[i],
					});
				}
			}
	
			SetData(data);
		}
	}
	
}