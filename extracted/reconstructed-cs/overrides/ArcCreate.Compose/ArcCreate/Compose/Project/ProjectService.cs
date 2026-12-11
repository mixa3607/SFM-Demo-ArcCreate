using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.ChartFormat;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Utility;
using ArcCreate.Utility.Extension;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
[EditorScope("Project")]
public class ProjectService : MonoBehaviour, IProjectService
{
	[SerializeField]
	private GameplayData gameplayData;

	[SerializeField]
	private Button newProjectButton;

	[SerializeField]
	private Button openProjectButton;

	[SerializeField]
	private Button saveProjectButton;

	[SerializeField]
	private Button openFolderButton;

	[SerializeField]
	private CanvasGroup toggleInteractiveCanvas;

	[SerializeField]
	private GameObject noProjectLoadedHint;

	[SerializeField]
	private ChartPicker chartPicker;

	[SerializeField]
	private TMP_Text currentChartPath;

	[SerializeField]
	private NewProjectDialog newProjectDialog;

	[SerializeField]
	private NewChartDialog newChartDialog;

	[SerializeField]
	private RawEditor rawEditor;

	[SerializeField]
	private List<Color> defaultDifficultyColors;

	[SerializeField]
	private List<string> defaultDifficultyNames;

	private AutosaveHelper autosaveHelper;

	public ProjectSettings CurrentProject { get; private set; }

	public ChartSettings CurrentChart { get; private set; }

	public List<Color> DefaultDifficultyColors => defaultDifficultyColors;

	public event Action<ChartSettings> OnChartLoad;

	public event Action<ProjectSettings> OnProjectLoad;

	public void CreateNewProject(NewProjectInfo info)
	{
		string text = info.ProjectFile.FullPath;
		if (!text.EndsWith(".arcproj"))
		{
			text += ".arcproj";
		}
		string directoryName = Path.GetDirectoryName(text);
		if (!Directory.Exists(directoryName))
		{
			Directory.CreateDirectory(directoryName);
		}
		if (info.AudioPath.ShouldCopy)
		{
			if (!File.Exists(info.AudioPath.OriginalPath))
			{
				throw new ComposeException(I18n.S("Compose.Exception.FileDoesNotExist", new Dictionary<string, object>
				{
					{ "Path", info.AudioPath.OriginalPath }
				}));
			}
			info.AudioPath.RenameUntilNoOverwrite();
			File.Copy(info.AudioPath.OriginalPath, info.AudioPath.FullPath);
		}
		else if (!File.Exists(info.AudioPath.FullPath))
		{
			throw new ComposeException(I18n.S("Compose.Exception.FileDoesNotExist", new Dictionary<string, object>
			{
				{ "Path", info.AudioPath.FullPath }
			}));
		}
		if (info.BackgroundPath != null && info.BackgroundPath.ShouldCopy)
		{
			info.BackgroundPath.RenameUntilNoOverwrite();
			File.Copy(info.BackgroundPath.OriginalPath, info.BackgroundPath.FullPath);
		}
		if (info.JacketPath != null && info.JacketPath.ShouldCopy)
		{
			info.JacketPath.RenameUntilNoOverwrite();
			File.Copy(info.JacketPath.OriginalPath, info.JacketPath.FullPath);
		}
		ChartSettings chartSettings = new ChartSettings
		{
			ChartPath = info.StartingChartPath,
			BaseBpm = info.BaseBPM,
			AudioPath = info.AudioPath.ShortenedPath,
			JacketPath = info.JacketPath?.ShortenedPath,
			BackgroundPath = info.BackgroundPath?.ShortenedPath
		};
		ProjectSettings projectSettings = new ProjectSettings
		{
			LastOpenedChartPath = info.StartingChartPath,
			Path = text,
			Charts = new List<ChartSettings> { chartSettings }
		};
		AutofillChart(chartSettings);
		SerializeProject(projectSettings);
		OpenProject(projectSettings.Path);
		Debug.Log(I18n.S("Compose.Notify.Project.NewProject", new Dictionary<string, object>
		{
			{ "Path", projectSettings.Path }
		}));
	}

	public void CreateNewChart(string chartFilePath)
	{
		ChartSettings chartSettings = CurrentChart.Clone();
		chartSettings.ChartPath = chartFilePath;
		AutofillChart(chartSettings);
		CurrentProject.Charts.Add(chartSettings);
		CurrentProject.Charts.Sort((ChartSettings a, ChartSettings b) => a.ChartPath.CompareTo(b.ChartPath));
		CurrentChart = chartSettings;
		CurrentProject.LastOpenedChartPath = chartSettings.ChartPath;
		chartPicker.SetOptions(CurrentProject.Charts, CurrentChart);
		currentChartPath.text = CurrentChart.ChartPath;
		LoadChart(CurrentChart);
		Debug.Log(I18n.S("Compose.Notify.Project.CreateChart", new Dictionary<string, object>
		{
			{ "Path", chartFilePath }
		}));
	}

