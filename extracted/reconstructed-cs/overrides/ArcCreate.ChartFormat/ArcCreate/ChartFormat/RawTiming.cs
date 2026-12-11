namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
public class RawTiming : RawEvent
{
	public float Bpm { get; set; }

	public float Divisor { get; set; }

	public RawTiming()
	{
		Length = -1;
	}
}
