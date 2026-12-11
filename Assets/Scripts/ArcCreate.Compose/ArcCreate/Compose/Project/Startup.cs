using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.Data;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Startup overlay that lists recently opened projects and hides itself once a project is loaded.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class Startup : MonoBehaviour
	{
		/// <summary>PlayerPrefs key storing the JSON-serialized list of recently opened project paths.</summary>
		private const string PlayerPrefKey = "Startup.RecentProjects";
	
		/// <summary>Upper bound on how many recent project paths are kept in the history.</summary>
		private const int MaxProjectHistoryCount = 10;
	
		[SerializeField]
		private Text test;
	
		[SerializeField]
		private Button[] closeButtons;
	
		[SerializeField]
		private RecentProjectButton[] recentProjectButtons;
	
		public void Close()
		{
			base.gameObject.SetActive(value: false);
		}
	
		private void Awake()
		{
			Button[] closeButtonList = closeButtons;
			foreach (Button button in closeButtonList)
			{
				button.onClick.AddListener(Close);
			}
			Services.Project.OnProjectLoad += OnProjectLoad;
			AssignRecentProjects();
		}
	
		private void OnDestroy()
		{
			Button[] closeButtonList = closeButtons;
			foreach (Button button in closeButtonList)
			{
				button.onClick.RemoveListener(Close);
			}
			Services.Project.OnProjectLoad -= OnProjectLoad;
		}
	
		/// <summary>Promotes the newly loaded project to the front of the history and trims entries whose files no longer exist.</summary>
		private void OnProjectLoad(ProjectSettings settings)
		{
			base.gameObject.SetActive(value: false);
			string value = PlayerPrefs.GetString("Startup.RecentProjects");
			List<string> recentProjects;
			if (!string.IsNullOrEmpty(value))
			{
				recentProjects = JsonConvert.DeserializeObject<List<string>>(value);
			}
			else
			{
				recentProjects = new List<string>();
			}
			recentProjects.RemoveAll((string path) => !File.Exists(path) || path == settings.Path);
			recentProjects.Insert(0, settings.Path);
			while (recentProjects.Count > MaxProjectHistoryCount)
			{
				recentProjects.RemoveAt(recentProjects.Count - 1);
			}
			string serializedProjects = JsonConvert.SerializeObject(recentProjects);
			PlayerPrefs.SetString("Startup.RecentProjects", serializedProjects);
		}
	
		/// <summary>Binds saved history entries to the recent-project buttons and clears any surplus buttons.</summary>
		private void AssignRecentProjects()
		{
			string value = PlayerPrefs.GetString("Startup.RecentProjects");
			if (!string.IsNullOrEmpty(value))
			{
				List<string> recentProjects = JsonConvert.DeserializeObject<List<string>>(value);
				recentProjects.RemoveAll((string path) => !File.Exists(path));
				RecentProjectButton[] availableButtons = recentProjectButtons;
				int count = ((recentProjects.Count < availableButtons.Length) ? recentProjects.Count : availableButtons.Length);
				for (int i = 0; i < count; i++)
				{
					RecentProjectButton[] activeButtons = recentProjectButtons;
					activeButtons[i].SetProjectPath(recentProjects[i]);
				}
				while (count < recentProjectButtons.Length)
				{
					RecentProjectButton[] inactiveButtons = recentProjectButtons;
					inactiveButtons[count].SetProjectPath(null);
					count++;
				}
				string serializedProjects = JsonConvert.SerializeObject(recentProjects);
				PlayerPrefs.SetString("Startup.RecentProjects", serializedProjects);
				return;
			}
			RecentProjectButton[] allButtons = recentProjectButtons;
			foreach (RecentProjectButton recentProjectButton in allButtons)
			{
				recentProjectButton.SetProjectPath(null);
			}
		}
	}
	
}