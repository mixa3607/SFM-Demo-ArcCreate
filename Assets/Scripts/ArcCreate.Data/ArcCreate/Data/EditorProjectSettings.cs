using System.Collections.Generic;

namespace ArcCreate.Data
{
	/// <summary>Project-scoped editor state persisted as ProjectSettings.EditorSettings, remembering the last publishing target and per-key timestamps.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-33-58-899Z-dc02f354", Notes = 0)]
	public class EditorProjectSettings
	{
		public string LastUsedPublisher { get; set; }
	
		public string LastUsedPackageName { get; set; }
	
		public int LastUsedVersionNumber { get; set; }
	
		/// <summary>Editor timestamp markers persisted with the project, grouped by a string key.</summary>
		public Dictionary<string, List<Timestamp>> Timestamps { get; set; }
	}
	
}