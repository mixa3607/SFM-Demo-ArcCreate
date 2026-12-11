using UltraLiteDB;

namespace ArcCreate.Storage.Data
{
	/// <summary>UltraLiteDB document mapping a storage-relative virtual path to its physical file path, enumerated by FileStorage during legacy storage migration.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
	public class FileReference
	{
		/// <summary>BsonId key; path relative to the current storage root, used as the copy destination during migration.</summary>
		[BsonId]
		public string VirtualPath { get; set; }
	
		/// <summary>Path relative to the legacy storage root where the physical file currently resides.</summary>
		public string RealPath { get; set; }
	
		public string CorrectHashPath { get; set; }
	}
	
}