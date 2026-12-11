using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>UI component that fills a chart file path from a difficulty preset dropdown or a custom text input, switching between the two via a toggle.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class ChartFilePathInputField : MonoBehaviour
	{
		[SerializeField]
		private TMP_InputField inputField;
	
		[SerializeField]
		private Toggle toggleCustom;
	
		[SerializeField]
		private TMP_Dropdown presets;
	
		/// <summary>Ordered (path prefix, localized label) pairs indexed by dropdown value; localized labels are rebuilt on locale change.</summary>
		private static readonly List<(string, TMP_Dropdown.OptionData)> Options;
	
		private void Awake()
		{
			presets.onValueChanged.AddListener(OnPresetSelect);
			toggleCustom.onValueChanged.AddListener(OnToggleCustom);
			presets.options = Options.Select(option => option.Item2).ToList();
			I18n.OnLocaleChanged += ReloadOptions;
			presets.SetValueWithoutNotify(2);
			inputField.SetTextWithoutNotify("2");
		}
	
		private void ReloadOptions()
		{
			presets.options = Options.Select(option => option.Item2).ToList();
		}
	
		private void OnDestroy()
		{
			presets.onValueChanged.RemoveListener(OnPresetSelect);
			toggleCustom.onValueChanged.RemoveListener(OnToggleCustom);
			I18n.OnLocaleChanged -= ReloadOptions;
		}
	
		/// <summary>Switches between the custom text input and the preset dropdown, copying the current preset prefix into the field when leaving custom mode.</summary>
		private void OnToggleCustom(bool isCustom)
		{
			inputField.gameObject.SetActive(isCustom);
			presets.gameObject.SetActive(!isCustom);
			if (!isCustom)
			{
				inputField.text = Options[presets.value].Item1;
			}
		}
	
		private void OnPresetSelect(int selectedIndex)
		{
			inputField.text = Options[selectedIndex].Item1;
		}
	
		static ChartFilePathInputField()
		{
			Options = new List<(string, TMP_Dropdown.OptionData)>
			{
				("0", new TMP_Dropdown.OptionData(I18n.S("Compose.UI.Project.Options.Past"))),
				("1", new TMP_Dropdown.OptionData(I18n.S("Compose.UI.Project.Options.Present"))),
				("2", new TMP_Dropdown.OptionData(I18n.S("Compose.UI.Project.Options.Future"))),
				("4", new TMP_Dropdown.OptionData(I18n.S("Compose.UI.Project.Options.Eternal"))),
				("3", new TMP_Dropdown.OptionData(I18n.S("Compose.UI.Project.Options.Beyond")))
			};
		}
	}
	
}