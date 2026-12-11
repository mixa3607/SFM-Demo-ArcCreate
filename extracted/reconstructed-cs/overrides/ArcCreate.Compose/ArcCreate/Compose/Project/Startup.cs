using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.Data;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class Startup : MonoBehaviour
{
	private const string PlayerPrefKey = "Startup.RecentProjects";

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
		Button[] array = closeButtons;
		foreach (Button button in array)
		{
			button.onClick.AddListener(Close);
		}
		Services.Project.OnProjectLoad += OnProjectLoad;
		AssignRecentProjects();
	}

	private void OnDestroy()
	{
		Button[] array = closeButtons;
		foreach (Button button in array)
		{
			button.onClick.RemoveListener(Close);
		}
		Services.Project.OnProjectLoad -= OnProjectLoad;
	}

	private void OnProjectLoad(ProjectSettings settings)
	{
		base.gameObject.SetActive(value: false);
		string value = PlayerPrefs.GetString("Startup.RecentProjects");
		List<string> list;
		if (!string.IsNullOrEmpty(value))
		{
			list = JsonConvert.DeserializeObject<List<string>>(value);
		}
		else
		{
			list = new List<string>();
		}
		list.RemoveAll((string path) => !File.Exists(path) || path == settings.Path);
		list.Insert(0, settings.Path);
		while (list.Count > MaxProjectHistoryCount)
		{
			list.RemoveAt(list.Count - 1);
		}
		string value2 = JsonConvert.SerializeObject(list);
		PlayerPrefs.SetString("Startup.RecentProjects", value2);
	}

	private void AssignRecentProjects()
	{
		string value = PlayerPrefs.GetString("Startup.RecentProjects");
		if (!string.IsNullOrEmpty(value))
		{
			List<string> list = JsonConvert.DeserializeObject<List<string>>(value);
			list.RemoveAll((string path) => !File.Exists(path));
			RecentProjectButton[] array = recentProjectButtons;
			int count = ((list.Count < array.Length) ? list.Count : array.Length);
			for (int i = 0; i < count; i++)
			{
				RecentProjectButton[] array2 = recentProjectButtons;
				array2[i].SetProjectPath(list[i]);
			}
			while (count < recentProjectButtons.Length)
			{
				RecentProjectButton[] array3 = recentProjectButtons;
				array3[count].SetProjectPath(null);
				count++;
			}
			string value2 = JsonConvert.SerializeObject(list);
			PlayerPrefs.SetString("Startup.RecentProjects", value2);
			return;
		}
		RecentProjectButton[] array4 = recentProjectButtons;
		foreach (RecentProjectButton recentProjectButton in array4)
		{
			recentProjectButton.SetProjectPath(null);
		}
	}
}
