using System.IO;
using UnityEngine;

namespace ArcCreate.Utility.ExternalAssets;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public static class ExternalAssetsCommon
{
	public static readonly string SkinFolderPath;

	static ExternalAssetsCommon()
	{
		string dataPath = Application.dataPath;
		DirectoryInfo directoryInfo = new DirectoryInfo(dataPath);
		DirectoryInfo parent = directoryInfo.Parent;
		string fullName = parent.FullName;
		string skinFolderPath = Path.Combine(fullName, "Skin");
		SkinFolderPath = skinFolderPath;
	}
}
