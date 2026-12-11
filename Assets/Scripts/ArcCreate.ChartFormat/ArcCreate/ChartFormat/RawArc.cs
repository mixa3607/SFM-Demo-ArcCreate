using System.Collections.Generic;

namespace ArcCreate.ChartFormat
{
	/// <summary>Raw parsed representation of an arc( event, holding start/end timing, endpoint coordinates, and its nested arctaps.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 1)]
	public class RawArc : RawEvent
	{
		/// <summary>End timing in milliseconds; must be greater than or equal to the inherited start Timing.</summary>
		public int EndTiming { get; set; }
	
		public float XStart { get; set; }
	
		public float XEnd { get; set; }
	
		/// <summary>Arc line-shape token from the chart file (e.g. s, b, si) selecting the arc rendering curve.</summary>
		public string LineType { get; set; }
	
		public float YStart { get; set; }
	
		public float YEnd { get; set; }
	
		/// <summary>Arc color index; parser rejects negative values.</summary>
		public int Color { get; set; }
	
		/// <summary>Whether this is a trace arc rendered without hit judgments.</summary>
		public bool IsTrace { get; set; }
	
		public string Sfx { get; set; }
	
		/// <summary>Scales arc tessellation resolution; optional chart value defaulting to 1.</summary>
		public float ArcResolutionMultiplier { get; set; } = 1f;
	
		/// <summary>Nested arctaps associated with this arc, or null when none were specified.</summary>
		public List<RawArcTap> ArcTaps { get; set; }
	
		/// <summary>Initializes an arc with Length = -1 to mark that no raw source text length was recorded.</summary>
		public RawArc()
		{
			Length = -1;
		}
	}
	
}