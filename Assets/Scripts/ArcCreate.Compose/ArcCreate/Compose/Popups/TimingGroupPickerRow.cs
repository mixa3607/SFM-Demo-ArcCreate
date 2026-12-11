using System;
using ArcCreate.Compose.Components;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Popups
{
	/// <summary>Selectable row in TimingGroupPicker that shows a timing group's name/number and source file, and applies and closes the picker when clicked.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TimingGroupPickerRow : Row<TimingGroup>, IPointerClickHandler, IEventSystemHandler
	{
		/// <summary>Overlay toggled on while this row is the picker's highlighted/selected entry.</summary>
		[SerializeField]
		private GameObject highlight;
	
		/// <summary>Label showing the group's custom name with its number, or "Base group" for group 0.</summary>
		[SerializeField]
		private TMP_Text nameField;
	
		/// <summary>Label showing the timing group's source file name.</summary>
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
	
		/// <summary>Selects this row's timing group in the owning picker via SetValue and closes the picker window.</summary>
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
	
		/// <summary>Clears the bound reference and hides all labels and the highlight overlay.</summary>
		public override void RemoveReference()
		{
			Reference = null;
			nameField.gameObject.SetActive(value: false);
			fileText.gameObject.SetActive(value: false);
			highlight.SetActive(value: false);
		}
	
		/// <summary>Clears the highlight when the row is made non-interactable.</summary>
		public override void SetInteractable(bool interactable)
		{
			if (!interactable)
			{
				highlight.SetActive(value: false);
			}
		}
	
		/// <summary>Binds the row to the given timing group and refreshes the name/number and file labels.</summary>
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
	
}