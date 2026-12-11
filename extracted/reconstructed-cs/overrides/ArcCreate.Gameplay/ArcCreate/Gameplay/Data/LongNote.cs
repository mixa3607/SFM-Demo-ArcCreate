using ArcCreate.Gameplay.Chart;

namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public abstract class LongNote : Note
{
	public int EndTiming { get; set; }

	public double EndFloorPosition { get; set; }

	public double TimeIncrement { get; protected set; }

	public double FirstJudgeTime { get; protected set; }

	public abstract void RecalculateJudgeTimings();

	public override int ComboAt(int timing)
	{
		double firstJudgeTime = FirstJudgeTime;
		if (firstJudgeTime > timing)
		{
			return 0;
		}
		int totalCombo = TotalCombo;
		int combo = (int)((timing - firstJudgeTime) / TimeIncrement) + 1;
		if (combo < 0)
		{
			return 0;
		}
		if (combo <= totalCombo)
		{
			return combo;
		}
		return totalCombo;
	}

	public override void Assign(ArcEvent newValues)
	{
		Timing = newValues.Timing;
		int num = newValues.TimingGroup;
		if (TimingGroupChangedFrom == int.MinValue)
		{
			TimingGroupChangedFrom = TimingGroup;
		}
		TimingGroup = num;
		EndTiming = ((LongNote)newValues).EndTiming;
	}

	public override void RecalculateFloorPosition()
	{
		FloorPosition = TimingGroupInstance.GetFloorPosition(Timing);
		EndFloorPosition = TimingGroupInstance.GetFloorPosition(EndTiming);
	}

	public float EndZPos(double floorPosition)
	{
		double fp = EndFloorPosition - floorPosition;
		return ArcFormula.FloorPositionToZ(fp, TimingGroup);
	}

	protected LongNote()
	{
		TotalCombo = 1;
		TimingGroup = int.MinValue;
		TimingGroupChangedFrom = int.MinValue;
	}
}
