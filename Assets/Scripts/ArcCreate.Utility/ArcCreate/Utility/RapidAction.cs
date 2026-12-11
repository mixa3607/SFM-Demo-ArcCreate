namespace ArcCreate.Utility
{
	/// <summary>Throttles repeated executions by returning true only after a cooldown that shrinks toward a minimum interval on each successful call.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class RapidAction
	{
		/// <summary>Amount subtracted from the cooldown length after each execution, accelerating repeated actions.</summary>
		private readonly int decreaseRate;
	
		/// <summary>Cooldown length in frames applied after the next execution; never drops below 1.</summary>
		private int currentCount;
	
		/// <summary>Remaining frames before the next execution is permitted.</summary>
		private int i;
	
		public RapidAction(int startingCount, int decreaseRate)
		{
			this.decreaseRate = decreaseRate;
			currentCount = startingCount;
			i = 0;
		}
	
		public bool ShouldExecute()
		{
			if (--i > 0)
			{
				return false;
			}
	
			int nextCount = currentCount - decreaseRate;
			currentCount = ((nextCount >= 1) ? nextCount : 1);
			i = currentCount;
			return true;
		}
	}
	
}