using System.Collections.Generic;
using UltraLiteDB;

namespace ArcCreate.Storage.Data
{
	/// <summary>Level pack storage unit grouping levels by identifier, imported from an .arcpkg index via PackImportInformation and persisted in the PackCollection.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
	public class PackStorage : StorageUnit<PackStorage>
	{
		public struct PackImportInformation
		{
			public string PackName { get; set; }
	
			public string ImagePath { get; set; }
	
			public List<string> LevelIdentifiers { get; set; }
		}
	
		public override string Type => "Pack";
	
		/// <summary>Display name of the pack shown in the pack selector; copied from PackImportInformation.PackName during import.</summary>
		public string PackName { get; set; }
	
		/// <summary>Pack-relative path to the cover image, resolved against the pack directory by StorageUnit.GetRealPath.</summary>
		public string ImagePath { get; set; }
	
		/// <summary>Identifiers of the levels belonging to this pack, persisted and resolved into Levels by StorageData.FetchLevelsForPack.</summary>
		public List<string> LevelIdentifiers { get; set; }
	
		/// <summary>Transient resolved level objects; excluded from Bson persistence and repopulated by StorageData.FetchLevelsForPack.</summary>
		[BsonIgnore]
		public List<LevelStorage> Levels { get; set; }
	
		/// <summary>Rejects packs with a missing name, missing cover image, or no level identifiers, after validating the base storage unit.</summary>
		public override bool ValidateSelf(out string reason)
		{
			if (!base.ValidateSelf(out reason))
			{
				return false;
			}
			if (string.IsNullOrEmpty(PackName))
			{
				reason = "Pack name is empty";
				return false;
			}
			if (string.IsNullOrEmpty(ImagePath))
			{
				reason = "Image path is not defined";
				return false;
			}
			if (LevelIdentifiers != null && LevelIdentifiers.Count > 0)
			{
				reason = null;
				return true;
			}
			reason = "Pack contains no levels";
			return false;
		}
	}
	
}