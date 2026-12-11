using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Events-editor table of timing groups that mutates the chart through history commands and keeps the group picker field in sync with Values.EditingTimingGroup.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EditorScope("Groups")]
	public class GroupTable : Table<TimingGroup>
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Button addButton;
	
		[SerializeField]
		private Button removeButton;
	
		[SerializeField]
		private Button selectButton;
	
		[SerializeField]
		private TimingGroupField editingTimingGroupField;
	
		public override TimingGroup Selected
		{
			get
			{
				return base.Selected;
			}
			set
			{
				base.Selected = value;
				TimingGroup selectedGroup = Selected;
				removeButton.interactable = selectedGroup != null && selectedGroup.GroupProperties.Editable;
				TimingGroup selectedGroup2 = Selected;
				selectButton.interactable = selectedGroup2 != null && selectedGroup2.GroupProperties.Editable;
			}
		}
	
		[EditorAction("ChangeGroup", false, new string[] { "<c-g>" })]
		[KeybindHint(null, Exclude = true)]
		public void OpenPicker()
		{
			editingTimingGroupField.Open(I18n.S("Compose.Dialog.GroupPicker.SelectEditingGroup"));
		}
	
		public void UpdateEditingGroupField()
		{
			editingTimingGroupField.SetValueWithoutNotify(Selected);
		}
	
		protected override void Update()
		{
			base.Update();
		}
	
		protected override void Awake()
		{
			base.Awake();
			gameplayData.OnChartEdit += OnChartEdit;
			gameplayData.OnChartFileLoad += OnChart;
			Values.EditingTimingGroup.OnValueChange += OnEdittingTimingGroup;
			addButton.onClick.AddListener(OnAddButton);
			removeButton.onClick.AddListener(OnRemoveButton);
			selectButton.onClick.AddListener(OnSelectButton);
			editingTimingGroupField.OnValueChanged += OnEditingTimingGroupField;
		}
	
		protected override void OnDestroy()
		{
			base.OnDestroy();
			gameplayData.OnChartEdit -= OnChartEdit;
			gameplayData.OnChartFileLoad -= OnChart;
			Values.EditingTimingGroup.OnValueChange -= OnEdittingTimingGroup;
			addButton.onClick.RemoveListener(OnAddButton);
			removeButton.onClick.RemoveListener(OnRemoveButton);
			selectButton.onClick.RemoveListener(OnSelectButton);
			editingTimingGroupField.OnValueChanged -= OnEditingTimingGroupField;
		}
	
		private void OnEditingTimingGroupField(TimingGroup group)
		{
			Values.EditingTimingGroup.Value = group.GroupNumber;
		}
	
		private void OnEdittingTimingGroup(int group)
		{
			Selected = Services.Gameplay.Chart.GetTimingGroup(group);
			UpdateTable(Services.Gameplay.Chart.TimingGroups);
			editingTimingGroupField.SetValueWithoutNotify(Selected);
		}
	
		private void OnAddButton()
		{
			List<TimingGroup> timingGroups = Services.Gameplay.Chart.TimingGroups;
			int groupNumber = timingGroups.Count;
			TimingGroup timingGroup = new TimingGroup(timingGroups.Count);
			timingGroup.Load();
			Dictionary<string, object> formatArgs = new Dictionary<string, object>();
			formatArgs.Add("Number", groupNumber);
			string name = I18n.S("Compose.Notify.GroupTable.AddGroup", formatArgs);
			AddTimingGroupCommand command = new AddTimingGroupCommand(name, timingGroup);
			Services.History.AddCommand(command);
			Values.EditingTimingGroup.Value = groupNumber;
			JumpTo(Data.Count);
			Values.ProjectModified = true;
			Values.OnEditAction?.Invoke();
		}
	
		/// <summary>Removes the selected group together with all camera and scenecontrol events that reference its group number, as one combined history command.</summary>
		private void OnRemoveButton()
		{
			TimingGroup selectedGroup = Selected;
			if (selectedGroup == null)
			{
				return;
			}
			int index = IndexOf(selectedGroup);
			int groupNumber = Selected.GroupNumber;
			List<ArcEvent> events = new List<ArcEvent>();
			events.AddRange(Services.Gameplay.Chart.GetAll<CameraEvent>().Where(cameraEvent => cameraEvent.TimingGroup == groupNumber));
			events.AddRange(Services.Gameplay.Chart.GetAll<ScenecontrolEvent>().Where(sceneControlEvent => sceneControlEvent.TimingGroup == groupNumber));
			RemoveTimingGroupCommand removeTimingGroupCommand = new RemoveTimingGroupCommand("", Selected);
			EventCommand eventCommand = new EventCommand("", null, events);
			Dictionary<string, object> formatArgs = new Dictionary<string, object>();
			formatArgs.Add("Number", groupNumber);
			string name = I18n.S("Compose.Notify.GroupTable.RemoveGroup", formatArgs);
			CombinedCommand command = new CombinedCommand(name, removeTimingGroupCommand, eventCommand);
			Services.History.AddCommand(command);
			int editingGroupNumber = Selected.GroupNumber;
			int lastGroupNumber = Services.Gameplay.Chart.TimingGroups.Count - 1;
			if (editingGroupNumber >= lastGroupNumber)
			{
				editingGroupNumber = lastGroupNumber;
			}
			Values.EditingTimingGroup.Value = editingGroupNumber;
			JumpTo(index - 1);
			Values.ProjectModified = true;
			Values.OnEditAction?.Invoke();
		}
	
		private void OnSelectButton()
		{
			if (Selected != null)
			{
				IEnumerable<Note> selection = Selected.GetEventType<Tap>().Cast<Note>()
					.Concat(Selected.GetEventType<Hold>().Cast<Note>())
					.Concat(Selected.GetEventType<Arc>().Cast<Note>())
					.Concat(Selected.GetEventType<ArcTap>().Cast<Note>());
				Services.Selection.SetSelection(selection);
			}
		}
	
		private void OnChart()
		{
			UpdateTable(Services.Gameplay.Chart.TimingGroups);
			Selected = Services.Gameplay.Chart.TimingGroups.FirstOrDefault();
			Values.EditingTimingGroup.Value = 0;
		}
	
		private void OnChartEdit()
		{
			RebuildRows();
		}
	
		private void UpdateTable(List<TimingGroup> groups)
		{
			SetData(groups);
			removeButton.interactable = groups.Count > 1 && Selected != null && Selected.GroupNumber > 0;
		}
	}
	
}