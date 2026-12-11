using System.IO;
using ArcCreate.Compose.Popups;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Entry in the startup recent-project list that opens the stored project on click and shows its path as a hint on hover.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class RecentProjectButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler
	{
		[SerializeField]
		private Button button;
	
		[SerializeField]
		private TMP_Text label;
	
		private RectTransform rect;
	
		public string ProjectPath { get; private set; }
	
		/// <summary>Assigns the project path and reparents the label to the project folder name, hiding the button when the path is null.</summary>
		public void SetProjectPath(string projectPath)
		{
			ProjectPath = projectPath;
			if (projectPath != null)
			{
				base.gameObject.SetActive(value: true);
				label.text = new DirectoryInfo(Path.GetDirectoryName(projectPath)).Name;
			}
			else
			{
				base.gameObject.SetActive(value: false);
			}
		}
	
		/// <summary>Shows the project path as an info hint anchored to this button while the pointer hovers it.</summary>
		public void OnPointerEnter(PointerEventData eventData)
		{
			Services.Popups.ShowHint(eventData.position, Severity.Info, ProjectPath, rect, eventData.enterEventCamera);
		}
	
		private string ExtractLabelFor(string projectPath)
		{
			return new DirectoryInfo(Path.GetDirectoryName(projectPath)).Name;
		}
	
		private void Awake()
		{
			button.onClick.AddListener(OpenProject);
			rect = GetComponent<RectTransform>();
		}
	
		private void OnDestroy()
		{
			button.onClick.RemoveListener(OpenProject);
		}
	
		/// <summary>Opens the project at the currently assigned path via the project service.</summary>
		private void OpenProject()
		{
			Services.Project.OpenProject(ProjectPath);
		}
	}
	
}