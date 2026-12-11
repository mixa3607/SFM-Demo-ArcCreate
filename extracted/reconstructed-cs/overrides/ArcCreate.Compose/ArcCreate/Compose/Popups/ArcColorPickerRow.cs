using ArcCreate.Compose.Components;
using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Popups;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class ArcColorPickerRow : Row<ColorSetting>, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private GameObject highlight;

	[SerializeField]
	private TMP_Text label;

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

	public void OnPointerClick(PointerEventData eventData)
	{
		if (interactable)
		{
			Table.Selected = Reference;
		}
	}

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
