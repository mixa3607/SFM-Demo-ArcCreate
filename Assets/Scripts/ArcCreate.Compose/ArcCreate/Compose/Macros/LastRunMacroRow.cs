using ArcCreate.Compose.Components;
using Google.MaterialDesign.Icons;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Row widget representing a recently-run macro in the macro panel; clicking it re-invokes that macro through Services.Macros.RunMacro.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class LastRunMacroRow : Row<MacroDefinition>
	{
		[SerializeField]
		private MaterialIcon icon;
	
		[SerializeField]
		private TMP_Text text;
	
		[SerializeField]
		private Button button;
	
		/// <summary>Layout rect of the label, whose left offset is shifted to leave room for the icon when one is shown.</summary>
		[SerializeField]
		private RectTransform textRect;
	
		/// <summary>Left offsetMin applied to textRect when the macro has an icon so the label clears the icon.</summary>
		[SerializeField]
		private float offsetMinWithIcon;
	
		/// <summary>Left offsetMin applied to textRect when no icon is displayed, letting the label use the full row width.</summary>
		[SerializeField]
		private float offsetMinWithoutIcon;
	
		/// <summary>Id of the macro bound to this row, passed to Services.Macros.RunMacro on click.</summary>
		private string macroId;
	
		public override bool Highlighted { get; set; }
	
		public override void RemoveReference()
		{
			macroId = null;
			text.text = string.Empty;
			icon.gameObject.SetActive(value: false);
		}
	
		public override void SetInteractable(bool interactable)
		{
			button.interactable = interactable;
		}
	
		public override void SetReference(MacroDefinition datum)
		{
			macroId = datum.Id;
			text.text = datum.Name;
			if (datum.Icon == null)
			{
				icon.gameObject.SetActive(value: false);
				Vector2 offsetMin = textRect.offsetMin;
				offsetMin.x = offsetMinWithoutIcon;
				textRect.offsetMin = offsetMin;
			}
			else
			{
				icon.iconUnicode = datum.Icon;
				icon.gameObject.SetActive(value: true);
				Vector2 offsetMin = textRect.offsetMin;
				offsetMin.x = offsetMinWithIcon;
				textRect.offsetMin = offsetMin;
			}
		}
	
		private void Awake()
		{
			button.onClick.AddListener(OnClick);
		}
	
		private void OnDestroy()
		{
			button.onClick.RemoveListener(OnClick);
		}
	
		private void OnClick()
		{
			Services.Macros.RunMacro(macroId);
		}
	}
	
}