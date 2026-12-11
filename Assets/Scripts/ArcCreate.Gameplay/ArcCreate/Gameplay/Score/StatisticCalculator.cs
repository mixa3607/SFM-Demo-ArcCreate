namespace ArcCreate.Gameplay.Score
{
	/// <summary>Welford online accumulator for timing offsets, shared with ScoreService to fill PlayResult offset mean and spread.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class StatisticCalculator
	{
		/// <summary>Running sum of squared deviations from the mean (Welford's M2), used for the sample variance.</summary>
		private double m2;
	
		/// <summary>Number of values accumulated since the last Reset.</summary>
		private int count;
	
		/// <summary>Running arithmetic mean of all accumulated values.</summary>
		public double Mean { get; private set; }
	
		/// <summary>Sample variance (M2 divided by count-1, 0 when fewer than two values have been accumulated).</summary>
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
	
		/// <summary>Folds one new value into the running mean and M2 using Welford's incremental update.</summary>
		public void UpdateStatistics(double newValue)
		{
			double delta = newValue - Mean;
			count++;
			double newMean = delta / count + Mean;
			Mean = newMean;
			m2 = (newValue - newMean) * delta + m2;
		}
	
		/// <summary>Clears the accumulator so a new play session starts from zero statistics.</summary>
		public void Reset()
		{
			Mean = 0.0;
			m2 = 0.0;
			count = 0;
		}
	}
	
}