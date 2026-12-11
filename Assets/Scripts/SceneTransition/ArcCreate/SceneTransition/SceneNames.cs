namespace ArcCreate.SceneTransition
{
	/// <summary>Central catalog of Unity scene names loaded additively by SceneTransitionManager, including the always-required scenes and the fallback default scene.</summary>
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
	
		/// <summary>Scene loaded as the initial content scene once the required scenes are up (currently the Compose scene).</summary>
		public const string DefaultScene = "Compose";
	
		/// <summary>Scenes that must be loaded at startup before the default scene; empty in this build.</summary>
		public static readonly string[] RequiredScenes;
	
		static SceneNames()
		{
			string[] requiredScenes = new string[0];
			RequiredScenes = requiredScenes;
		}
	}
	
}