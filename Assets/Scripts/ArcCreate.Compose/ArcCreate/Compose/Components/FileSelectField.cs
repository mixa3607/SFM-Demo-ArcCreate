using System;
using System.IO;
using ArcCreate.Data;
using ArcCreate.Utility;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Components
{
	/// <summary>Reusable file-picker UI that resolves a chosen path into a FilePath, raises OnValueChanged, and can copy external files into the current project folder.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class FileSelectField : MonoBehaviour
	{
		[SerializeField]
		private TMP_Text contentText;
	
		[SerializeField]
		private TMP_Text placeholderText;
	
		[SerializeField]
		private Button openButton;
	
		[SerializeField]
		private Button clearButton;
	
		/// <summary>Indicator shown while no valid file is selected; forced visible when the field is required.</summary>
		[SerializeField]
		private GameObject invalidIndicator;
	
		/// <summary>When set, an empty selection is treated as invalid instead of clearing the field.</summary>
		[SerializeField]
		private bool required;
	
		[SerializeField]
		private bool isSaveFile;
	
		/// <summary>Resolves paths relative to the current project folder and copies files picked outside that folder into it.</summary>
		[SerializeField]
		private bool isLocalFileSelector;
	
		[SerializeField]
		private string title;
	
		/// <summary>PlayerPrefs key storing the folder last browsed by this field, used as the dialog's initial directory.</summary>
		[SerializeField]
		private string initPathPrefKey;
	
		/// <summary>Whether a confirmed selection should also persist its directory to initPathPrefKey.</summary>
		[SerializeField]
		private bool modifyPref = true;
	
		[SerializeField]
		private string extensionFilterName;
	
		[SerializeField]
		private string[] acceptedExtensions;
	
		/// <summary>Initial file name proposed by the save dialog when isSaveFile is set.</summary>
		[SerializeField]
		private string defaultSaveFileName;
	
		public FilePath CurrentPath { get; private set; }
	
		public bool IsValidPath
		{
			get
			{
				FilePath currentPath = CurrentPath;
				return File.Exists(currentPath.FullPath);
			}
		}
	
		public string[] AcceptedExtensions
		{
			get
			{
				return acceptedExtensions;
			}
			set
			{
				acceptedExtensions = value;
			}
		}
	
		private string CurrentProjectFolder
		{
			get
			{
				ProjectSettings currentProject = Services.Project.CurrentProject;
				return Path.GetDirectoryName(currentProject.Path);
			}
		}
	
		public event Action<FilePath> OnValueChanged;
	
		public void ClearContent()
		{
			ClearContentWithoutNotify();
			OnValueChanged?.Invoke(null);
		}
	
		public void ClearContentWithoutNotify()
		{
			CurrentPath = null;
			OnInvalidFilePath();
			contentText.text = string.Empty;
			contentText.gameObject.SetActive(value: false);
			placeholderText.gameObject.SetActive(value: true);
			invalidIndicator.SetActive(required);
			clearButton.gameObject.SetActive(value: false);
		}
	
		public void SetPath(string path)
		{
			FilePath previousPath = CurrentPath;
			SetPathWithoutNotify(path);
			if (previousPath != CurrentPath)
			{
				OnValueChanged?.Invoke(CurrentPath);
			}
		}
	
		/// <summary>Validates and normalizes a path into CurrentPath, copying external local files into the project, without raising OnValueChanged.</summary>
		public void SetPathWithoutNotify(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				if (!required)
				{
					ClearContentWithoutNotify();
				}
				return;
			}
			FilePath selectedPath;
			if (!isLocalFileSelector)
			{
				if (!File.Exists(path))
				{
					return;
				}
				selectedPath = FilePath.Global(path);
			}
			else
			{
				if (File.Exists(path))
				{
					string pathRelativeToCwd = Path.Combine(Environment.CurrentDirectory, path);
					if (!File.Exists(pathRelativeToCwd))
					{
						FilePath localPath = FilePath.Local(CurrentProjectFolder, path);
						if (localPath.ShouldCopy)
						{
							localPath.RenameUntilNoOverwrite();
							File.Copy(path, localPath.FullPath, overwrite: true);
						}
						selectedPath = localPath;
						goto PathSelected;
					}
				}
				string pathRelativeToProject = Path.Combine(CurrentProjectFolder, path);
				if (!File.Exists(pathRelativeToProject))
				{
					return;
				}
				selectedPath = FilePath.Local(CurrentProjectFolder, pathRelativeToProject);
			}
			PathSelected:
			CurrentPath = selectedPath;
			contentText.text = selectedPath.ShortenedPath;
			contentText.gameObject.SetActive(value: true);
			placeholderText.gameObject.SetActive(value: false);
			invalidIndicator.SetActive(value: false);
			clearButton.gameObject.SetActive(value: true);
			OnValidFilePath(CurrentPath);
		}
	
		/// <summary>Extension hook invoked after a valid path is applied; subclasses such as ImageFileSelectField load a preview here.</summary>
		protected virtual void OnValidFilePath(FilePath path)
		{
		}
	
		protected virtual void OnInvalidFilePath()
		{
		}
	
		protected void Awake()
		{
			contentText.text = string.Empty;
			invalidIndicator.SetActive(required);
			openButton.onClick.AddListener(OnOpenBrowserClick);
			clearButton.onClick.AddListener(ClearContent);
		}
	
		protected void OnDestroy()
		{
			openButton.onClick.RemoveAllListeners();
			clearButton.onClick.RemoveAllListeners();
		}
	
		private void OnOpenBrowserClick()
		{
			if (!Settings.UseNativeFileBrowser.Value)
			{
				if (acceptedExtensions.Length == 0)
				{
					FileBrowser.SetFilters(showAllFilesFilter: true);
				}
				else
				{
					FileBrowser.Filter filter = new FileBrowser.Filter(extensionFilterName, acceptedExtensions);
					FileBrowser.SetFilters(showAllFilesFilter: false, new FileBrowser.Filter[1] { filter });
				}
				if (isSaveFile)
				{
					FileBrowser.ShowSaveDialog((string[] paths) =>
					{
						if (paths.Length >= 1)
						{
							UseFilePathIfValid(paths[0]);
						}
					}, () =>
					{
					}, FileBrowser.PickMode.Files, allowMultiSelection: false, PlayerPrefs.GetString(initPathPrefKey, ""), defaultSaveFileName, title, "Save");
					return;
				}
				FileBrowser.ShowLoadDialog((string[] paths) =>
				{
					if (paths.Length >= 1)
					{
						UseFilePathIfValid(paths[0]);
					}
				}, () =>
				{
				}, FileBrowser.PickMode.Files, allowMultiSelection: false, PlayerPrefs.GetString(initPathPrefKey, ""), null, title, "Select");
			}
			else
			{
				string filterName = extensionFilterName;
				string[] extension = acceptedExtensions;
				string dialogTitle = title;
				if (isSaveFile)
				{
					string initialPath = PlayerPrefs.GetString(initPathPrefKey, "");
					string path = Shell.SaveFileDialog(filterName, extension, dialogTitle, initialPath, defaultSaveFileName);
					UseFilePathIfValid(path);
				}
				else
				{
					string initialPath = PlayerPrefs.GetString(initPathPrefKey, "");
					string path = Shell.OpenFileDialog(filterName, extension, dialogTitle, initialPath);
					UseFilePathIfValid(path);
				}
			}
		}
	
		/// <summary>Records the browsed folder, appends the first accepted extension for save dialogs, then applies the path and notifies listeners.</summary>
		private void UseFilePathIfValid(string path)
		{
			if (modifyPref)
			{
				PlayerPrefs.SetString(initPathPrefKey, Path.GetDirectoryName(path));
			}
			if (string.IsNullOrEmpty(path))
			{
				return;
			}
			if (isSaveFile && acceptedExtensions.Length != 0)
			{
				bool hasAcceptedExtension = false;
				foreach (string extension in acceptedExtensions)
				{
					if (path.EndsWith(extension))
					{
						hasAcceptedExtension = true;
						break;
					}
				}
				if (!hasAcceptedExtension)
				{
					path = Path.ChangeExtension(path, acceptedExtensions[0]);
				}
			}
			if (isLocalFileSelector)
			{
				CurrentPath = FilePath.Local(CurrentProjectFolder, path);
				if (CurrentPath.ShouldCopy)
				{
					CurrentPath.RenameUntilNoOverwrite();
					File.Copy(path, CurrentPath.FullPath, overwrite: true);
				}
			}
			else
			{
				CurrentPath = FilePath.Global(path);
			}
			OnValidFilePath(CurrentPath);
			OnValueChanged?.Invoke(CurrentPath);
			contentText.text = CurrentPath.ShortenedPath;
			contentText.gameObject.SetActive(value: true);
			placeholderText.gameObject.SetActive(value: false);
			invalidIndicator.SetActive(value: false);
			clearButton.gameObject.SetActive(value: true);
		}
	}
	
}