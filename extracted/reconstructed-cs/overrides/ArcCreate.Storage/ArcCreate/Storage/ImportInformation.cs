namespace ArcCreate.Storage;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-11-628Z-37acabbe", Notes = 0)]
public class ImportInformation
{
	public const string FileName = "index.yml";

	public const string LevelType = "level";

	public const string PackType = "pack";

	public const string CharacterType = "character";

	public string Directory { get; set; }

	public string Identifier { get; set; }

	public string SettingsFile { get; set; }

	public int Version { get; set; }

	public string Type { get; set; }
}