	public void OpenChart(ChartSettings chart)
	{
		CurrentChart = chart;
		CurrentProject.LastOpenedChartPath = chart.ChartPath;
		currentChartPath.text = CurrentChart.ChartPath;
		LoadChart(CurrentChart);
		Services.Gameplay.Audio.AudioTiming = chart.LastWorkingTiming;
	}

	public void RemoveChart(ChartSettings chart)
	{
		if (chart != CurrentChart)
		{
			CurrentProject.Charts.Remove(chart);
			chartPicker.SetOptions(CurrentProject.Charts, CurrentChart);
			Debug.Log(I18n.S("Compose.Notify.Project.RemoveChart", new Dictionary<string, object>
			{
				{ "Path", chart.ChartPath }
			}));
		}
	}

	[EditorAction("New", false, new string[] { "<c-n>" })]
	[KeybindHint(null, Exclude = true)]
	public void StartCreatingNewProject()
	{
		OpenUnsavedChangesDialog(newProjectDialog.Open);
	}

	[EditorAction("Open", false, new string[] { "<c-o>" })]
	[KeybindHint(null, Exclude = true)]
	public void StartOpeningProject()
	{
		OpenUnsavedChangesDialog(OnOpenConfirmed);
	}

	[EditorAction("Save", false, new string[] { "<c-s>" })]
	[KeybindHint(null, Exclude = true)]
	[RequireGameplayLoaded]
	public void SaveProject()
	{
		if (CurrentProject != null)
		{
			CurrentChart.LastWorkingTiming = Services.Gameplay.Audio.AudioTiming;
			SerializeChart(CurrentProject);
			SerializeProject(CurrentProject);
		}
	}

	[EditorAction("Reload", false, new string[] { "<c-s-r>" })]
	[KeybindHint(null, Exclude = true)]
	[RequireGameplayLoaded]
	public void ReloadChart()
	{
		if (CurrentProject != null)
		{
			int audioTiming = Services.Gameplay.Audio.AudioTiming;
			SaveProject();
			LoadChart(CurrentChart);
			Services.Gameplay.Audio.AudioTiming = audioTiming;
		}
	}

	public void OpenProject(string path)
	{
		ProjectSettings projectSettings = DeserializeProject(path);
		projectSettings.Path = path;
		CurrentProject = projectSettings;
		if (projectSettings.Charts.Count == 0)
		{
			throw new ComposeException(I18n.S("Compose.Exception.NoChartIncluded"));
		}
		CurrentChart = projectSettings.Charts[0];
		foreach (ChartSettings item in projectSettings.Charts)
		{
			if (item.ChartPath == projectSettings.LastOpenedChartPath)
			{
				CurrentChart = item;
			}
		}
		chartPicker.SetOptions(CurrentProject.Charts, CurrentChart);
		toggleInteractiveCanvas.interactable = true;
		noProjectLoadedHint.SetActive(value: false);
		currentChartPath.text = CurrentChart.ChartPath;
		LoadChart(CurrentChart);
		OnProjectLoad?.Invoke(CurrentProject);
		PlayerPrefs.SetString("LastProjectPath", path);
		Debug.Log(I18n.S("Compose.Notify.Project.OpenProject", new Dictionary<string, object>
		{
			{ "Path", path }
		}));
	}

	private void OnOpenConfirmed()
	{
		string text = PlayerPrefs.GetString("LastProjectPath", "");
		string[] array = new string[1] { "arcproj" };
		if (!Settings.UseNativeFileBrowser.Value)
		{
			FileBrowser.Filter filter = new FileBrowser.Filter("ArcCreate Project", array);
			FileBrowser.SetFilters(showAllFilesFilter: false, array);
			FileBrowser.OnSuccess onSuccess = (string[] paths) =>
			{
				if (paths.Length >= 1)
				{
					string path = paths[0];
					if (!string.IsNullOrEmpty(path))
					{
						OpenProject(path);
					}
				}
			};
			FileBrowser.OnCancel onCancel = () =>
			{
			};
			FileBrowser.ShowLoadDialog(onSuccess, onCancel, FileBrowser.PickMode.Files, allowMultiSelection: false, text, null, "Open ArcCreate Project", "Select");
		}
		else
		{
			string text2 = Shell.OpenFileDialog("ArcCreate Project", array, "Open ArcCreate Project", text);
			if (!string.IsNullOrEmpty(text2))
			{
				OpenProject(text2);
			}
		}
	}

	private void OpenProjectFolder()
	{
		if (CurrentProject != null)
		{
			Shell.OpenExplorer(Path.GetDirectoryName(CurrentProject.Path));
		}
	}

