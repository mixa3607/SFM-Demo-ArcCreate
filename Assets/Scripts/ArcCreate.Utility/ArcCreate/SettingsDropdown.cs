using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace ArcCreate
{
	/// <summary>Binds an enum-typed IntSetting to a TMP_Dropdown, labelling each option with the I18n key "i18nKey.&lt;lowercase enum name&gt;".</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	[RequireComponent(typeof(TMP_Dropdown))]
	public class SettingsDropdown : MonoBehaviour
	{
		private TMP_Dropdown dropdown;
	
		private IntSetting setting;
	
		/// <summary>Enum values cached in declaration order; dropdown option indices index directly into this array.</summary>
		private Array enumValues;
	
		private TMP_Dropdown Dropdown => dropdown ?? (dropdown = GetComponent<TMP_Dropdown>());
	
		/// <summary>Populates the dropdown from the enum's localized names and selects the index matching the setting's current value.</summary>
		public void Setup(IntSetting setting, Type enumType, string i18nKey)
		{
			enumValues = Enum.GetValues(enumType);
			this.setting = setting;
			List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
			foreach (object value in enumValues)
			{
				string rawName = value.ToString();
				string key = i18nKey + "." + rawName.ToLower();
				options.Add(new TMP_Dropdown.OptionData(I18n.S(key)));
			}
			Dropdown.options = options;
			setting.OnValueChanged.AddListener(OnSettingChange);
			int settingValue = setting.Value;
			for (int i = 0; i < enumValues.Length; i++)
			{
				if ((int)enumValues.GetValue(i) == settingValue)
				{
					Dropdown.SetValueWithoutNotify(i);
					return;
				}
			}
		}
	
		private void Awake()
		{
			Dropdown.onValueChanged.AddListener(OnUIChange);
		}
	
		private void OnDestroy()
		{
			Dropdown.onValueChanged.RemoveListener(OnUIChange);
			if (setting != null)
			{
				setting.OnValueChanged.RemoveListener(OnSettingChange);
			}
		}
	
		/// <summary>Mirrors an external setting change into the dropdown without re-triggering its change callbacks.</summary>
		private void OnSettingChange(int value)
		{
			for (int i = 0; i < enumValues.Length; i++)
			{
				if ((int)enumValues.GetValue(i) == value)
				{
					Dropdown.SetValueWithoutNotify(i);
					return;
				}
			}
		}
	
		/// <summary>Writes the enum value at the selected dropdown index back to the setting.</summary>
		private void OnUIChange(int value)
		{
			setting.Value = (int)enumValues.GetValue(value);
		}
	}
	
}