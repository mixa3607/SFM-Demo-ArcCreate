using MoonSharp.Interpreter;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class TextMacroField : BaseField
{
	[SerializeField]
	private TMP_InputField textField;

	[SerializeField]
	private TMP_Text invalidFeedback;

	[SerializeField]
	private float baseHeight;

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

	public override void UpdateResult()
	{
		string text = textField.text;
		(bool isValid, string feedback) = constraint.CheckValue(DynValue.NewString(text ?? ""));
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
			Request.Result[Key] = DynValue.NewString(text);
			extraHeight = 0f;
		}
		GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, baseHeight + extraHeight);
	}

	public override bool IsFieldValid()
	{
		return constraint.CheckValue(DynValue.NewString(textField.text)).Item1;
	}
}
