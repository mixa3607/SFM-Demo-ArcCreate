using System;
using System.Collections.Generic;
using System.IO;
using UltraLiteDB;

namespace ArcCreate.Storage.Data
{
	/// <summary>Base LiteDB-backed asset record shared by packs, levels, and characters; each unit lives in its own folder under FileStoragePath/Type/Identifier.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
	public abstract class StorageUnit<T> : IStorageUnit, IEquatable<IStorageUnit> where T : StorageUnit<T>
	{
		/// <summary>LiteDB primary key assigned on insertion.</summary>
		[BsonId]
		public int Id { get; set; }
	
		/// <summary>Unique asset name that also forms the on-disk directory segment beneath the type folder.</summary>
		public string Identifier { get; set; }
	
		public int Version { get; set; }
	
		public DateTime AddedDate { get; set; }
	
		public abstract string Type { get; }
	
		public bool IsDefaultAsset { get; set; }
	
		/// <summary>Recursively removes the asset's storage directory and then its database record.</summary>
		public virtual void Delete()
		{
			string parentDirectory = GetParentDirectory();
			if (Directory.Exists(parentDirectory))
			{
				Directory.Delete(parentDirectory, recursive: true);
			}
			Database.Current.GetCollection<T>().Delete(Id);
		}
	
		/// <summary>Finds another stored unit of the same type sharing this unit's Identifier, used for import conflict detection.</summary>
		public IStorageUnit GetConflictingIdentifier()
		{
			return Database.Current.GetCollection<T>().FindOne(Query.EQ("Identifier", Identifier));
		}
	
		public virtual void Insert()
		{
			Database.Current.GetCollection<T>().Insert((T)this);
		}
	
		public string GetParentDirectory()
		{
			return Path.Combine(FileStatics.FileStoragePath, Type, Identifier);
		}
	
		/// <summary>Resolves a path relative to the unit's directory, returning None if the file does not exist.</summary>
		public Option<string> GetRealPath(string relativePath)
		{
			if (relativePath != null)
			{
				string path = Path.Combine(GetParentDirectory(), relativePath);
				if (File.Exists(path))
				{
					return Option<string>.Some(path);
				}
			}
			return Option<string>.None();
		}
	
		public virtual bool ValidateSelf(out string reason)
		{
			if (string.IsNullOrEmpty(Identifier))
			{
				reason = null;
				return true;
			}
			reason = "Identifier is empty";
			return false;
		}
	
		/// <summary>Units are equal only when both Type and Id match.</summary>
		public bool Equals(IStorageUnit other)
		{
			if (other != null && Type == other.Type)
			{
				return Id == other.Id;
			}
			return false;
		}
	
		public override int GetHashCode()
		{
			return 1916670891 - Id * 1521134295 + EqualityComparer<string>.Default.GetHashCode(Type);
		}
	}
	
}