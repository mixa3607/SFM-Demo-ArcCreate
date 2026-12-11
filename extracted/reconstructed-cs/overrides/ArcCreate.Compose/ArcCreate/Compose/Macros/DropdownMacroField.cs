using System.Collections.Generic;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class DropdownMacroField : BaseField
{
	[SerializeField]
	private TMP_Dropdown dropdown;

	public override void SetupField(DialogField field, MacroRequest request)
	{
		base.SetupField(field, request);
		List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();
		foreach (DynValue option in field.DropdownOptions)
		{
			options.Add(new TMP_Dropdown.OptionData(option.String));
		}
		dropdown.options = options;
		double defaultIndex = ((field.DefaultValue == null) ? 0.0 : field.DefaultValue.Number);
		dropdown.value = (int)defaultIndex;
	}

	public override void UpdateResult()
	{
		Request.Result[Key] = DynValue.NewString(dropdown.options[dropdown.value].text);
	}

	public override bool IsFieldValid()
	{
		return true;
	}
}
