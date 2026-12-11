using System;
using System.Collections.Generic;

namespace ArcCreate.Gameplay.Chart;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class BeatlineDisplay
{
	private CachedBisect<Beatline, double> floorPositionSearch;

	private readonly List<Beatline> previousBeatlinesInRange;

	private readonly IBeatlineGenerator generator;

	private readonly Pool<BeatlineBehaviour> beatlinePool;

	public BeatlineDisplay(IBeatlineGenerator generator, Pool<BeatlineBehaviour> beatlinePool)
	{
		floorPositionSearch = new CachedBisect<Beatline, double>(new List<Beatline>(), (Beatline x) => x.FloorPosition);
		previousBeatlinesInRange = new List<Beatline>(32);
		this.generator = generator;
		this.beatlinePool = beatlinePool;
	}

	public List<Beatline> LoadFromTimingGroup(int tgNum, int audioLength)
	{
		beatlinePool.ReturnAll();
		previousBeatlinesInRange.Clear();
		TimingGroup timingGroup = Services.Chart.GetTimingGroup(tgNum);
		List<Beatline> beatlines = new List<Beatline>(generator.Generate(timingGroup, audioLength));
		floorPositionSearch = new CachedBisect<Beatline, double>(beatlines, (Beatline x) => x.FloorPosition);
		return beatlines;
	}

	public void UpdateBeatlines(double floorPosition)
	{
		List<Beatline> beatlines = floorPositionSearch.List;
		if (beatlines.Count == 0)
		{
			return;
		}

		double upperOffset = Math.Abs(ArcFormula.ZToFloorPosition(100f, 0));
		double lowerOffset = Math.Abs(ArcFormula.ZToFloorPosition(53.5f, 0));
		double upper = floorPosition + upperOffset;
		double lower = floorPosition - lowerOffset;
		int index = floorPositionSearch.Bisect(lower);

		for (int i = 0; i < previousBeatlinesInRange.Count; i++)
		{
			Beatline beatline = previousBeatlinesInRange[i];
			if (lower > beatline.FloorPosition || beatline.FloorPosition > upper)
			{
				beatlinePool.Return(beatline.RevokeInstance());
			}
		}

		previousBeatlinesInRange.Clear();

		while (index < floorPositionSearch.List.Count)
		{
			Beatline beatline2 = floorPositionSearch.List[index];
			if (beatline2.FloorPosition > upper)
			{
				break;
			}

			if (!beatline2.IsAssignedInstance)
			{
				beatline2.AssignInstance(beatlinePool.Get());
			}

			beatline2.UpdateInstance(floorPosition);
			previousBeatlinesInRange.Add(beatline2);
			index++;
		}
	}
}
