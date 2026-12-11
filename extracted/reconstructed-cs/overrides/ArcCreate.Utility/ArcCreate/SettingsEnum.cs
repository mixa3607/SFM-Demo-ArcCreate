using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class SettingsEnum : MonoBehaviour
{
	[SerializeField]
	private Button button;

	[SerializeField]
	private TMP_Text text;

	private string i18nKey;

	private IntSetting setting;

	private Array enumValues;

	public void Setup(IntSetting setting, Type enumType, string i18nKey)
	{
		enumValues = Enum.GetValues(enumType);
		this.setting = setting;
		this.i18nKey = i18nKey;
		setting.OnValueChanged.AddListener(OnSettingChange);
		int currentValue = setting.Value;
		for (int i = 0; i < enumValues.Length; i++)
		{
			object enumValue = enumValues.GetValue(i);
			if ((int)enumValue == currentValue)
			{
				text.text = I18n.S(i18nKey + "." + enumValue.ToString().ToLower());
				break;
			}
		}
	}

	private void Awake()
	{
		button.onClick.AddListener(OnUIChange);
	}

	private void OnDestroy()
	{
		button.onClick.RemoveListener(OnUIChange);
		if (setting != null)
		{
			setting.OnValueChanged.RemoveListener(OnSettingChange);
		}
	}

	private void OnSettingChange(int value)
	{
		for (int i = 0; i < enumValues.Length; i++)
		{
			object enumValue = enumValues.GetValue(i);
			if ((int)enumValue == value)
			{
				text.text = I18n.S(i18nKey + "." + enumValue.ToString().ToLower());
				break;
			}
		}
	}

	private void OnUIChange()
	{
		for (int i = 0; i < enumValues.Length; i++)
		{
			if ((int)enumValues.GetValue(i) == setting.Value)
			{
				int nextIndex = (i + 1) % enumValues.Length;
				setting.Value = (int)enumValues.GetValue(nextIndex);
				return;
			}
		}
	}
}
