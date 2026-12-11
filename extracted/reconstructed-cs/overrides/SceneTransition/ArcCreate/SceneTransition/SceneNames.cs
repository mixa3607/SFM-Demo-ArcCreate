namespace ArcCreate.SceneTransition;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-37-03-113Z-d3ca2229", Notes = 0)]
public static class SceneNames
{
	public const string BootScene = "Boot";

	public const string GreetingScene = "Greeting";

	public const string ComposeScene = "Compose";

	public const string GameplayScene = "Gameplay";

	public const string RemoteScene = "Remote";

	public const string SelectScene = "Select";

	public const string ResultScene = "Result";

	public const string StorageScene = "Storage";

	public const string DefaultScene = "Compose";

	public static readonly string[] RequiredScenes;

	static SceneNames()
	{
		string[] requiredScenes = new string[0];
		RequiredScenes = requiredScenes;
	}
}
