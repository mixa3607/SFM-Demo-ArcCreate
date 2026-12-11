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

namespace ArcCreate.Compose.Project
{
	/// <summary>Owns ArcCreate project and chart lifecycle (new/open/save/load/autosave) and wires the project toolbar buttons and file browser dialogs.</summary>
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
	
		/// <summary>Difficulty color palette indexed by the chart path's leading difficulty token ("0"-"4"), with index 2 as the fallback.</summary>
		[SerializeField]
		private List<Color> defaultDifficultyColors;
	
		/// <summary>Difficulty display names indexed identically to defaultDifficultyColors.</summary>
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
			string projectPath = info.ProjectFile.FullPath;
			if (!projectPath.EndsWith(".arcproj"))
			{
				projectPath += ".arcproj";
			}
			string directoryName = Path.GetDirectoryName(projectPath);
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
				Path = projectPath,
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
			CurrentProject.Charts.Sort((ChartSettings left, ChartSettings right) => left.ChartPath.CompareTo(right.ChartPath));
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
			foreach (ChartSettings chart in projectSettings.Charts)
			{
				if (chart.ChartPath == projectSettings.LastOpenedChartPath)
				{
					CurrentChart = chart;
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
			string lastProjectPath = PlayerPrefs.GetString("LastProjectPath", "");
			string[] filters = new string[1] { "arcproj" };
			if (!Settings.UseNativeFileBrowser.Value)
			{
				FileBrowser.Filter filter = new FileBrowser.Filter("ArcCreate Project", filters);
				FileBrowser.SetFilters(showAllFilesFilter: false, filters);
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
				FileBrowser.ShowLoadDialog(onSuccess, onCancel, FileBrowser.PickMode.Files, allowMultiSelection: false, lastProjectPath, null, "Open ArcCreate Project", "Select");
			}
			else
			{
				string selectedPath = Shell.OpenFileDialog("ArcCreate Project", filters, "Open ArcCreate Project", lastProjectPath);
				if (!string.IsNullOrEmpty(selectedPath))
				{
					OpenProject(selectedPath);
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
	
		/// <summary>Rebuilds the autosave helper from the current interval whenever the autosave toggle changes.</summary>
		private void OnShouldAutosaveChange(bool shouldAutosave)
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
			string contents = File.ReadAllText(path);
			try
			{
				IDeserializer deserializer = new DeserializerBuilder().WithNamingConvention(new CamelCaseNamingConvention()).IgnoreUnmatchedProperties().Build();
				return deserializer.Deserialize<ProjectSettings>(contents);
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
	
		/// <summary>Fills default title/composer and derives the difficulty color and name from the chart path's leading token.</summary>
		private void AutofillChart(ChartSettings chart)
		{
			chart.Title = (string.IsNullOrEmpty(chart.Title) ? "Untitled" : chart.Title);
			chart.Composer = (string.IsNullOrEmpty(chart.Composer) ? "N/A" : chart.Composer);
			string chartPath = chart.ChartPath;
			chart.SyncBaseBpm = true;
			string[] pathParts = chartPath.Split('.');
			string difficultyToken = pathParts[0];
			int difficultyIndex = 2;
			switch (difficultyToken)
			{
			case "0":
				difficultyIndex = 0;
				break;
			case "1":
				difficultyIndex = 1;
				break;
			case "2":
				difficultyIndex = 2;
				break;
			case "3":
				difficultyIndex = 3;
				break;
			case "4":
				difficultyIndex = 4;
				break;
			}
			chart.DifficultyColor = defaultDifficultyColors[difficultyIndex].ConvertToHexCode();
			chart.Difficulty = defaultDifficultyNames[difficultyIndex];
		}
	
		/// <summary>Creates the chart file with a default BPM timing point if missing, then parses it and hands the result to gameplay.</summary>
		private void LoadChart(ChartSettings chart)
		{
			string chartFilePath = Path.Combine(Path.GetDirectoryName(CurrentProject.Path), chart.ChartPath);
			if (!File.Exists(chartFilePath))
			{
				string directoryName = Path.GetDirectoryName(chartFilePath);
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				IChartFileWriter writer = ChartFileWriterFactory.GetWriterFromFilename(chartFilePath);
				using (FileStream fileStream = File.OpenWrite(chartFilePath))
				{
					StreamWriter stream = new StreamWriter(fileStream);
					List<(RawTimingGroup, IEnumerable<RawEvent>)> timingGroups = new List<(RawTimingGroup, IEnumerable<RawEvent>)>();
					RawTimingGroup timingGroup = new RawTimingGroup();
					List<RawEvent> events = new List<RawEvent>();
					RawTiming rawTiming = new RawTiming
					{
						Type = RawEventType.Timing,
						Timing = 0,
						TimingGroup = 0,
						Bpm = chart.BaseBpm,
						Divisor = 4f
					};
					events.Add(rawTiming);
					timingGroups.Add((timingGroup, events));
					writer.Write(stream, 0, 1f, timingGroups);
				}
			}
			rawEditor.LoadFromPath(chartFilePath);
			PhysicalFileAccess fileAccess = new PhysicalFileAccess();
			ChartReader reader = ChartReaderFactory.GetReader(fileAccess, chartFilePath);
			var result = reader.Parse();
			if (!result.IsOk)
			{
				IPopupsService popups = Services.Popups;
				string title = I18n.S("Compose.Dialog.LoadChartError.Title");
				Dictionary<string, object> errorContext = new Dictionary<string, object>();
				errorContext.Add("ChartPath", chartFilePath);
				errorContext.Add("TabName", I18n.S("Compose.UI.PanelNames.RawEditor"));
				errorContext.Add("Content", result.Error.Message);
				string content = I18n.S("Compose.Dialog.LoadChartError.Content", errorContext);
				ButtonSetting[] buttonSettings = new ButtonSetting[1];
				buttonSettings[0].Text = I18n.S("Compose.Dialog.LoadChartError.Confirm");
				buttonSettings[0].ButtonColor = ButtonColor.Highlight;
				popups.CreateTextDialog(title, content, buttonSettings);
			}
			else
			{
				gameplayData.LoadChart(reader, Path.GetDirectoryName(chartFilePath), null);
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
	
		/// <summary>Writes the current chart plus an optional timestamped backup and the exported scenecontrol JSON beside the project file.</summary>
		private void SerializeChart(ProjectSettings projectSettings)
		{
			string chartDirectory = Path.Combine(Path.GetDirectoryName(projectSettings.Path), Path.GetDirectoryName(CurrentChart.ChartPath));
			RawEventsBuilder rawEventsBuilder = new RawEventsBuilder();
			var events = rawEventsBuilder.GetEvents(null);
			PhysicalFileAccess fileAccess = new PhysicalFileAccess();
			ChartSerializer chartSerializer = new ChartSerializer(fileAccess, chartDirectory);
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
			string scenecontrolJson = scenecontrol.Export();
			if (!string.IsNullOrEmpty(scenecontrolJson) && scenecontrolJson != "[]")
			{
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(CurrentChart.ChartPath);
				string path = Path.Combine(chartDirectory, fileNameWithoutExtension + ".sc.json");
				File.WriteAllText(path, scenecontrolJson);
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
	
}