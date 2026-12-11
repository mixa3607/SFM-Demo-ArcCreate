namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class TimingEvent : ArcEvent
{
	public double FloorPosition { get; set; }

	public float Bpm { get; set; }

	public float Divisor { get; set; }

	public override ArcEvent Clone()
	{
		TimingEvent timingEvent = new TimingEvent();
		timingEvent.Timing = Timing;
		timingEvent.Bpm = Bpm;
		timingEvent.Divisor = Divisor;
		timingEvent.TimingGroup = TimingGroup;
		return timingEvent;
	}

	public override void Assign(ArcEvent newValues)
	{
		base.Assign(newValues);
		TimingEvent timingEvent = (TimingEvent)newValues;
		Bpm = timingEvent.Bpm;
		Divisor = timingEvent.Divisor;
	}
}
