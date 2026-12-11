namespace ArcCreate.ChartFormat
{
	/// <summary>Raw hold (long note) event parsed from a hold(start,end,lane) chart line, carrying an end timing in addition to the inherited start Timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawHold : RawEvent
	{
		/// <summary>Hold release timing in milliseconds; adjusted by fragment offset shifts alongside the inherited Timing.</summary>
		public int EndTiming { get; set; }
	
		/// <summary>Lane position where the hold is placed, parsed from the third hold() argument.</summary>
		public float Lane { get; set; }
	}
	
}