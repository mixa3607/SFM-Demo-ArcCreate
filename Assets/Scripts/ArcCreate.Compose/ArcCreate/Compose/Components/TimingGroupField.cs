using System;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay.Chart;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components
{
	/// <summary>Inspector field that displays the current timing group, opens a TimingGroupPicker, and broadcasts selection changes via OnValueChanged.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TimingGroupField : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
	{
		[SerializeField]
		private TMP_Text text;
	
		private TimingGroupPicker window;
	
		private TimingGroup value;
	
		public TimingGroup Value => value;
	
		public event Action<TimingGroup> OnValueChanged;
	
		public void Open(string title)
		{
			OpenWindow(Input.mousePosition, title);
		}
	
		public void SetValueWithoutNotify(TimingGroup tg)
		{
			value = tg;
			SetPreview(tg);
		}
	
		public void SetValue(TimingGroup tg)
		{
			value = tg;
			SetPreview(tg);
			OnValueChanged?.Invoke(tg);
		}
	
		public void OnPointerDown(PointerEventData eventData)
		{
			OpenWindow(eventData.position, string.Empty);
		}
	
		private void OpenWindow(Vector2 position, string title)
		{
			if (Services.Gameplay != null && Services.Gameplay.IsLoaded)
			{
				int? defaultTimingGroup = value?.GroupNumber;
				window = Services.Popups.OpenTimingGroupPicker(position, defaultTimingGroup, title, this);
				window.OnEndEdit = OnWindow;
			}
		}
	
		/// <summary>Callback wired to the picker's OnEndEdit that commits the chosen group and notifies listeners.</summary>
		private void OnWindow(TimingGroup selectedGroup)
		{
			value = selectedGroup;
			SetPreview(selectedGroup);
			OnValueChanged?.Invoke(selectedGroup);
		}
	
		/// <summary>Updates the label with the group name/number and syncs the open picker owned by this field without raising change events.</summary>
		private void SetPreview(TimingGroup group)
		{
			if (group != null)
			{
				if (group.GroupNumber != 0)
				{
					if (string.IsNullOrEmpty(group.GroupProperties.Name))
					{
						text.text = string.Format("Group {0}", group.GroupNumber);
					}
					else
					{
						text.text = string.Format("{0} ({1})", group.GroupProperties.Name, group.GroupNumber);
					}
				}
				else
				{
					text.text = "Base group";
				}
				if (window != null && window.Owner == this)
				{
					window.SetValueWithoutNotify(value);
				}
			}
			else
			{
				text.text = string.Empty;
			}
		}
	}
	
}