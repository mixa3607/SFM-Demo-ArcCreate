using ArcCreate.Compose.Components;
using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Table row in the color picker that displays a preset or custom color gradient and selects it in the owning Table when clicked.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class ArcColorPickerRow : Row<ColorSetting>, IPointerClickHandler, IEventSystemHandler
	{
		/// <summary>GameObject toggled to show the row's current highlighted/selected state.</summary>
		[SerializeField]
		private GameObject highlight;
	
		/// <summary>Localized label showing the preset color name or, for custom colors, the color id.</summary>
		[SerializeField]
		private TMP_Text label;
	
		/// <summary>Gradient rendered with the color's high and low colors as a preview swatch.</summary>
		[SerializeField]
		private UIGradient gradient;
	
		private bool interactable;
	
		public override bool Highlighted
		{
			get
			{
				return highlight.activeSelf;
			}
			set
			{
				highlight.SetActive(value);
			}
		}
	
		/// <summary>Selects this row's reference in the owning Table when clicked, provided the row is interactable.</summary>
		public void OnPointerClick(PointerEventData eventData)
		{
			if (interactable)
			{
				Table.Selected = Reference;
			}
		}
	
		/// <summary>Clears the reference to an invalid id and hides the label, gradient, and highlight widgets.</summary>
		public override void RemoveReference()
		{
			Reference = new ColorSetting
			{
				Id = int.MinValue
			};
			label.gameObject.SetActive(value: false);
			gradient.gameObject.SetActive(value: false);
			highlight.SetActive(value: false);
		}
	
		public override void SetInteractable(bool interactable)
		{
			this.interactable = interactable;
			label.gameObject.SetActive(interactable);
			gradient.gameObject.SetActive(interactable);
			highlight.SetActive(interactable);
		}
	
		/// <summary>Binds the row to a color setting, updating the gradient preview and resolving the preset label from translation keys.</summary>
		public override void SetReference(ColorSetting datum)
		{
			Reference = datum;
			_ = Services.Project.CurrentChart;
			gradient.m_color1 = datum.High;
			gradient.m_color2 = datum.Low;
			string key;
			switch (datum.Id)
			{
			case 0:
				key = "Compose.UI.Project.Label.Blue";
				break;
			case 1:
				key = "Compose.UI.Project.Label.Red";
				break;
			case 2:
				key = "Compose.UI.Project.Label.Green";
				break;
			default:
				label.text = I18n.S("Compose.UI.Project.Label.Custom", new object[1] { datum.Id });
				return;
			}
			label.text = I18n.S(key);
		}
	}
	
}