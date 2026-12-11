using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Dialog field that captures free-form text, validates it against the field's FieldConstraint, and publishes the accepted value into the macro request.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class TextMacroField : BaseField
	{
		/// <summary>Input field the user types the macro's text value into.</summary>
		[SerializeField]
		private TMP_InputField textField;
	
		/// <summary>Label displaying the constraint violation message when the current input is invalid.</summary>
		[SerializeField]
		private TMP_Text invalidFeedback;
	
		/// <summary>Field height used when no validation feedback needs to be shown.</summary>
		[SerializeField]
		private float baseHeight;
	
		/// <summary>Constraint taken from the dialog field, used to validate typed text and produce the feedback message.</summary>
		private FieldConstraint constraint;
	
		public override void SetupField(DialogField field, MacroRequest request)
		{
			base.SetupField(field, request);
			constraint = field.FieldConstraint;
			textField.text = field.DefaultValue?.CastToString() ?? "";
			switch (constraint.Type)
			{
			case FieldConstraint.InputType.Any:
				textField.characterValidation = TMP_InputField.CharacterValidation.None;
				break;
			case FieldConstraint.InputType.Integer:
				textField.characterValidation = TMP_InputField.CharacterValidation.Integer;
				break;
			case FieldConstraint.InputType.Float:
				textField.characterValidation = TMP_InputField.CharacterValidation.Decimal;
				break;
			}
		}
	
		/// <summary>Validates the current text, stores it in Request.Result when valid, and resizes the field to fit any error message.</summary>
		public override void UpdateResult()
		{
			string inputText = textField.text;
			(bool isValid, string feedback) = constraint.CheckValue(DynValue.NewString(inputText ?? ""));
			float extraHeight;
			if (!isValid)
			{
				invalidFeedback.enabled = true;
				invalidFeedback.text = feedback;
				extraHeight = invalidFeedback.preferredHeight;
			}
			else
			{
				invalidFeedback.enabled = false;
				invalidFeedback.text = "";
				Request.Result[Key] = DynValue.NewString(inputText);
				extraHeight = 0f;
			}
			GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, baseHeight + extraHeight);
		}
	
		public override bool IsFieldValid()
		{
			return constraint.CheckValue(DynValue.NewString(textField.text)).Item1;
		}
	}
	
}