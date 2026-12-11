namespace ArcCreate.ChartFormat
{
	/// <summary>Base DTO for a parsed chart event, carrying timing, timing-group membership, and source-location metadata shared by all event types.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
	public class RawEvent
	{
		/// <summary>Event start time in chart milliseconds.</summary>
		public int Timing { get; set; }
	
		public RawEventType Type { get; set; }
	
		/// <summary>Index of the timing group the event belongs to; 0 is the default group.</summary>
		public int TimingGroup { get; set; }
	
		/// <summary>Source line number the event was parsed from, used for error reporting.</summary>
		public int Line { get; set; }
	
		/// <summary>Character offset within the source line where the event text begins.</summary>
		public int CharacterStart { get; set; }
	
		/// <summary>Character length of the event text in its source line, or -1 when unspecified.</summary>
		public int Length { get; set; } = -1;
	}
	
}