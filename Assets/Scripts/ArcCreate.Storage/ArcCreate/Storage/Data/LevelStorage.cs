using ArcCreate.Data;

namespace ArcCreate.Storage.Data
{
	/// <summary>Storage unit representing a playable level, persisted alongside its ProjectSettings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
	public class LevelStorage : StorageUnit<LevelStorage>
	{
		public override string Type => "Level";
	
		/// <summary>Project settings holding the level's charts and metadata; required for the level to be valid.</summary>
		public ProjectSettings Settings { get; set; }
	
		/// <summary>Rejects levels whose settings are missing or whose chart list is empty.</summary>
		public override bool ValidateSelf(out string reason)
		{
			if (base.ValidateSelf(out reason))
			{
				if (Settings == null)
				{
					reason = "Level settings was not defined";
					return false;
				}
	
				if (Settings.Charts != null && Settings.Charts.Count > 0)
				{
					return true;
				}
	
				reason = "Level contains no charts";
				return false;
			}
	
			return false;
		}
	}
	
}