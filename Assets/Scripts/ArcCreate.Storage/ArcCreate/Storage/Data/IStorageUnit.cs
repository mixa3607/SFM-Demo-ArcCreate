using System;

namespace ArcCreate.Storage.Data
{
	/// <summary>Contract for an imported asset record persisted in the UltraLiteDB storage, implemented by StorageUnit&lt;T&gt; and consumed by FileImportManager during package import.</summary>
	public interface IStorageUnit : IEquatable<IStorageUnit>
	{
		int Id { get; set; }
	
		/// <summary>Unique in-package identifier used to detect conflicting imports.</summary>
		string Identifier { get; set; }
	
		int Version { get; set; }
	
		/// <summary>True when this unit was imported from the bundled default package rather than a user package.</summary>
		bool IsDefaultAsset { get; set; }
	
		DateTime AddedDate { get; set; }
	
		/// <summary>Asset category (e.g. "level", "pack", "character") used as the storage subdirectory name and for import dispatch.</summary>
		string Type { get; }
	
		void Insert();
	
		void Delete();
	
		/// <summary>Returns the already-stored unit sharing this unit's Identifier, or null when the identifier is free.</summary>
		IStorageUnit GetConflictingIdentifier();
	
		/// <summary>Checks that the unit's fields are importable; returns false and populates reason when the package entry should be skipped.</summary>
		bool ValidateSelf(out string reason);
	
		/// <summary>Returns the per-asset directory FileStoragePath/Type/Identifier where its files are stored.</summary>
		string GetParentDirectory();
	
		/// <summary>Resolves a package-relative path against GetParentDirectory, returning None when the file does not exist.</summary>
		Option<string> GetRealPath(string relativePath);
	}
	
}