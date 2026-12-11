namespace ArcCreate.ChartFormat
{
	/// <summary>Chart event produced by an include(...) directive; AffChartReader emits it and recursively parses the referenced file.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawInclude : RawEvent
	{
		/// <summary>Path of the included chart file, relative to the including chart's directory.</summary>
		public string File { get; set; }
	
		/// <summary>Initializes an include event; Length is fixed to -1 since includes have no source span in the including chart.</summary>
		public RawInclude()
		{
			Length = -1;
		}
	}
	
}