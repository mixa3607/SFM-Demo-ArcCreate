using System.Collections.Generic;
using ArcCreate.ChartFormat;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Raw timing-group container produced by ArcChart, holding the group's properties and its note/timing event lists until TimingGroup.Load consumes it.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ChartTimingGroup
	{
		/// <summary>Raw timing-group properties (mirror handling, no-input flag, etc.) sourced from the chart file.</summary>
		public RawTimingGroup Properties { get; set; }
	
		public List<Tap> Taps { get; set; }
	
		public List<Hold> Holds { get; set; }
	
		public List<Arc> Arcs { get; set; }
	
		public List<ArcTap> ArcTaps { get; set; }
	
		public List<TimingEvent> Timings { get; set; }
	
		/// <summary>Include and fragment events belonging to this group, retained for reference resolution.</summary>
		public List<ArcEvent> ReferenceEvents { get; set; }
	
		public ChartTimingGroup()
		{
			Taps = new List<Tap>();
			Holds = new List<Hold>();
			Arcs = new List<Arc>();
			ArcTaps = new List<ArcTap>();
			Timings = new List<TimingEvent>();
			ReferenceEvents = new List<ArcEvent>();
		}
	}
	
}