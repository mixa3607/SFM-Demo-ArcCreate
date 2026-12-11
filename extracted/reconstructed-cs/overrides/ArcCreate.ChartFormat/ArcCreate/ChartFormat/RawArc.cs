using System.Collections.Generic;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 1)]
public class RawArc : RawEvent
{
	public int EndTiming { get; set; }

	public float XStart { get; set; }

	public float XEnd { get; set; }

	public string LineType { get; set; }

	public float YStart { get; set; }

	public float YEnd { get; set; }

	public int Color { get; set; }

	public bool IsTrace { get; set; }

	public string Sfx { get; set; }

	public float ArcResolutionMultiplier { get; set; } = 1f;

	public List<RawArcTap> ArcTaps { get; set; }

	public RawArc()
	{
		Length = -1;
	}
}
