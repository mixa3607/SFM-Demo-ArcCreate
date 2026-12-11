using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class CheckboxMacroField : BaseField
{
	[SerializeField]
	private Toggle checkbox;

	public override void SetupField(DialogField field, MacroRequest request)
	{
		base.SetupField(field, request);
		bool isOn;
		if (field.DefaultValue == null)
		{
			isOn = false;
		}
		else
		{
			string value = field.DefaultValue.String.ToLower();
			if (bool.TryParse(value, out var result))
			{
				isOn = result;
			}
			else
			{
				isOn = field.DefaultValue.CastToBool();
			}
		}
		checkbox.isOn = isOn;
	}

	public override bool IsFieldValid()
	{
		return true;
	}

	public override void UpdateResult()
	{
		Request.Result[Key] = DynValue.NewBoolean(checkbox.isOn);
	}
}
