using System;
using System.Collections.Generic;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Table of timing events for the currently edited timing group, applying add/remove/edit operations through history commands and mirroring the selection on the timeline marker.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TimingTable : Table<TimingEvent>
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Button addButton;
	
		[SerializeField]
		private Button removeButton;
	
		/// <summary>Timeline marker kept in sync with the selected timing event's position.</summary>
		[SerializeField]
		private Marker marker;
	
		public override TimingEvent Selected
		{
			get
			{
				return base.Selected;
			}
			set
			{
				base.Selected = value;
				marker.gameObject.SetActive(value != null);
				removeButton.interactable = Selected == null || Selected.Timing != 0;
				if (Selected != null)
				{
					marker.SetTiming(Selected.Timing);
				}
			}
		}
	
		public void Rebuild()
		{
			ReloadGroup(Values.EditingTimingGroup.Value);
		}
	
		public void UpdateMarker()
		{
			if (Selected != null)
			{
				marker.SetTiming(Selected.Timing);
			}
		}
	
		protected override void Update()
		{
			base.Update();
		}
	
		protected override void Awake()
		{
			base.Awake();
			Values.EditingTimingGroup.OnValueChange += OnEdittingTimingGroup;
			gameplayData.OnChartFileLoad += OnChart;
			gameplayData.OnChartTimingEdit += OnChartEdit;
			addButton.onClick.AddListener(OnAddButton);
			removeButton.onClick.AddListener(OnRemoveButton);
			marker.OnEndEdit += OnMarker;
		}
	
		protected override void OnDestroy()
		{
			base.OnDestroy();
			Values.EditingTimingGroup.OnValueChange -= OnEdittingTimingGroup;
			gameplayData.OnChartFileLoad -= OnChart;
			gameplayData.OnChartTimingEdit -= OnChartEdit;
			addButton.onClick.RemoveListener(OnAddButton);
			removeButton.onClick.RemoveListener(OnRemoveButton);
			marker.OnEndEdit -= OnMarker;
		}
	
		private void OnChartEdit()
		{
			Rebuild();
			if (Selected != null)
			{
				marker.SetTiming(Selected.Timing);
			}
		}
	
		/// <summary>Inserts a new timing event one tick after the selection (or after the last event), advancing past already occupied timings.</summary>
		private void OnAddButton()
		{
			TimingEvent timingEvent;
			if (Selected != null)
			{
				int timing = Selected.Timing + 1;
				foreach (TimingEvent existingTiming in Data)
				{
					if (existingTiming.Timing == timing)
					{
						timing++;
					}
				}
				timingEvent = new TimingEvent
				{
					Timing = timing,
					Bpm = Selected.Bpm,
					Divisor = Selected.Divisor
				};
			}
			else
			{
				TimingEvent lastEvent = Data[Data.Count - 1];
				timingEvent = new TimingEvent
				{
					Timing = lastEvent.Timing + 1,
					Bpm = lastEvent.Bpm,
					Divisor = lastEvent.Divisor
				};
			}
			timingEvent.TimingGroup = Values.EditingTimingGroup.Value;
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.AddTiming"),
				new List<ArcEvent> { timingEvent },
				null,
				null));
			Selected = timingEvent;
			Rebuild();
			JumpTo(IndexOf(timingEvent));
		}
	
		private void OnRemoveButton()
		{
			if (Selected == null || Selected.Timing == 0)
			{
				return;
			}
			int index = IndexOf(Selected);
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.RemoveTiming"),
				null,
				new List<ArcEvent> { Selected },
				null));
			TimingEvent newSelected = null;
			if (Data.Count != 0)
			{
				int newIndex = index - 1;
				if (newIndex <= 0)
				{
					newIndex = 0;
				}
				newSelected = Data[newIndex];
			}
			Selected = newSelected;
			Rebuild();
			JumpTo(index - 1);
		}
	
		private void OnEdittingTimingGroup(int group)
		{
			Selected = null;
			ReloadGroup(group);
		}
	
		private void OnChart()
		{
			Selected = null;
			ReloadGroup(0);
		}
	
		private void ReloadGroup(int group)
		{
			if (Services.Gameplay != null && Services.Gameplay.Chart != null)
			{
				SetData(Services.Gameplay.Chart.GetTimingGroup(group).Timings);
			}
		}
	
		private void OnMarker(Marker marker, int timing)
		{
			if (Selected == null)
			{
				return;
			}
			TimingEvent newValues = (TimingEvent)Selected.Clone();
			newValues.Timing = timing;
			Services.History.AddCommand(new EventCommand(
				I18n.S("Compose.Notify.History.EditTiming"),
				null,
				null,
				new List<(ArcEvent, ArcEvent)> { (Selected, newValues) }));
			Rebuild();
			JumpTo(IndexOf(Selected));
		}
	
		private void OnEnable()
		{
			ReloadGroup(Values.EditingTimingGroup.Value);
			if (marker != null)
			{
				marker.gameObject.SetActive(Selected != null);
			}
		}
	
		private void OnDisable()
		{
			if (marker != null)
			{
				marker.gameObject.SetActive(value: false);
			}
		}
	}
	
}