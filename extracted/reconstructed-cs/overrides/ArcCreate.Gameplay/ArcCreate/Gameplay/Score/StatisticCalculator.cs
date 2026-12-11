namespace ArcCreate.Gameplay.Score;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class StatisticCalculator
{
	private double m2;

	private int count;

	public double Mean { get; private set; }

	public double StandardDeviation
	{
		get
		{
			if (count > 1)
			{
				return m2 / (count - 1);
			}
			return 0.0;
		}
	}

	public void UpdateStatistics(double newValue)
	{
		double delta = newValue - Mean;
		count++;
		double newMean = delta / count + Mean;
		Mean = newMean;
		m2 = (newValue - newMean) * delta + m2;
	}

	public void Reset()
	{
		Mean = 0.0;
		m2 = 0.0;
		count = 0;
	}
}
