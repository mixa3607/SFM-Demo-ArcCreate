using ArcCreate.Gameplay.Chart;

namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public abstract class ArcEvent
{
	private int timingGroup = int.MinValue;

	public int Timing { get; set; }

	public int TimingGroupChangedFrom { get; internal set; } = int.MinValue;

	public int TimingGroup
	{
		get
		{
			return timingGroup;
		}
		set
		{
			if (TimingGroupChangedFrom == int.MinValue)
			{
				TimingGroupChangedFrom = timingGroup;
			}
			timingGroup = value;
		}
	}

	public TimingGroup TimingGroupInstance => Services.Chart.GetTimingGroup(timingGroup);

	public bool NoInput => TimingGroupInstance.GroupProperties.NoInput;

	public bool TimingGroupChanged
	{
		get
		{
			if (TimingGroupChangedFrom == int.MinValue)
			{
				return false;
			}
			return TimingGroupChangedFrom != timingGroup;
		}
	}

	public void ResetTimingGroupChangedFrom()
	{
		TimingGroupChangedFrom = int.MinValue;
	}

	public abstract ArcEvent Clone();

	public virtual void Assign(ArcEvent newValues)
	{
		Timing = newValues.Timing;
		int newTimingGroup = newValues.timingGroup;
		if (TimingGroupChangedFrom == int.MinValue)
		{
			TimingGroupChangedFrom = timingGroup;
		}
		timingGroup = newTimingGroup;
	}
}
