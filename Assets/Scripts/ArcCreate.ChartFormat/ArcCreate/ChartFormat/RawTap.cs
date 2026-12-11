namespace ArcCreate.ChartFormat
{
	/// <summary>A single tap note parsed from an Aff `(timing,lane)` line, distinguished from holds/arcs by its zero-duration Length sentinel.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawTap : RawEvent
	{
		/// <summary>Horizontal position in lanes; fractional values are preserved and written back with three decimals by the Aff writer.</summary>
		public float Lane { get; set; }
	
		/// <summary>Sets Length to -1 to mark the tap as having no hold duration, overriding the base event's default.</summary>
		public RawTap()
		{
			Length = -1;
		}
	}
	
}