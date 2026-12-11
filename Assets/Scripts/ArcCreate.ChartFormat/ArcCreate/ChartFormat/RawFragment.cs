namespace ArcCreate.ChartFormat
{
	/// <summary>AFF event that inlines the events of another chart file starting at Timing, identified by the relative File path.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawFragment : RawEvent
	{
		/// <summary>Path to the fragment chart file, relative to the directory of the file that references it.</summary>
		public string File { get; set; }
	
		/// <summary>Resets Length to -1 because a fragment directive occupies no character span of its own in the source line.</summary>
		public RawFragment()
		{
			Length = -1;
		}
	}
	
}