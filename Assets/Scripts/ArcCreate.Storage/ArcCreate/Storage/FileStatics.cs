using System.IO;
using UnityEngine;

namespace ArcCreate.Storage
{
	/// <summary>Central catalog of file/folder names and resolved persistent, streaming-asset, and temporary paths used by the storage layer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
	public static class FileStatics
	{
		public const string Database = "arccreate.litedb";
	
		/// <summary>LiteDB filename kept at the persistentDataPath root for editor use rather than under the Persistent folder.</summary>
		public const string EditorDatabase = "arccreate.editor.litedb";
	
		/// <summary>Legacy asset storage folder name that FileStorage.MigrateToNewStorage moves into FileStorage.</summary>
		public const string FileStorageLegacy = "storage";
	
		/// <summary>Folder name under RootPath where imported asset files are stored.</summary>
		public const string FileStorage = "files";
	
		/// <summary>Import type discriminator for level entries in a package's index.yml.</summary>
		public const string Level = "level";
	
		/// <summary>Import type discriminator for pack entries in a package's index.yml.</summary>
		public const string Pack = "pack";
	
		public const string DefaultPackage = "default.arcpkg";
	
		public const string Temp = "__temp";
	
		public static readonly string RootPath;
	
		public static readonly string EditorDatabasePath;
	
		public static readonly string DatabasePath;
	
		public static readonly string FileStoragePathLegacy;
	
		public static readonly string FileStoragePath;
	
		/// <summary>Streaming-assets path of the bundled default.arcpkg imported on first launch.</summary>
		public static readonly string DefaultPackagePath;
	
		public static readonly string TempPath;
	
		/// <summary>TempPath/import, where archive entries are extracted before being moved into storage.</summary>
		public static readonly string TempImportPath;
	
		/// <summary>persistentDataPath/Import, polled at startup for .arcpkg files dropped by external tools.</summary>
		public static readonly string CheckImportPath;
	
		static FileStatics()
		{
			string persistentDataPath = Application.persistentDataPath;
			string rootPath = Path.Combine(persistentDataPath, "Persistent");
			RootPath = rootPath;
			string persistentDataPath2 = Application.persistentDataPath;
			string editorDatabasePath = Path.Combine(persistentDataPath2, "arccreate.litedb");
			EditorDatabasePath = editorDatabasePath;
			string databasePath = Path.Combine(RootPath, "arccreate.litedb");
			DatabasePath = databasePath;
			string fileStoragePathLegacy = Path.Combine(RootPath, "storage");
			FileStoragePathLegacy = fileStoragePathLegacy;
			string fileStoragePath = Path.Combine(RootPath, "files");
			FileStoragePath = fileStoragePath;
			string streamingAssetsPath = Application.streamingAssetsPath;
			string defaultPackagePath = Path.Combine(streamingAssetsPath, "default.arcpkg");
			DefaultPackagePath = defaultPackagePath;
			string persistentDataPath3 = Application.persistentDataPath;
			string tempPath = Path.Combine(persistentDataPath3, "Temporary");
			TempPath = tempPath;
			string tempImportPath = Path.Combine(TempPath, "import");
			TempImportPath = tempImportPath;
			string persistentDataPath4 = Application.persistentDataPath;
			string checkImportPath = Path.Combine(persistentDataPath4, "Import");
			CheckImportPath = checkImportPath;
		}
	}
	
}