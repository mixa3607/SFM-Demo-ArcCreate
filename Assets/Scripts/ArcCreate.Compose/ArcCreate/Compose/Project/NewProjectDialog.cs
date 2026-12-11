using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.Popups;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Modal dialog that collects project file, audio, chart, BPM, jacket, and background inputs, then delegates project creation to IProjectService.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class NewProjectDialog : Dialog
	{
		[SerializeField]
		private FileSelectField projectFileField;
	
		[SerializeField]
		private Button confirmButton;
	
		[SerializeField]
		private Button closeButton;
	
		[SerializeField]
		private TMP_InputField startingChartFileField;
	
		[SerializeField]
		private TMP_Dropdown startingChartFileExtension;
	
		[SerializeField]
		private FileSelectField audioFileField;
	
		[SerializeField]
		private TMP_InputField baseBPMField;
	
		[SerializeField]
		private ImageFileSelectField jacketArtField;
	
		[SerializeField]
		private ImageFileSelectField backgroundField;
	
		/// <summary>Directory of the selected project file, used as the search root when autofilling asset fields.</summary>
		private string currentFolder;
	
		private string StartingChartFile
		{
			get
			{
				return startingChartFileField.text + startingChartFileExtension.options[startingChartFileExtension.value].text;
			}
		}
	
		/// <summary>Validates required fields and BPM, resolves selected assets relative to the project folder, and creates the project via Services.Project.</summary>
		private void OnConfirm()
		{
			if (audioFileField.CurrentPath == null)
			{
				return;
			}
			if (projectFileField.CurrentPath == null)
			{
				return;
			}
			if (startingChartFileField.text == null)
			{
				return;
			}
			if (!Evaluator.TryFloat(baseBPMField.text, out float baseBpm))
			{
				Services.Popups.Notify(Severity.Error, I18n.S("Compose.Exception.InvalidBaseBPM", new object[1] { baseBPMField.text }));
				return;
			}
			string directory = Path.GetDirectoryName(projectFileField.CurrentPath.FullPath);
			IProjectService project = Services.Project;
			FilePath audioPath = FilePath.Local(directory, audioFileField.CurrentPath.FullPath);
			FilePath jacketPath = null;
			if (jacketArtField.CurrentPath != null)
			{
				jacketPath = FilePath.Local(directory, jacketArtField.CurrentPath.FullPath);
			}
			FilePath backgroundPath = null;
			if (backgroundField.CurrentPath != null)
			{
				backgroundPath = FilePath.Local(directory, backgroundField.CurrentPath.FullPath);
			}
			NewProjectInfo info = new NewProjectInfo
			{
				ProjectFile = projectFileField.CurrentPath,
				StartingChartPath = StartingChartFile,
				BaseBPM = baseBpm,
				AudioPath = audioPath,
				JacketPath = jacketPath,
				BackgroundPath = backgroundPath
			};
			project.CreateNewProject(info);
			Close();
			ClearFields();
		}
	
		private void OnProjectFileSelect(FilePath path)
		{
			if (path != null)
			{
				currentFolder = Path.GetDirectoryName(path.FullPath);
				AutofillFields();
			}
		}
	
		/// <summary>Restores the default starting chart name "2" when the field is cleared, then re-runs asset autofill.</summary>
		private void OnChartFile(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				startingChartFileField.text = "2";
			}
			AutofillFields();
		}
	
		/// <summary>Derives candidate filename prefixes from the starting chart name and fills each asset selector with the first matching file.</summary>
		private void AutofillFields()
		{
			if (string.IsNullOrEmpty(currentFolder))
			{
				return;
			}
			string startingChartFile = StartingChartFile;
			string[] prefixes;
			string[] backgroundPrefixes;
			if (string.IsNullOrEmpty(startingChartFile))
			{
				prefixes = new string[1] { "base" };
				backgroundPrefixes = new string[1] { "bg" };
			}
			else
			{
				prefixes = new string[2] { "base", Path.GetFileNameWithoutExtension(startingChartFile) };
				backgroundPrefixes = new string[2] { "bg", Path.GetFileNameWithoutExtension("bg_" + startingChartFile) };
			}
			AutofillFilefield(prefixes, Values.AudioExtensions, audioFileField);
			AutofillFilefield(prefixes, Values.ImageExtensions, jacketArtField);
			AutofillFilefield(backgroundPrefixes, Values.ImageExtensions, backgroundField);
		}
	
		/// <summary>Assigns the first existing file matching any extension and prefix combination to the given selector.</summary>
		private void AutofillFilefield(string[] prefixes, string[] exts, FileSelectField field)
		{
			if (exts.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < exts.Length; i++)
			{
				for (int j = 0; j < prefixes.Length; j++)
				{
					string path = Path.Combine(currentFolder, prefixes[j], exts[i]);
					if (File.Exists(path))
					{
						field.SetPath(path);
						return;
					}
				}
			}
		}
	
		private void Awake()
		{
			confirmButton.onClick.AddListener(OnConfirm);
			closeButton.onClick.AddListener(Close);
			projectFileField.OnValueChanged += OnProjectFileSelect;
			startingChartFileField.onValueChanged.AddListener(OnChartFile);
			ClearFields();
		}
	
		private void OnDestroy()
		{
			confirmButton.onClick.RemoveListener(OnConfirm);
			closeButton.onClick.RemoveListener(Close);
			projectFileField.OnValueChanged -= OnProjectFileSelect;
			startingChartFileField.onValueChanged.RemoveListener(OnChartFile);
		}
	
		/// <summary>Resets all input fields to their defaults, including the starting chart name "2" and base BPM 100.</summary>
		private void ClearFields()
		{
			projectFileField.ClearContent();
			startingChartFileField.text = "2";
			audioFileField.ClearContent();
			baseBPMField.text = "100";
			jacketArtField.ClearContent();
			backgroundField.ClearContent();
		}
	
		private bool LocalFileExists(string path, string ext, out string absolutePath)
		{
			return File.Exists(absolutePath = Path.Combine(currentFolder, path, ext));
		}
	}
	
}