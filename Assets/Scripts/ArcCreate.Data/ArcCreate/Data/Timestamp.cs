namespace ArcCreate.Data
{
	/// <summary>A single saved project snapshot entry pairing a timing value with a descriptive message, grouped by project in EditorProjectSettings.Timestamps.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-33-58-899Z-dc02f354", Notes = 1)]
	public class Timestamp
	{
		public int Timing { get; set; }
	
		public string Message { get; set; }
	}
	
}