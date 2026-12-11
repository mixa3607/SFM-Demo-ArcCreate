namespace ArcCreate.Compose.Macros
{
	/// <summary>Kinds of input widget a DialogField can represent; MacroDialog maps each kind to its matching field prefab.</summary>
	public enum DialogFieldType
	{
		/// <summary>Free-text input whose accepted values are validated against the field's FieldConstraint.</summary>
		TextField,
		/// <summary>Selection widget offering the field's DropdownOptions as choices.</summary>
		Dropdown,
		/// <summary>Boolean toggle field.</summary>
		Checkbox,
		/// <summary>Non-interactive label that displays explanatory text instead of collecting input.</summary>
		Description
	}
	
}