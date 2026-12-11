using System;
using ArcCreate.Compose.Popups;
using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Single row in the chart picker list that opens or removes one ChartSettings and highlights it when it is the currently loaded chart.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class ChartPickerRow : MonoBehaviour
	{
		/// <summary>Clicking this row opens the represented chart via IProjectService.OpenChart.</summary>
		[SerializeField]
		private Button mainButton;
	
		/// <summary>Shows a confirmation dialog before removing the represented chart; hidden while the chart is active.</summary>
		[SerializeField]
		private Button removeButton;
	
		/// <summary>Visual marker toggled on only for the row matching IProjectService.CurrentChart.</summary>
		[SerializeField]
		private GameObject currentlyActiveIndicator;
	
		/// <summary>Displays the ChartSettings.ChartPath of the represented chart.</summary>
		[SerializeField]
		private TMP_Text label;
	
		/// <summary>ChartSettings this row represents; may be removed from the project by the remove button.</summary>
		private ChartSettings chart;
	
		public void SetChart(ChartSettings chart)
		{
			this.chart = chart;
			label.text = chart.ChartPath;
		}
	
		/// <summary>Updates the active indicator and hides the remove button so the open chart cannot be deleted from its own row.</summary>
		public void SetCurrentlyActive(bool isCurrent)
		{
			removeButton.gameObject.SetActive(!isCurrent);
			currentlyActiveIndicator.SetActive(isCurrent);
		}
	
		private void Awake()
		{
			mainButton.onClick.AddListener(Select);
			removeButton.onClick.AddListener(Remove);
			Services.Project.OnChartLoad += OnChartLoad;
		}
	
		private void OnDestroy()
		{
			mainButton.onClick.RemoveListener(Select);
			removeButton.onClick.RemoveListener(Remove);
			Services.Project.OnChartLoad -= OnChartLoad;
		}
	
		private void Remove()
		{
			ButtonSetting[] buttonSettings = new ButtonSetting[2]
			{
				new ButtonSetting
				{
					Text = I18n.S("Compose.Dialog.RemoveChart.Yes"),
					Callback = OnRemoveConfirm,
					ButtonColor = ButtonColor.Danger
				},
				new ButtonSetting
				{
					Text = I18n.S("Compose.Dialog.RemoveChart.No"),
					ButtonColor = ButtonColor.Default
				}
			};
			Services.Popups.CreateTextDialog(I18n.S("Compose.Dialog.RemoveChart.Title"), I18n.S("Compose.Dialog.RemoveChart.Content"), buttonSettings);
		}
	
		private void OnRemoveConfirm()
		{
			Services.Project.RemoveChart(chart);
		}
	
		private void Select()
		{
			Services.Project.OpenChart(chart);
		}
	
		/// <summary>Keeps the active-row visuals in sync when any chart is opened through IProjectService.OnChartLoad.</summary>
		private void OnChartLoad(ChartSettings chart)
		{
			bool isCurrent = this.chart == chart;
			removeButton.gameObject.SetActive(!isCurrent);
			currentlyActiveIndicator.SetActive(isCurrent);
		}
	}
	
}