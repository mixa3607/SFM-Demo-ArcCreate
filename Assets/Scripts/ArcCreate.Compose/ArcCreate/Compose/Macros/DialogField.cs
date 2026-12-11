using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Fluent Lua-facing definition of one macro dialog field, rendered by MacroDialog and read back through Key.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[EmmyDoc("Description for constructing a dialog field.")]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class DialogField
	{
		/// <summary>Identifier the macro uses to read this field's result from the completed request.</summary>
		public string Key { get; private set; }
	
		public string Label { get; private set; }
	
		public string Tooltip { get; private set; }
	
		public string Hint { get; private set; }
	
		/// <summary>Choices shown when FieldType is Dropdown, populated by DropdownMenu.</summary>
		public DynValue[] DropdownOptions { get; private set; }
	
		/// <summary>Value pre-filled into the control when the dialog opens.</summary>
		public DynValue DefaultValue { get; private set; }
	
		/// <summary>Validation applied to text input, defaulting to an unconstrained Any constraint.</summary>
		public FieldConstraint FieldConstraint { get; private set; }
	
		public DialogFieldType FieldType { get; private set; }
	
		[EmmyDoc("Create a new dialog field. The provided key is used for accessing this field's result value.")]
		public static DialogField Create(string key)
		{
			DialogField dialogField = new DialogField();
			dialogField.Key = key;
			dialogField.Label = "New Field";
			dialogField.Tooltip = "";
			dialogField.Hint = "";
			dialogField.FieldType = DialogFieldType.TextField;
			dialogField.FieldConstraint = FieldConstraint.Create().Any();
			return dialogField;
		}
	
		[EmmyDoc("Set the field's label.")]
		public DialogField SetLabel(string label)
		{
			Label = label;
			return this;
		}
	
		[EmmyDoc("Set the field's tooltip, which is shown when user hovers over the field.")]
		public DialogField SetTooltip(string tooltip)
		{
			Tooltip = tooltip;
			return this;
		}
	
		[EmmyDoc("Set the field's hint, which is shown when the field is empty.")]
		public DialogField SetHint(string hint)
		{
			Hint = hint;
			return this;
		}
	
		[EmmyDoc("Set the field's default value.")]
		public DialogField DefaultTo(DynValue value)
		{
			DefaultValue = value;
			return this;
		}
	
		[EmmyDoc("Change the field type to a text input field. Only accepts text input that fits the provided constraint.")]
		public DialogField TextField(FieldConstraint constraint)
		{
			FieldType = DialogFieldType.TextField;
			FieldConstraint = constraint ?? FieldConstraint.Create().Any();
			return this;
		}
	
		[EmmyDoc("Change the field type to a dropdown field.")]
		public DialogField DropdownMenu(params DynValue[] options)
		{
			FieldType = DialogFieldType.Dropdown;
			DropdownOptions = options;
			return this;
		}
	
		[EmmyDoc("Change the field type to a checkbox field.")]
		public DialogField Checkbox()
		{
			FieldType = DialogFieldType.Checkbox;
			return this;
		}
	
		[EmmyDoc("Change the field type to a description field.")]
		public DialogField Description(string description = null)
		{
			FieldType = DialogFieldType.Description;
			if (description != null)
			{
				Label = description;
			}
			return this;
		}
	}
	
}