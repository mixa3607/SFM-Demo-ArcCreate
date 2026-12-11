namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class IncludeEvent : ArcEvent
{
	public string File { get; set; }

	public override ArcEvent Clone()
	{
		return new IncludeEvent
		{
			Timing = Timing,
			TimingGroup = TimingGroup,
			File = File
		};
	}
}
