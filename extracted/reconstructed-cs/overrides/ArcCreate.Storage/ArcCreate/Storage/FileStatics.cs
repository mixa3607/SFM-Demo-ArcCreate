using System.IO;
using UnityEngine;

namespace ArcCreate.Storage;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
public static class FileStatics
{
	public const string Database = "arccreate.litedb";

	public const string EditorDatabase = "arccreate.editor.litedb";

	public const string FileStorageLegacy = "storage";

	public const string FileStorage = "files";

	public const string Level = "level";

	public const string Pack = "pack";

	public const string DefaultPackage = "default.arcpkg";

	public const string Temp = "__temp";

	public static readonly string RootPath;

	public static readonly string EditorDatabasePath;

	public static readonly string DatabasePath;

	public static readonly string FileStoragePathLegacy;

	public static readonly string FileStoragePath;

	public static readonly string DefaultPackagePath;

	public static readonly string TempPath;

	public static readonly string TempImportPath;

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
