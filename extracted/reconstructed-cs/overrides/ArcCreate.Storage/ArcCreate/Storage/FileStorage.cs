using System.Collections.Generic;
using System.IO;
using ArcCreate.Storage.Data;
using UltraLiteDB;

namespace ArcCreate.Storage;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
public class FileStorage
{
	public static string StoragePathLegacy => FileStatics.FileStoragePathLegacy;

	public static string StoragePath => FileStatics.FileStoragePath;

	public static UltraLiteCollection<FileReference> Collection => Database.Current.GetCollection<FileReference>();

	public static void MigrateToNewStorage()
	{
		if (!Directory.Exists(FileStatics.FileStoragePathLegacy))
		{
			return;
		}

		foreach (FileReference file in Collection.Find(Query.All()))
		{
			string sourcePath = Path.Combine(FileStatics.FileStoragePathLegacy, file.RealPath);
			if (!File.Exists(sourcePath))
			{
				sourcePath = Path.Combine(FileStatics.FileStoragePathLegacy, AddDirectoryPrefix(file.RealPath));
			}

			if (File.Exists(sourcePath))
			{
				string destinationPath = Path.Combine(FileStatics.FileStoragePath, file.VirtualPath);
				string destinationDirectory = Path.GetDirectoryName(destinationPath);
				if (!Directory.Exists(destinationDirectory))
				{
					Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));
				}
				File.Copy(sourcePath, destinationPath);
			}
		}

		Collection.Delete(Query.All());
		Directory.Delete(FileStatics.FileStoragePathLegacy, recursive: true);
	}

	private static string AddDirectoryPrefix(string path)
	{
		string firstCharacter = path.Substring(0, 1);
		string secondCharacter = path.Substring(1, 1);
		return Path.Combine(firstCharacter, secondCharacter, path);
	}
}
