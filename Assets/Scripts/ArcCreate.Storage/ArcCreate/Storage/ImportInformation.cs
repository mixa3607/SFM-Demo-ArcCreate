namespace ArcCreate.Storage
{
	/// <summary>Entry in a package's index.yml describing one importable asset, its settings file, and how to deserialize it into an IStorageUnit.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
	public class ImportInformation
	{
		/// <summary>Name of the index file expected at the root of an imported package.</summary>
		public const string FileName = "index.yml";
	
		/// <summary>Type discriminator selecting LevelStorage during import.</summary>
		public const string LevelType = "level";
	
		/// <summary>Type discriminator selecting PackStorage during import.</summary>
		public const string PackType = "pack";
	
		/// <summary>Type discriminator selecting CharacterStorage during import.</summary>
		public const string CharacterType = "character";
	
		/// <summary>Subfolder inside the package that holds this asset's files.</summary>
		public string Directory { get; set; }
	
		/// <summary>Package-unique asset ID, used to detect duplicates and conflicts with existing storage units.</summary>
		public string Identifier { get; set; }
	
		/// <summary>Settings file name, relative to Directory, deserialized into the asset settings.</summary>
		public string SettingsFile { get; set; }
	
		/// <summary>Asset version compared against an existing unit's version; the higher version wins import conflicts.</summary>
		public int Version { get; set; }
	
		/// <summary>One of LevelType, PackType, or CharacterType, choosing which storage unit class is instantiated.</summary>
		public string Type { get; set; }
	}
	
}