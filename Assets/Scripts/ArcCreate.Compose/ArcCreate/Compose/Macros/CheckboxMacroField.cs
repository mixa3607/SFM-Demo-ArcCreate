using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Dialog field backed by a Toggle that exposes its on/off state to macro scripts as a boolean result.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class CheckboxMacroField : BaseField
	{
		[SerializeField]
		private Toggle checkbox;
	
		/// <summary>Initializes the toggle from the field's default value, falling back to Lua truthiness when the default is not a parseable bool string.</summary>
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
	
		/// <summary>Writes the toggle's current state into the macro request result under the field key.</summary>
		public override void UpdateResult()
		{
			Request.Result[Key] = DynValue.NewBoolean(checkbox.isOn);
		}
	}
	
}