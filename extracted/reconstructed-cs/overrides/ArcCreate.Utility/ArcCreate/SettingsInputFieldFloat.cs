using System;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 1)]
[RequireComponent(typeof(TMP_InputField))]
public class SettingsInputFieldFloat : MonoBehaviour
{
	private TMP_InputField input;

	private FloatSetting setting;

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

	private void OnUIChange(string value)
	{
		if (Evaluator.TryFloat(value, out var value2))
		{
			float num2 = value2 * rounding;
			double intPart = Math.Truncate((double)num2);
			double fraction = (double)num2 - intPart;
			float num5;
			if (num2 >= 0f)
			{
				if (fraction == 0.5)
				{
					num5 = (float)intPart;
					if (((long)intPart & 1) != 0)
					{
						num5 += 1f;
					}
				}
				else
				{
					num5 = Mathf.Floor(num2 + 0.5f);
				}
			}
			else if (fraction == -0.5)
			{
				num5 = (float)intPart;
				if (((long)intPart & 1) != 0)
				{
					num5 -= 1f;
				}
			}
			else
			{
				num5 = Mathf.Ceil(num2 - 0.5f);
			}
			float value3 = num5 / rounding;
			setting.Value = value3;
		}
		Input.SetTextWithoutNotify(setting.Value.ToString());
	}
}
