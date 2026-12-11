using System;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;

namespace ArcCreate
{
	/// <summary>TMP input field control that evaluates user-entered expressions, rounds them to the configured decimal precision with banker's rounding, and writes the result back to a FloatSetting.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
	[RequireComponent(typeof(TMP_InputField))]
	public class SettingsInputFieldFloat : MonoBehaviour
	{
		private TMP_InputField input;
	
		private FloatSetting setting;
	
		/// <summary>Power of ten derived from the decimal-place count; used to scale values before rounding and to rescale afterward.</summary>
		private float rounding;
	
		private TMP_InputField Input
		{
			get
			{
				if (input == null)
				{
					input = GetComponent<TMP_InputField>();
				}
				return input;
			}
		}
	
		public void Setup(FloatSetting setting, int rounding)
		{
			this.setting = setting;
			this.rounding = Mathf.Pow(10f, rounding);
			setting.OnValueChanged.AddListener(OnSettingChange);
			float value = setting.Value;
			Input.SetTextWithoutNotify(value.ToString());
		}
	
		private void Awake()
		{
			Input.onEndEdit.AddListener(OnUIChange);
		}
	
		private void OnDestroy()
		{
			Input.onEndEdit.RemoveListener(OnUIChange);
			if (setting != null)
			{
				setting.OnValueChanged.RemoveListener(OnSettingChange);
			}
		}
	
		private void OnSettingChange(float value)
		{
			Input.SetTextWithoutNotify(value.ToString());
		}
	
		/// <summary>Parses the field text (via Evaluator, falling back to float parsing), rounds the scaled value with banker's rounding, stores it in the setting, and normalizes the displayed text.</summary>
		private void OnUIChange(string value)
		{
			if (Evaluator.TryFloat(value, out var parsedValue))
			{
				float scaledValue = parsedValue * rounding;
				double intPart = Math.Truncate((double)scaledValue);
				double fraction = (double)scaledValue - intPart;
				float roundedValue;
				if (scaledValue >= 0f)
				{
					if (fraction == 0.5)
					{
						roundedValue = (float)intPart;
						if (((long)intPart & 1) != 0)
						{
							roundedValue += 1f;
						}
					}
					else
					{
						roundedValue = Mathf.Floor(scaledValue + 0.5f);
					}
				}
				else if (fraction == -0.5)
				{
					roundedValue = (float)intPart;
					if (((long)intPart & 1) != 0)
					{
						roundedValue -= 1f;
					}
				}
				else
				{
					roundedValue = Mathf.Ceil(scaledValue - 0.5f);
				}
				float finalValue = roundedValue / rounding;
				setting.Value = finalValue;
			}
			Input.SetTextWithoutNotify(setting.Value.ToString());
		}
	}
	
}