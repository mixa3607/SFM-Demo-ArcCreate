using System;
using ArcCreate.Compose.Popups;
using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class ChartPickerRow : MonoBehaviour
{
	[SerializeField]
	private Button mainButton;

	[SerializeField]
	private Button removeButton;

	[SerializeField]
	private GameObject currentlyActiveIndicator;

	[SerializeField]
	private TMP_Text label;

	private ChartSettings chart;

	public void SetChart(ChartSettings chart)
	{
		this.chart = chart;
		label.text = chart.ChartPath;
	}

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

	private void OnChartLoad(ChartSettings chart)
	{
		bool isCurrent = this.chart == chart;
		removeButton.gameObject.SetActive(!isCurrent);
		currentlyActiveIndicator.SetActive(isCurrent);
	}
}
