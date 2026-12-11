using ArcCreate.Compose.Components;
using ArcCreate.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Dialog that collects a chart file name and extension, then asks IProjectService to create the chart after rejecting empty, reserved ("remote"), or duplicate paths.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class NewChartDialog : Dialog
	{
		[SerializeField]
		private TMP_InputField chartNameField;
	
		/// <summary>Dropdown of chart file extensions appended to the entered name to form the chart path.</summary>
		[SerializeField]
		private TMP_Dropdown chartExtension;
	
		[SerializeField]
		private Button confirmButton;
	
		[SerializeField]
		private Button closeButton;
	
		/// <summary>Validation warning panel toggled on when the entered name is invalid or already exists.</summary>
		[SerializeField]
		private GameObject warningObject;
	
		/// <summary>Localized message shown inside the warning panel.</summary>
		[SerializeField]
		private TMP_Text warningText;
	
		/// <summary>Validates the entered name and selected extension against the current project's charts before closing and dispatching CreateNewChart.</summary>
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
	
		/// <summary>Wires input/button listeners and clears the name field when the dialog loads.</summary>
		private void Awake()
		{
			chartNameField.text = string.Empty;
			chartNameField.onEndEdit.AddListener(OnConfirm);
			confirmButton.onClick.AddListener(OnConfirmButton);
			closeButton.onClick.AddListener(Close);
			warningObject.SetActive(value: false);
		}
	
		/// <summary>Removes the listeners registered in Awake to avoid dangling callbacks.</summary>
		private void OnDestroy()
		{
			chartNameField.onEndEdit.RemoveListener(OnConfirm);
			confirmButton.onClick.RemoveListener(OnConfirmButton);
			closeButton.onClick.RemoveListener(Close);
		}
	}
	
}