	private void Awake()
	{
		newProjectButton.onClick.AddListener(StartCreatingNewProject);
		openProjectButton.onClick.AddListener(StartOpeningProject);
		saveProjectButton.onClick.AddListener(SaveProject);
		openFolderButton.onClick.AddListener(OpenProjectFolder);
		toggleInteractiveCanvas.interactable = false;
		noProjectLoadedHint.SetActive(value: true);
		Settings.AutosaveInterval.OnValueChanged.AddListener(OnAutosaveIntervalChange);
		Settings.ShouldAutosave.OnValueChanged.AddListener(OnShouldAutosaveChange);
	}

	private void OnDestroy()
	{
		newProjectButton.onClick.RemoveListener(StartCreatingNewProject);
		openProjectButton.onClick.RemoveListener(StartOpeningProject);
		saveProjectButton.onClick.RemoveListener(SaveProject);
		openFolderButton.onClick.RemoveListener(OpenProjectFolder);
		Settings.AutosaveInterval.OnValueChanged.RemoveListener(OnAutosaveIntervalChange);
		Settings.ShouldAutosave.OnValueChanged.RemoveListener(OnShouldAutosaveChange);
	}

	private void OnShouldAutosaveChange(bool arg0)
	{
		int value = Settings.AutosaveInterval.Value;
		autosaveHelper?.Dispose();
		autosaveHelper = null;
		if (Settings.ShouldAutosave.Value)
		{
			autosaveHelper = new AutosaveHelper(this, value);
		}
	}

	private void OnAutosaveIntervalChange(int value)
	{
		autosaveHelper?.Dispose();
		autosaveHelper = null;
		if (Settings.ShouldAutosave.Value)
		{
			autosaveHelper = new AutosaveHelper(this, value);
		}
	}

	private void SerializeProject(ProjectSettings projectSettings)
	{
		ISerializer serializer = new SerializerBuilder().WithNamingConvention(new CamelCaseNamingConvention()).Build();
		string contents = serializer.Serialize(projectSettings);
		File.WriteAllText(projectSettings.Path, contents);
		Values.ProjectModified = false;
		Debug.Log(I18n.S("Compose.Notify.Project.SaveProject", new Dictionary<string, object>
		{
			{ "Path", projectSettings.Path }
		}));
	}

	private ProjectSettings DeserializeProject(string path)
	{
		string text = File.ReadAllText(path);
		try
		{
			IDeserializer deserializer = new DeserializerBuilder().WithNamingConvention(new CamelCaseNamingConvention()).IgnoreUnmatchedProperties().Build();
			return deserializer.Deserialize<ProjectSettings>(text);
		}
		catch (Exception ex)
		{
			throw new ComposeException(I18n.S("Compose.Exception.LoadProject", new Dictionary<string, object>
			{
				{ "Path", path },
				{ "Error", ex.Message }
			}));
		}
	}

	private void AutofillChart(ChartSettings chart)
	{
		chart.Title = (string.IsNullOrEmpty(chart.Title) ? "Untitled" : chart.Title);
		chart.Composer = (string.IsNullOrEmpty(chart.Composer) ? "N/A" : chart.Composer);
		string chartPath = chart.ChartPath;
		chart.SyncBaseBpm = true;
		string[] array = chartPath.Split('.');
		string text = array[0];
		int num = 2;
		switch (text)
		{
		case "0":
			num = 0;
			break;
		case "1":
			num = 1;
			break;
		case "2":
			num = 2;
			break;
		case "3":
			num = 3;
			break;
		case "4":
			num = 4;
			break;
		}
		chart.DifficultyColor = defaultDifficultyColors[num].ConvertToHexCode();
		chart.Difficulty = defaultDifficultyNames[num];
	}

