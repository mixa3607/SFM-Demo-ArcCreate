using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class DescriptionMacroField : BaseField
{
	public override void SetupField(DialogField field, MacroRequest request)
	{
		base.SetupField(field, request);
		float preferredHeight = Label.preferredHeight;
		RectTransform component = GetComponent<RectTransform>();
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
	}

	public override bool IsFieldValid()
	{
		return true;
	}

	public override void UpdateResult()
	{
	}

	public override void OnPointerEnter(PointerEventData data)
	{
	}

	public override void OnPointerExit(PointerEventData data)
	{
	}
}
