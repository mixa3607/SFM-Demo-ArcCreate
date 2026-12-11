using ArcCreate.Compose.Components;
using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class NewChartDialog : Dialog
{
	[SerializeField]
	private TMP_InputField chartNameField;

	[SerializeField]
	private TMP_Dropdown chartExtension;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button closeButton;

	[SerializeField]
	private GameObject warningObject;

	[SerializeField]
	private TMP_Text warningText;

	private void OnConfirm(string name)
	{
		if (string.IsNullOrEmpty(name) || name == "remote")
		{
			warningObject.SetActive(value: true);
			warningText.text = I18n.S("Compose.Exception.InvalidChartFile");
			return;
		}

		TMP_Dropdown.OptionData option = chartExtension.options[chartExtension.value];
		string chartPath = name + option.text;
		foreach (ChartSettings chart in Services.Project.CurrentProject.Charts)
		{
			if (chart.ChartPath == chartPath)
			{
				warningObject.SetActive(value: true);
				warningText.text = I18n.S("Compose.Exception.ChartFileAlreadyExists");
				return;
			}
		}

		warningObject.SetActive(value: false);
		chartNameField.text = string.Empty;
		Close();
		Services.Project.CreateNewChart(chartPath);
	}

	private void OnConfirmButton()
	{
		OnConfirm(chartNameField.text);
	}

	private void Awake()
	{
		chartNameField.text = string.Empty;
		chartNameField.onEndEdit.AddListener(OnConfirm);
		confirmButton.onClick.AddListener(OnConfirmButton);
		closeButton.onClick.AddListener(Close);
		warningObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		chartNameField.onEndEdit.RemoveListener(OnConfirm);
		confirmButton.onClick.RemoveListener(OnConfirmButton);
		closeButton.onClick.RemoveListener(Close);
	}
}
