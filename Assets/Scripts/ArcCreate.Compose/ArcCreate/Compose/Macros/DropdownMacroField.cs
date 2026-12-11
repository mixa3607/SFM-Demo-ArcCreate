using System.Collections.Generic;
using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Macro dialog field that presents a TMP dropdown of Lua-provided options and stores the selected option text in the macro request result.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class DropdownMacroField : BaseField
	{
		/// <summary>Dropdown control populated from DialogField.DropdownOptions during SetupField.</summary>
		[SerializeField]
		private TMP_Dropdown dropdown;
	
		/// <summary>Builds the dropdown options from the field definition and selects the configured default index (0 when no default is set).</summary>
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
	
		/// <summary>Writes the currently selected option's display text to the request result under the field key.</summary>
		public override void UpdateResult()
		{
			Request.Result[Key] = DynValue.NewString(dropdown.options[dropdown.value].text);
		}
	
		/// <summary>Always returns true because a dropdown always holds a valid selection.</summary>
		public override bool IsFieldValid()
		{
			return true;
		}
	}
	
}