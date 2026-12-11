using System.IO;
using UnityEngine;

namespace ArcCreate.Utility.ExternalAssets
{
	/// <summary>Shared path provider for external skin assets, used by ExternalAudioClip, ExternalSprite and ExternalTexture to locate override files.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public static class ExternalAssetsCommon
	{
		/// <summary>Absolute path to the "Skin" folder beside the Unity data directory, where per-user asset overrides are stored.</summary>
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
	
}