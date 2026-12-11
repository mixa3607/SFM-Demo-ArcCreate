using System;
using System.Collections.Generic;
using ArcCreate.Compose.Components;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Utility.Extension;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Edits chart trace, shadow, and arc colors, debouncing writes back to the gameplay skin and chart settings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class ChartColorsUI : ChartMetadataUI
	{
		/// <summary>Delay in seconds before pending color edits are applied.</summary>
		[SerializeField]
		private float debounceSeconds = 0.5f;
	
		[SerializeField]
		private ColorInputField traceBody;
	
		[SerializeField]
		private ColorInputField shadow;
	
		[SerializeField]
		private ArcColorInputField arcBlue;
	
		[SerializeField]
		private ArcColorInputField arcRed;
	
		[SerializeField]
		private ArcColorInputField arcGreen;
	
		[SerializeField]
		private List<ArcColorInputField> arcCustom;
	
		[SerializeField]
		private Button newArcColorButton;
	
		[SerializeField]
		private Button resetTraceButton;
	
		[SerializeField]
		private Button resetShadowButton;
	
		[SerializeField]
		private Transform arcParent;
	
		[SerializeField]
		private GameObject colorInputFieldPrefab;
	
		[SerializeField]
		private RectTransform layout;
	
		/// <summary>Realtime timestamp at which pending color edits are flushed; float.MaxValue disables the flush.</summary>
		private float applyAfter = float.MaxValue;
	
		protected override void ApplyChartSettings(ChartSettings chart)
		{
			foreach (ArcColorInputField field in arcCustom)
			{
				field.OnValueChange -= Schedule;
				UnityEngine.Object.Destroy(field.gameObject);
			}
	
			arcCustom.Clear();
	
			ISkinControl skin = Services.Gameplay.Skin;
			List<Color> defaultArcColors = skin.DefaultArcColors;
			List<Color> defaultArcLowColors = skin.DefaultArcLowColors;
			Color defaultTraceColor = skin.DefaultTraceColor;
			Color defaultShadowColor = skin.DefaultShadowColor;
	
			arcBlue.DefaultColorHigh = defaultArcColors[0];
			arcRed.DefaultColorHigh = defaultArcColors[1];
			arcGreen.DefaultColorHigh = defaultArcColors[2];
			arcBlue.DefaultColorLow = defaultArcLowColors[0];
			arcRed.DefaultColorLow = defaultArcLowColors[1];
			arcGreen.DefaultColorLow = defaultArcLowColors[2];
	
			if (chart.Colors != null)
			{
				chart.Colors.Trace.ConvertHexToColor(out Color traceColor);
				chart.Colors.Shadow.ConvertHexToColor(out Color shadowColor);
				traceBody.SetValueWithoutNotify(traceColor);
				shadow.SetValueWithoutNotify(shadowColor);
	
				int count = Math.Min(chart.Colors.Arc.Count, chart.Colors.ArcLow.Count);
	
				for (int i = 3; i < count; i++)
				{
					chart.Colors.Arc[i].ConvertHexToColor(out Color high);
					chart.Colors.ArcLow[i].ConvertHexToColor(out Color low);
					NewArcColor(high, low);
				}
	
				if (count <= 0)
				{
					arcBlue.SetValueWithoutNotify(defaultArcColors[0], defaultArcLowColors[0]);
				}
				else
				{
					chart.Colors.Arc[0].ConvertHexToColor(out Color high0);
					chart.Colors.ArcLow[0].ConvertHexToColor(out Color low0);
					arcBlue.SetValueWithoutNotify(high0, low0);
	
					if (count > 1)
					{
						chart.Colors.Arc[1].ConvertHexToColor(out Color high1);
						chart.Colors.ArcLow[1].ConvertHexToColor(out Color low1);
						arcRed.SetValueWithoutNotify(high1, low1);
	
						if (count > 2)
						{
							chart.Colors.Arc[2].ConvertHexToColor(out Color high2);
							chart.Colors.ArcLow[2].ConvertHexToColor(out Color low2);
							arcGreen.SetValueWithoutNotify(high2, low2);
						}
						else
						{
							arcGreen.SetValueWithoutNotify(defaultArcColors[2], defaultArcLowColors[2]);
						}
					}
					else
					{
						arcRed.SetValueWithoutNotify(defaultArcColors[1], defaultArcLowColors[1]);
						arcGreen.SetValueWithoutNotify(defaultArcColors[2], defaultArcLowColors[2]);
					}
				}
	
				ApplyColorSettings();
			}
			else
			{
				arcBlue.SetValueWithoutNotify(defaultArcColors[0], defaultArcLowColors[0]);
				arcRed.SetValueWithoutNotify(defaultArcColors[1], defaultArcLowColors[1]);
				arcGreen.SetValueWithoutNotify(defaultArcColors[2], defaultArcLowColors[2]);
				traceBody.SetValueWithoutNotify(defaultTraceColor);
				shadow.SetValueWithoutNotify(defaultShadowColor);
			}
		}
	
		private new void Start()
		{
			base.Start();
	
			traceBody.OnValueChange += Schedule;
			shadow.OnValueChange += Schedule;
			shadow.OnValueChange += Schedule;
			arcRed.OnValueChange += Schedule;
			arcGreen.OnValueChange += Schedule;
			arcBlue.OnValueChange += Schedule;
	
			newArcColorButton.onClick.AddListener(OnNewArcColorButton);
			resetTraceButton.onClick.AddListener(ResetTrace);
			resetShadowButton.onClick.AddListener(ResetShadow);
		}
	
		private void OnDestroy()
		{
			traceBody.OnValueChange -= Schedule;
			shadow.OnValueChange -= Schedule;
			shadow.OnValueChange -= Schedule;
			arcRed.OnValueChange -= Schedule;
			arcGreen.OnValueChange -= Schedule;
			arcBlue.OnValueChange -= Schedule;
	
			foreach (ArcColorInputField field in arcCustom)
			{
				field.OnValueChange -= Schedule;
			}
	
			newArcColorButton.onClick.RemoveListener(OnNewArcColorButton);
			resetTraceButton.onClick.RemoveListener(ResetTrace);
			resetShadowButton.onClick.RemoveListener(ResetShadow);
		}
	
		private void Schedule(Color changedColor)
		{
			applyAfter = Time.realtimeSinceStartup + debounceSeconds;
		}
	
		private void Schedule((Color high, Color low) arcColors)
		{
			applyAfter = Time.realtimeSinceStartup + debounceSeconds;
		}
	
		private void ResetTrace()
		{
			traceBody.SetValue(Services.Gameplay.Skin.DefaultTraceColor);
		}
	
		private void ResetShadow()
		{
			shadow.SetValue(Services.Gameplay.Skin.DefaultShadowColor);
		}
	
		private void OnNewArcColorButton()
		{
			Color high = Services.Gameplay.Skin.UnknownArcColor;
			Color low = Services.Gameplay.Skin.UnknownArcLowColor;
			NewArcColor(high, low);
			ApplyColorSettings();
		}
	
		private void OnCustomFieldReset(ArcColorInputField field)
		{
			field.OnValueChange -= Schedule;
			field.OnReset -= OnCustomFieldReset;
			arcCustom.Remove(field);
			UnityEngine.Object.Destroy(field.gameObject);
			UpdateLayoutGroup();
			ApplyColorSettings();
	
			for (int i = 0; i < arcCustom.Count; i++)
			{
				arcCustom[i].Label = I18n.S("Compose.UI.Project.Label.Custom", new object[] { i + 3 });
			}
		}
	
		private void NewArcColor(Color high, Color low)
		{
			GameObject fieldObject = UnityEngine.Object.Instantiate(colorInputFieldPrefab, arcParent);
			ArcColorInputField field = fieldObject.GetComponent<ArcColorInputField>();
			field.OnValueChange += Schedule;
			field.DefaultColorHigh = Services.Gameplay.Skin.UnknownArcColor;
			field.DefaultColorLow = Services.Gameplay.Skin.UnknownArcLowColor;
			field.Label = I18n.S("Compose.UI.Project.Label.Custom", new object[] { arcCustom.Count + 3 });
			field.SetValueWithoutNotify(high, low);
			field.OnReset += OnCustomFieldReset;
			arcCustom.Add(field);
			UpdateLayoutGroup();
		}
	
		private void UpdateLayoutGroup()
		{
			layout.sizeDelta = new Vector2(layout.sizeDelta.x + 1f, layout.sizeDelta.y + 1f);
		}
	
		private void ApplyColorSettings()
		{
			Services.Gameplay.Skin.SetTraceColor(traceBody.Value);
			Services.Gameplay.Skin.SetShadowColor(shadow.Value);
	
			List<Color> arcColors = new List<Color>
			{
				arcBlue.High,
				arcRed.High,
				arcGreen.High,
			};
			List<Color> arcLowColors = new List<Color>
			{
				arcBlue.Low,
				arcRed.Low,
				arcGreen.Low,
			};
			List<string> arcHexCodes = new List<string>
			{
				arcBlue.High.ConvertToHexCode(),
				arcRed.High.ConvertToHexCode(),
				arcGreen.High.ConvertToHexCode(),
			};
			List<string> arcLowHexCodes = new List<string>
			{
				arcBlue.Low.ConvertToHexCode(),
				arcRed.Low.ConvertToHexCode(),
				arcGreen.Low.ConvertToHexCode(),
			};
	
			foreach (ArcColorInputField field in arcCustom)
			{
				arcColors.Add(field.High);
				arcLowColors.Add(field.Low);
				arcHexCodes.Add(field.High.ConvertToHexCode());
				arcLowHexCodes.Add(field.Low.ConvertToHexCode());
			}
	
			Services.Gameplay.Skin.SetTraceColor(traceBody.Value);
			Services.Gameplay.Skin.SetArcColors(arcColors, arcLowColors);
			Services.Gameplay.Skin.SetShadowColor(shadow.Value);
	
			ChartSettings chart = Target;
			if (chart.Colors == null)
			{
				chart.Colors = new ColorSettings();
			}
	
			chart.Colors.Trace = traceBody.Value.ConvertToHexCode();
			chart.Colors.Shadow = shadow.Value.ConvertToHexCode();
			chart.Colors.Arc = arcHexCodes;
			chart.Colors.ArcLow = arcLowHexCodes;
	
			Values.ProjectModified = true;
			applyAfter = float.MaxValue;
		}
	
		private void Update()
		{
			if (Time.realtimeSinceStartup >= applyAfter)
			{
				ApplyColorSettings();
				applyAfter = float.MaxValue;
			}
		}
	}
	
}