	private void LoadChart(ChartSettings chart)
	{
		string text = Path.Combine(Path.GetDirectoryName(CurrentProject.Path), chart.ChartPath);
		if (!File.Exists(text))
		{
			string directoryName = Path.GetDirectoryName(text);
			if (!Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			IChartFileWriter writer = ChartFileWriterFactory.GetWriterFromFilename(text);
			using (FileStream fileStream = File.OpenWrite(text))
			{
				StreamWriter stream = new StreamWriter(fileStream);
				List<(RawTimingGroup, IEnumerable<RawEvent>)> list = new List<(RawTimingGroup, IEnumerable<RawEvent>)>();
				RawTimingGroup item = new RawTimingGroup();
				List<RawEvent> list2 = new List<RawEvent>();
				RawTiming rawTiming = new RawTiming
				{
					Type = RawEventType.Timing,
					Timing = 0,
					TimingGroup = 0,
					Bpm = chart.BaseBpm,
					Divisor = 4f
				};
				list2.Add(rawTiming);
				list.Add((item, list2));
				writer.Write(stream, 0, 1f, list);
			}
		}
		rawEditor.LoadFromPath(text);
		PhysicalFileAccess fileAccess = new PhysicalFileAccess();
		ChartReader reader = ChartReaderFactory.GetReader(fileAccess, text);
		var result = reader.Parse();
		if (!result.IsOk)
		{
			IPopupsService popups = Services.Popups;
			string title = I18n.S("Compose.Dialog.LoadChartError.Title");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ChartPath", text);
			dictionary.Add("TabName", I18n.S("Compose.UI.PanelNames.RawEditor"));
			dictionary.Add("Content", result.Error.Message);
			string content = I18n.S("Compose.Dialog.LoadChartError.Content", dictionary);
			ButtonSetting[] buttonSettings = new ButtonSetting[1];
			buttonSettings[0].Text = I18n.S("Compose.Dialog.LoadChartError.Confirm");
			buttonSettings[0].ButtonColor = ButtonColor.Highlight;
			popups.CreateTextDialog(title, content, buttonSettings);
		}
		else
		{
			gameplayData.LoadChart(reader, Path.GetDirectoryName(text), null);
		}
		OnChartLoad?.Invoke(chart);
		Values.ProjectModified = false;
		Debug.Log(I18n.S("Compose.Notify.Project.OpenChart", new Dictionary<string, object>
		{
			{ "Path", chart.ChartPath }
		}));
		autosaveHelper?.Dispose();
		autosaveHelper = null;
		if (Settings.ShouldAutosave.Value)
		{
			autosaveHelper = new AutosaveHelper(this, Settings.AutosaveInterval.Value);
		}
	}

	private void SerializeChart(ProjectSettings projectSettings)
	{
		string text = Path.Combine(Path.GetDirectoryName(projectSettings.Path), Path.GetDirectoryName(CurrentChart.ChartPath));
		RawEventsBuilder rawEventsBuilder = new RawEventsBuilder();
		var events = rawEventsBuilder.GetEvents(null);
		PhysicalFileAccess fileAccess = new PhysicalFileAccess();
		ChartSerializer chartSerializer = new ChartSerializer(fileAccess, text);
		int audioOffset = gameplayData.AudioOffset.Value;
		float density = gameplayData.TimingPointDensityFactor.Value;
		chartSerializer.Write(audioOffset, density, events);
		if (Settings.ShouldBackup.Value)
		{
			string projectPath = projectSettings.Path;
			BackupHelper backupHelper = new BackupHelper(projectPath);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(projectPath);
			string backupTime = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
			string backupRoot = Path.Combine(Path.GetDirectoryName(projectPath), "." + fileNameWithoutExtension + "_backup");
			backupHelper.ClearBackupRoot(backupRoot);
			string backupDirectory = Path.Combine(backupRoot, backupTime);
			if (!Directory.Exists(backupDirectory))
			{
				Directory.CreateDirectory(backupDirectory);
			}
			PhysicalFileAccess backupFileAccess = new PhysicalFileAccess();
			ChartSerializer backupSerializer = new ChartSerializer(backupFileAccess, backupDirectory);
			backupSerializer.Write(audioOffset, density, events);
		}
		IScenecontrolControl scenecontrol = Services.Gameplay.Scenecontrol;
		string text2 = scenecontrol.Export();
		if (!string.IsNullOrEmpty(text2) && text2 != "[]")
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(CurrentChart.ChartPath);
			string path = Path.Combine(text, fileNameWithoutExtension + ".sc.json");
			File.WriteAllText(path, text2);
		}
	}

	private void OpenUnsavedChangesDialog(Action onConfirm)
	{
		if (Values.ProjectModified)
		{
			IPopupsService popups = Services.Popups;
			string title = I18n.S("Compose.Dialog.UnsavedChanges.Title");
			string content = I18n.S("Compose.Dialog.UnsavedChanges.Content");
			ButtonSetting[] buttonSettings = new ButtonSetting[3];
			buttonSettings[0].Text = I18n.S("Compose.Dialog.UnsavedChanges.Yes");
			buttonSettings[0].ButtonColor = ButtonColor.Highlight;
			buttonSettings[0].Callback = () =>
			{
				Services.Project.SaveProject();
				onConfirm();
				Values.ProjectModified = false;
			};
			buttonSettings[1].Text = I18n.S("Compose.Dialog.UnsavedChanges.No");
			buttonSettings[1].ButtonColor = ButtonColor.Danger;
			buttonSettings[1].Callback = () =>
			{
				onConfirm();
				Values.ProjectModified = false;
			};
			buttonSettings[2].Text = I18n.S("Compose.Dialog.UnsavedChanges.Cancel");
			buttonSettings[2].ButtonColor = ButtonColor.Default;
			popups.CreateTextDialog(title, content, buttonSettings);
		}
		else
		{
			onConfirm();
		}
	}
}
