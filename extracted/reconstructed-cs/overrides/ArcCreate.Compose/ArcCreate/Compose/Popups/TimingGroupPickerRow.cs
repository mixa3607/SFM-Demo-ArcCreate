using System;
using ArcCreate.Compose.Components;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Popups;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class TimingGroupPickerRow : Row<TimingGroup>, IPointerClickHandler, IEventSystemHandler
{
	[SerializeField]
	private GameObject highlight;

	[SerializeField]
	private TMP_Text nameField;

	[SerializeField]
	private TMP_Text fileText;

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
		if (Reference == null)
		{
			return;
		}

		Table.Selected = Reference;
		TimingGroupPicker picker = Table as TimingGroupPicker;
		picker.SetValue(Reference);
		picker.CloseWindow();
	}

	public override void RemoveReference()
	{
		Reference = null;
		nameField.gameObject.SetActive(value: false);
		fileText.gameObject.SetActive(value: false);
		highlight.SetActive(value: false);
	}

	public override void SetInteractable(bool interactable)
	{
		if (!interactable)
		{
			highlight.SetActive(value: false);
		}
	}

	public override void SetReference(TimingGroup datum)
	{
		Reference = datum;
		nameField.gameObject.SetActive(value: true);
		fileText.gameObject.SetActive(value: true);

		TimingGroup timingGroup = Reference;
		if (timingGroup.GroupNumber != 0)
		{
			GroupProperties groupProperties = timingGroup.GroupProperties;
			if (string.IsNullOrEmpty(groupProperties.Name))
			{
				nameField.text = string.Format("Group {0}", timingGroup.GroupNumber);
			}
			else
			{
				nameField.text = string.Format("{0} ({1})", groupProperties.Name, timingGroup.GroupNumber);
			}
		}
		else
		{
			nameField.text = "Base group";
		}

		fileText.text = Reference.GroupProperties.FileName;
	}
}
