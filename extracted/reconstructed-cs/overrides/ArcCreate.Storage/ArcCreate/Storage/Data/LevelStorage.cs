using ArcCreate.Data;

namespace ArcCreate.Storage.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
public class LevelStorage : StorageUnit<LevelStorage>
{
	public override string Type => "Level";

	public ProjectSettings Settings { get; set; }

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
