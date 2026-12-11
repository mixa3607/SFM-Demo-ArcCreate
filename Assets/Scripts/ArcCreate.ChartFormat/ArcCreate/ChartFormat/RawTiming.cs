namespace ArcCreate.ChartFormat
{
	/// <summary>Parsed `timing(timing,bpm,divisor);` AFF entry that defines the BPM and beat divisor starting at its timing, with Length pinned to -1 because it is instantaneous.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawTiming : RawEvent
	{
		/// <summary>Beats per minute in effect from this timing point until the next timing event.</summary>
		public float Bpm { get; set; }
	
		/// <summary>Beat divisor used for beat/line placement while this timing point is active; the parser rejects negative values.</summary>
		public float Divisor { get; set; }
	
		public RawTiming()
		{
			Length = -1;
		}
	}
	
}