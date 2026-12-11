using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using ArcCreate.Data;
using ArcCreate.Storage.Data;
using ArcCreate.Utility.Animation;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ArcCreate.Storage
{
	/// <summary>Drives .arcpkg package import into FileStorage, resolving identifier conflicts and reporting progress, errors, and a summary through the loading/conflict/error/summary UI panels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 2)]
	public class FileImportManager : MonoBehaviour
	{
		/// <summary>Stored in PlayerPrefs as "CurrentInternalPackageVersion"; when the saved value is below this, the database is rebuilt and the default package is reimported.</summary>
		private const int InternalPackageVersion = 2;
	
		[SerializeField]
		private StorageData storageData;
	
		[Header("Conflict")]
		[SerializeField]
		private TMP_Text replaceWithVersion;
	
		[SerializeField]
		private TMP_Text originalVersion;
	
		[SerializeField]
		private TMP_Text replaceWithIdentifier;
	
		[SerializeField]
		private TMP_Text originalIdentifier;
	
		[SerializeField]
		private Button replaceButton;
	
		[SerializeField]
		private Button keepOriginalButton;
	
		[Header("Loading")]
		[SerializeField]
		private TMP_Text loadingText;
	
		[SerializeField]
		[Header("Exception")]
		private TMP_Text errorText;
	
		[SerializeField]
		private Button errorConfirmButton;
	
		[Header("Summary")]
		[SerializeField]
		private TMP_Text summaryText;
	
		[SerializeField]
		private Button summaryConfirmButton;
	
		[SerializeField]
		private GameObject noAssetImportedIndicator;
	
		[SerializeField]
		private GameObject assetsImportedIndicator;
	
		[Header("Animation")]
		[SerializeField]
		private ScriptedAnimator loadingAnimator;
	
		[SerializeField]
		private ScriptedAnimator conflictAnimator;
	
		[SerializeField]
		private ScriptedAnimator errorAnimator;
	
		[SerializeField]
		private ScriptedAnimator summaryAnimator;
	
		private bool replacePressed;
	
		private bool keepPressed;
	
		private bool ShouldStorePackages
		{
			get
			{
				return Application.isEditor ||
					Application.platform == RuntimePlatform.IPhonePlayer ||
					Application.platform == RuntimePlatform.Android;
			}
		}
	
		private void LoadDatabase()
		{
			if (!ShouldStorePackages)
			{
				return;
			}
	
			bool dbExists = File.Exists(FileStatics.DatabasePath);
			int packageVersion = PlayerPrefs.GetInt("CurrentInternalPackageVersion", -1);
			if (dbExists && packageVersion >= InternalPackageVersion)
			{
				Debug.Log("db file exists at " + FileStatics.DatabasePath);
				Database.Initialize();
				FileStorage.MigrateToNewStorage();
				storageData.NotifyStorageChange();
				return;
			}
	
			if (!dbExists)
			{
				if (Directory.Exists(FileStatics.FileStoragePathLegacy))
				{
					Directory.Delete(FileStatics.FileStoragePathLegacy, recursive: true);
				}
				if (Directory.Exists(FileStatics.FileStoragePath))
				{
					Directory.Delete(FileStatics.FileStoragePath, recursive: true);
				}
			}
	
			Database.Initialize();
			FileStorage.MigrateToNewStorage();
			if (Application.platform == RuntimePlatform.Android)
			{
				Debug.Log("Detected Android platform. Using UnityWebRequest to fetch default package");
				LoadDefaultPackageAndroid(FileStatics.DefaultPackagePath).Forget();
			}
			else
			{
				ImportArchive(FileStatics.DefaultPackagePath, isImportingDefaultPackage: true).Forget();
			}
			PlayerPrefs.SetInt("CurrentInternalPackageVersion", InternalPackageVersion);
		}
	
		private async UniTask LoadDefaultPackageAndroid(string path)
		{
			using (UnityWebRequest req = UnityWebRequest.Get(path))
			{
				await req.SendWebRequest();
				if (!string.IsNullOrWhiteSpace(req.error))
				{
					throw new Exception("Cannot load default package");
				}
	
				byte[] data = req.downloadHandler.data;
				string copyPath = Path.Combine(FileStatics.TempPath, "default.arcpkg");
				string copyDirectory = Path.GetDirectoryName(copyPath);
				if (!Directory.Exists(copyDirectory))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(copyPath));
				}
	
				using (FileStream fs = new FileStream(copyPath, FileMode.OpenOrCreate, FileAccess.Write))
				{
					fs.Write(data, 0, data.Length);
				}
	
				await ImportArchive(copyPath, isImportingDefaultPackage: true);
				File.Delete(copyPath);
			}
		}
	
		private async UniTask<bool> PromptConflictToUser(IStorageUnit replaceWith, IStorageUnit original)
		{
			replaceWithVersion.text = I18n.S("Storage.ImportConflict.Version", replaceWith.Version);
			originalVersion.text = I18n.S("Storage.ImportConflict.Version", original.Version);
			replaceWithIdentifier.text = I18n.S("Storage.ImportConflict.Identifier", replaceWith.Identifier);
			originalIdentifier.text = I18n.S("Storage.ImportConflict.Identifier", original.Identifier);
			await UniTask.NextFrame();
			loadingAnimator.Hide();
			conflictAnimator.Show();
			replacePressed = false;
			keepPressed = false;
			await UniTask.WaitUntil(() => replacePressed || keepPressed);
			conflictAnimator.Hide();
			loadingAnimator.Show();
			await UniTask.Delay((int)(conflictAnimator.Length * 1000f));
			return replacePressed;
		}
	
		private void Awake()
		{
			if (!ShouldStorePackages)
			{
				return;
			}
	
			keepOriginalButton.onClick.AddListener(() => keepPressed = true);
			replaceButton.onClick.AddListener(() => replacePressed = true);
			errorConfirmButton.onClick.AddListener(HideError);
			summaryConfirmButton.onClick.AddListener(HideSummary);
			storageData.OnOpenFilePicker += ImportPackageFromFilePicker;
			LoadDatabase();
			Application.focusChanged += CheckPackageImport;
			CheckPackageImportInPersistentDirectory().Forget();
		}
	
		private void OnDestroy()
		{
			if (!ShouldStorePackages)
			{
				return;
			}
	
			keepOriginalButton.onClick.RemoveAllListeners();
			replaceButton.onClick.RemoveAllListeners();
			errorConfirmButton.onClick.RemoveListener(HideError);
			summaryConfirmButton.onClick.RemoveListener(HideSummary);
			storageData.OnOpenFilePicker -= ImportPackageFromFilePicker;
			Application.focusChanged -= CheckPackageImport;
			Database.Dispose();
		}
	
		private void ImportPackageFromFilePicker()
		{
		}
	
		private void CheckPackageImport(bool focus)
		{
		}
	
		private async UniTask CheckPackageImportInPersistentDirectory()
		{
			await UniTask.DelayFrame(10);
	
			string path = Path.Combine(FileStatics.CheckImportPath);
			DirectoryInfo directory = new DirectoryInfo(path);
			if (!directory.Exists)
			{
				Directory.CreateDirectory(directory.FullName);
				return;
			}
	
			string error = string.Empty;
			List<FileInfo> imported = new List<FileInfo>();
			foreach (FileInfo fileInfo in directory.EnumerateFiles())
			{
				print(fileInfo.FullName);
				if (fileInfo.Extension == ".arcpkg")
				{
					await ImportArchive(fileInfo.FullName);
					imported.Add(fileInfo);
				}
			}
	
			foreach (FileInfo fileInfo in imported)
			{
				fileInfo.CopyTo(fileInfo.FullName + ".imported");
				fileInfo.Delete();
			}
	
			if (!string.IsNullOrEmpty(error))
			{
				DisplayError("Package", new Exception(error));
			}
		}
	
		private void ClearError()
		{
			errorText.text = string.Empty;
			errorAnimator.gameObject.SetActive(false);
		}
	
		/// <summary>Appends the import target and exception message to the error panel, hiding the loading panel if it is active.</summary>
		private void DisplayError(string target, Exception e)
		{
			if (!string.IsNullOrEmpty(errorText.text))
			{
				errorText.text = errorText.text + "\n---\nImport target: " + target + "\nException:\n" + e.Message;
			}
			else
			{
				errorText.text = "Import target: " + target + "\nException:\n" + e.Message;
			}
	
			if (!errorAnimator.gameObject.activeSelf)
			{
				if (loadingAnimator.gameObject.activeSelf)
				{
					loadingAnimator.Hide();
				}
				errorAnimator.Show();
			}
		}
	
		private void ClearSummary()
		{
			summaryText.text = string.Empty;
			summaryAnimator.gameObject.SetActive(false);
		}
	
		private void ShowSummary(List<IStorageUnit> assets)
		{
			if (assets != null && assets.Count > 0)
			{
				noAssetImportedIndicator.SetActive(false);
				assetsImportedIndicator.SetActive(true);
				StringBuilder builder = new StringBuilder();
				foreach (IStorageUnit asset in assets)
				{
					builder.Append(asset.Type + ": " + asset.Identifier + "\n");
				}
				summaryText.text = builder.ToString();
			}
			else
			{
				noAssetImportedIndicator.SetActive(true);
				assetsImportedIndicator.SetActive(false);
			}
	
			if (!summaryAnimator.gameObject.activeSelf)
			{
				if (!errorAnimator.gameObject.activeSelf)
				{
					if (loadingAnimator.gameObject.activeSelf)
					{
						loadingAnimator.Hide();
					}
					summaryAnimator.Show();
				}
			}
		}
	
		private void ShowLoading(string task)
		{
			loadingText.text = I18n.S("Storage.Loading.Message", task);
			if (!loadingAnimator.gameObject.activeSelf)
			{
				loadingAnimator.Show();
			}
		}
	
		private void HideError()
		{
			errorAnimator.Hide();
			if (!string.IsNullOrEmpty(summaryText.text))
			{
				summaryAnimator.Show();
			}
		}
	
		private void HideSummary()
		{
			summaryAnimator.Hide();
		}
	
		private void HideLoading()
		{
			if (loadingAnimator.gameObject.activeSelf)
			{
				loadingAnimator.Hide();
			}
		}
	
		public async UniTask ImportArchive(string path, bool isImportingDefaultPackage = false)
		{
			using (FileStream fs = File.Open(path, FileMode.Open, FileAccess.Read))
			using (ZipArchive zip = new ZipArchive(fs, ZipArchiveMode.Read))
			{
				Debug.Log("Importing package from " + path);
				await ImportLevelArchive(zip, isImportingDefaultPackage);
			}
		}
	
		public async UniTask ImportFromUri(string uri)
		{
			string tempPath = Path.Combine(FileStatics.TempPath, "importing.arcpkg");
			try
			{
				using (UnityWebRequest req = UnityWebRequest.Get(uri))
				{
					UnityWebRequestAsyncOperation operation = req.SendWebRequest();
					UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = UnityAsyncExtensions.GetAwaiter(operation);
					if (!awaiter.IsCompleted)
					{
						UniTaskCompletionSource completionSource = new UniTaskCompletionSource();
						awaiter.UnsafeOnCompleted(() => completionSource.TrySetResult());
						await completionSource.Task;
					}
					awaiter.GetResult();
					byte[] data = req.downloadHandler.data;
					using (FileStream fs = File.OpenWrite(tempPath))
					{
						fs.Write(data, 0, data.Length);
					}
				}
	
				await ImportArchive(tempPath);
			}
			catch (Exception e)
			{
				Debug.LogError(e);
			}
			finally
			{
				if (File.Exists(tempPath))
				{
					File.Delete(tempPath);
				}
			}
		}
	
		/// <summary>Extracts archive entries to the temp import path, then imports the resulting directory; failures clear the temp path and are surfaced through DisplayError.</summary>
		public async UniTask ImportLevelArchive(ZipArchive archive, bool isImportingDefaultPackage = false)
		{
			try
			{
				errorText.text = string.Empty;
				errorAnimator.gameObject.SetActive(false);
				summaryText.text = string.Empty;
				summaryAnimator.gameObject.SetActive(false);
	
				if (!isImportingDefaultPackage)
				{
					ShowLoading(I18n.S("Storage.Loading.Archive"));
					await UniTask.NextFrame();
				}
	
				foreach (ZipArchiveEntry entry in archive.Entries)
				{
					if (!string.IsNullOrEmpty(entry.Name))
					{
						string path = Path.Combine(FileStatics.TempImportPath, entry.FullName.Replace("\\", "/"));
						string directoryName = Path.GetDirectoryName(path);
						if (!Directory.Exists(directoryName))
						{
							Directory.CreateDirectory(Path.GetDirectoryName(path));
						}
	
						using (FileStream fs = File.OpenWrite(path))
						using (Stream stream = entry.Open())
						{
							stream.CopyTo(fs);
						}
					}
				}
	
				await ImportDirectory(new DirectoryInfo(FileStatics.TempImportPath), isImportingDefaultPackage);
			}
			catch (Exception e)
			{
				if (Directory.Exists(FileStatics.TempPath))
				{
					Directory.Delete(FileStatics.TempPath, recursive: true);
				}
				DisplayError("Archive file", e);
				print(e.Message + " " + e.StackTrace);
			}
		}
	
		private async UniTask ImportDirectory(DirectoryInfo dir, bool isImportingDefaultPackage)
		{
			List<IStorageUnit> pendingConflicts = new List<IStorageUnit>();
			Dictionary<string, (IStorageUnit asset, DirectoryInfo directory)> identifierToAssetMap = new Dictionary<string, (IStorageUnit, DirectoryInfo)>();
			List<(IStorageUnit asset, DirectoryInfo directory)> toStore = new List<(IStorageUnit, DirectoryInfo)>();
			List<IStorageUnit> toDelete = new List<IStorageUnit>();
	
			if (!isImportingDefaultPackage)
			{
				ShowLoading(I18n.S("Storage.Loading.ValidatePackage"));
				await UniTask.NextFrame();
			}
	
			List<(IStorageUnit asset, DirectoryInfo directory)> importingData = ReadItemsFromDirectory(dir);
			foreach ((IStorageUnit asset, DirectoryInfo directory) data in importingData)
			{
				data.asset.IsDefaultAsset = isImportingDefaultPackage;
			}
	
			HashSet<string> identifiers = new HashSet<string>();
			foreach ((IStorageUnit asset, DirectoryInfo directory) data in importingData)
			{
				string identifier = data.asset.Identifier;
				if (identifiers.Contains(identifier))
				{
					throw new FileLoadException("Invalid package: Duplicate identifier deteced within the same package: " + identifier);
				}
				identifiers.Add(identifier);
			}
	
			if (!isImportingDefaultPackage)
			{
				ShowLoading(I18n.S("Storage.Loading.CheckConflict"));
				await UniTask.NextFrame();
			}
	
			foreach ((IStorageUnit asset, DirectoryInfo directory) data in importingData)
			{
				identifierToAssetMap.Add(data.asset.Identifier, (data.asset, data.directory));
				IStorageUnit conflictingIdentifier = data.asset.GetConflictingIdentifier();
				if (conflictingIdentifier == null)
				{
					toStore.Add((data.asset, data.directory));
				}
				else
				{
					pendingConflicts.Add(conflictingIdentifier);
				}
			}
	
			foreach (IStorageUnit conflict in pendingConflicts)
			{
				(IStorageUnit asset, DirectoryInfo directory) = identifierToAssetMap[conflict.Identifier];
				bool replace = asset.Version >= conflict.Version;
				if (!replace)
				{
					replace = await PromptConflictToUser(asset, conflict);
				}
	
				if (replace)
				{
					toDelete.Add(conflict);
					toStore.Add((asset, directory));
					asset.IsDefaultAsset = conflict.IsDefaultAsset;
				}
				else
				{
					toStore.Remove((asset, directory));
				}
			}
	
			foreach (IStorageUnit conflict in toDelete)
			{
				if (!isImportingDefaultPackage)
				{
					ShowLoading(I18n.S("Storage.Loading.DeleteAsset", conflict.Identifier));
					await UniTask.NextFrame();
				}
				conflict.Delete();
			}
	
			foreach ((IStorageUnit asset, DirectoryInfo directory) data in toStore)
			{
				if (!isImportingDefaultPackage)
				{
					ShowLoading(I18n.S("Storage.Loading.StoreAsset", data.asset.Identifier));
					await UniTask.NextFrame();
				}
				data.asset.Insert();
				MoveDirectory(data.directory, new DirectoryInfo(data.asset.GetParentDirectory()));
			}
	
			if (!isImportingDefaultPackage)
			{
				ShowLoading(I18n.S("Storage.Loading.Finalizing"));
				await UniTask.NextFrame();
			}
	
			if (Directory.Exists(FileStatics.TempPath))
			{
				Directory.Delete(FileStatics.TempPath, recursive: true);
			}
	
			storageData.NotifyStorageChange();
			if (!isImportingDefaultPackage)
			{
				ShowSummary(toStore.Select(data => data.asset).ToList());
			}
	
			if (loadingAnimator.gameObject.activeSelf)
			{
				loadingAnimator.Hide();
			}
		}
	
		private void MoveDirectory(DirectoryInfo from, DirectoryInfo to)
		{
			Stack<DirectoryInfo> stack = new Stack<DirectoryInfo>();
			stack.Push(from);
			while (stack.Count > 0)
			{
				DirectoryInfo current = stack.Pop();
				foreach (DirectoryInfo subDirectory in current.EnumerateDirectories())
				{
					stack.Push(subDirectory);
				}
				foreach (FileInfo file in current.EnumerateFiles())
				{
					string relativePath = file.FullName.Substring(from.FullName.Length).TrimStart('/', '\\');
					string destination = Path.Combine(to.FullName, relativePath);
					string destinationDirectory = Path.GetDirectoryName(destination);
					if (!Directory.Exists(destinationDirectory))
					{
						Directory.CreateDirectory(Path.GetDirectoryName(destination));
					}
					file.CopyTo(destination);
				}
			}
			from.Delete(recursive: true);
		}
	
		private List<(IStorageUnit asset, DirectoryInfo directory)> ReadItemsFromDirectory(DirectoryInfo parentDirectory)
		{
			FileInfo indexFile = parentDirectory.EnumerateFiles().First(file => file.Name == "index.yml");
			string indexText = File.ReadAllText(indexFile.FullName);
			IDeserializer deserializer = new DeserializerBuilder()
				.WithNamingConvention(new CamelCaseNamingConvention())
				.IgnoreUnmatchedProperties()
				.Build();
			List<ImportInformation> importInformations = deserializer.Deserialize<List<ImportInformation>>(indexText);
			List<(IStorageUnit asset, DirectoryInfo directory)> result = new List<(IStorageUnit, DirectoryInfo)>();
			foreach (ImportInformation importInformation in importInformations)
			{
				try
				{
					string settingsPath = Path.Combine(parentDirectory.FullName, importInformation.Directory, importInformation.SettingsFile);
					string settingsText = File.ReadAllText(settingsPath);
					IStorageUnit storageUnit = null;
					if (importInformation.Type == "level")
					{
						storageUnit = new LevelStorage
						{
							Settings = deserializer.Deserialize<ProjectSettings>(settingsText)
						};
					}
					else if (importInformation.Type == "pack")
					{
						PackStorage.PackImportInformation packInformation = deserializer.Deserialize<PackStorage.PackImportInformation>(settingsText);
						storageUnit = new PackStorage
						{
							PackName = packInformation.PackName,
							ImagePath = packInformation.ImagePath,
							LevelIdentifiers = packInformation.LevelIdentifiers
						};
					}
					else if (importInformation.Type == "character")
					{
						CharacterStorage.CharacterImportInformation characterInformation = deserializer.Deserialize<CharacterStorage.CharacterImportInformation>(settingsText);
						storageUnit = new CharacterStorage
						{
							Name = characterInformation.Name,
							IconPath = characterInformation.IconPath,
							ImagePath = characterInformation.ImagePath,
							X = characterInformation.X,
							Y = characterInformation.Y,
							Scale = ((characterInformation.Scale == 0f) ? 1f : characterInformation.Scale)
						};
					}
	
					if (!storageUnit.ValidateSelf(out string reason))
					{
						throw new Exception("Invalid package, Importing was skipped.\n" + reason);
					}
	
					storageUnit.Identifier = importInformation.Identifier;
					storageUnit.Version = importInformation.Version;
					storageUnit.AddedDate = DateTime.UtcNow;
					result.Add((storageUnit, new DirectoryInfo(Path.Combine(parentDirectory.FullName, importInformation.Directory))));
				}
				catch (Exception e)
				{
					DisplayError("Asset (" + importInformation.Type + ", " + importInformation.Identifier + ")", e);
				}
			}
			return result;
		}
	}
	
}