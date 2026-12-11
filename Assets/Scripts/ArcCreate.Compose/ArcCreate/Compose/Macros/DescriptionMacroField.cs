using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Non-interactive macro dialog field that displays only its label and shrinks to the label's preferred height, used for annotation text in macro dialogs.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class DescriptionMacroField : BaseField
	{
		/// <summary>Registers the field through the base setup, then resizes the RectTransform vertically to fit the label so the description occupies no extra space.</summary>
		public override void SetupField(DialogField field, MacroRequest request)
		{
			base.SetupField(field, request);
			float preferredHeight = Label.preferredHeight;
			RectTransform component = GetComponent<RectTransform>();
			component.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, preferredHeight);
		}
	
		/// <summary>Descriptions hold no input value and therefore never block dialog submission.</summary>
		public override bool IsFieldValid()
		{
			return true;
		}
	
		/// <summary>Intentionally a no-op because a description contributes no value to the macro request result.</summary>
		public override void UpdateResult()
		{
		}
	
		/// <summary>Suppresses the base tooltip so hovering a description field shows nothing.</summary>
		public override void OnPointerEnter(PointerEventData data)
		{
		}
	
		public override void OnPointerExit(PointerEventData data)
		{
		}
	}
	
}