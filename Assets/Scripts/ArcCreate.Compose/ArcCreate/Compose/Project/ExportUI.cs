using System;
using System.IO;
using ArcCreate.Data;
using ArcCreate.Utility;
using ArcCreate.Utility.Parser;
using Cysharp.Threading.Tasks;
using SimpleFileBrowser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Project
{
	/// <summary>Export dialog that validates publisher and package name fields, previews the package identifier, and starts an Exporter run.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 1)]
	public class ExportUI : MonoBehaviour
	{
		[SerializeField]
		private TMP_InputField publisherField;
	
		[SerializeField]
		private TMP_InputField packageNameField;
	
		[SerializeField]
		private TMP_InputField versionField;
	
		[SerializeField]
		private GameObject requiredIndicator;
	
		[SerializeField]
		private TMP_Text identifierPreview;
	
		[SerializeField]
		private Button confirmButton;
	
		private void Awake()
		{
			confirmButton.onClick.AddListener(OnStartExport);
			publisherField.onValueChanged.AddListener(OnInfoChange);
			packageNameField.onValueChanged.AddListener(OnInfoChange);
			Services.Project.OnProjectLoad += OnProjectChange;
		}
	
		private void OnDestroy()
		{
			confirmButton.onClick.RemoveListener(OnStartExport);
			publisherField.onValueChanged.RemoveListener(OnInfoChange);
			packageNameField.onValueChanged.RemoveListener(OnInfoChange);
			Services.Project.OnProjectLoad -= OnProjectChange;
		}
	
		private void OnProjectChange(ProjectSettings settings)
		{
			if (settings.EditorSettings == null)
			{
				publisherField.text = "";
				packageNameField.text = "";
				versionField.text = "0";
			}
			else
			{
				publisherField.text = string.IsNullOrWhiteSpace(settings.EditorSettings.LastUsedPublisher)
					? ""
					: settings.EditorSettings.LastUsedPublisher;
				packageNameField.text = string.IsNullOrWhiteSpace(settings.EditorSettings.LastUsedPackageName)
					? ""
					: settings.EditorSettings.LastUsedPackageName;
				versionField.text = settings.EditorSettings.LastUsedVersionNumber.ToString();
			}
			if (string.IsNullOrWhiteSpace(publisherField.text) && !string.IsNullOrWhiteSpace(Settings.LastUsedPublisherName.Value))
			{
				publisherField.text = Settings.LastUsedPublisherName.Value;
			}
		}
	
		/// <summary>Re-evaluates the required-field indicator and identifier preview whenever the publisher or package name changes.</summary>
		private void OnInfoChange(string newValue)
		{
			bool required = string.IsNullOrWhiteSpace(publisherField.text) || string.IsNullOrWhiteSpace(packageNameField.text);
			requiredIndicator.SetActive(required);
			identifierPreview.gameObject.SetActive(!required);
			identifierPreview.text = I18n.S("Compose.UI.Export.Package.Identifier", new object[1] { publisherField.text + "." + packageNameField.text });
		}
	
		private void OnStartExport()
		{
			StartExport().Forget();
		}
	
		private async UniTask StartExport()
		{
			string publisher = publisherField.text;
			string package = packageNameField.text;
			Evaluator.TryInt(versionField.text, out int version);
			DateTime utcNow = DateTime.UtcNow;
			if (!string.IsNullOrWhiteSpace(publisher) && !string.IsNullOrWhiteSpace(package))
			{
				requiredIndicator.SetActive(value: false);
				ProjectSettings proj = Services.Project.CurrentProject;
				string outputPath = null;
				bool cancelled = false;
				if (Settings.UseNativeFileBrowser.Value)
				{
					outputPath = Shell.SaveFileDialog("ArcCreate package", new string[1] { "arcpkg" }, "Export package", Path.GetDirectoryName(proj.Path), publisher + "." + package);
				}
				else
				{
					FileBrowser.SetFilters(showAllFilesFilter: false, new FileBrowser.Filter("ArcCreate package", new string[1] { "arcpkg" }));
					FileBrowser.ShowSaveDialog(paths =>
					{
						if (paths.Length >= 1)
						{
							outputPath = paths[0];
						}
					}, () =>
					{
						cancelled = true;
					}, FileBrowser.PickMode.Files, allowMultiSelection: false, Path.GetDirectoryName(proj.Path), publisher + "." + package + ".arcpkg", "Export package", "Save");
				}
				while (outputPath == null && !cancelled)
				{
					await UniTask.NextFrame();
				}
				if (!string.IsNullOrWhiteSpace(outputPath) && !cancelled)
				{
					if (proj.EditorSettings != null)
					{
						proj.EditorSettings.LastUsedPublisher = publisher;
						proj.EditorSettings.LastUsedPackageName = package;
						proj.EditorSettings.LastUsedVersionNumber = version;
					}
					else
					{
						proj.EditorSettings = new EditorProjectSettings
						{
							LastUsedPublisher = publisher,
							LastUsedPackageName = package,
							LastUsedVersionNumber = version
						};
					}
					Settings.LastUsedPublisherName.Value = publisher;
					Services.Project.SaveProject();
					new Exporter(proj, publisher, package, version).Export(outputPath);
				}
			}
			else
			{
				requiredIndicator.SetActive(value: true);
			}
		}
	}
	
}