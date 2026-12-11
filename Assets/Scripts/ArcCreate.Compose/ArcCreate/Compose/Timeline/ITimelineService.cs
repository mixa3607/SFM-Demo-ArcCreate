namespace ArcCreate.Compose.Timeline
{
	/// <summary>Read-only viewport state of the timeline, exposed through Services.Timeline so other Compose systems can query the currently visible timing range.</summary>
	public interface ITimelineService
	{
		/// <summary>Leftmost timing (in milliseconds) currently visible in the waveform viewport.</summary>
		int ViewFromTiming { get; }
	
		/// <summary>Rightmost timing (in milliseconds) currently visible in the waveform viewport.</summary>
		int ViewToTiming { get; }
	}
	
}