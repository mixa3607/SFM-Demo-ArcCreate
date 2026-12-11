namespace ArcCreate.ChartFormat
{
	/// <summary>A single arctap note embedded inside a RawArc, carrying its timing and optional width multiplier.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawArcTap : RawEvent
	{
		/// <summary>Per-tap visual width multiplier parsed from the optional second [arctap(...)] argument; defaults to 1.</summary>
		public float Width { get; set; } = 1f;
	
		public RawArcTap()
		{
			Length = -1;
		}
	}
	
}