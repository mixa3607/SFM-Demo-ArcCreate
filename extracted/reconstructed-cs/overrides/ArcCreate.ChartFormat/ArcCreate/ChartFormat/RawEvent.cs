namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
public class RawEvent
{
	public int Timing { get; set; }

	public RawEventType Type { get; set; }

	public int TimingGroup { get; set; }

	public int Line { get; set; }

	public int CharacterStart { get; set; }

	public int Length { get; set; } = -1;
}
