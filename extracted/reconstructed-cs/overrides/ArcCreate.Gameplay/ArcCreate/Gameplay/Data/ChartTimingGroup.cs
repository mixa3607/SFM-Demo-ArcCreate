using System.Collections.Generic;
using ArcCreate.ChartFormat;

namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class ChartTimingGroup
{
	public RawTimingGroup Properties { get; set; }

	public List<Tap> Taps { get; set; }

	public List<Hold> Holds { get; set; }

	public List<Arc> Arcs { get; set; }

	public List<ArcTap> ArcTaps { get; set; }

	public List<TimingEvent> Timings { get; set; }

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
