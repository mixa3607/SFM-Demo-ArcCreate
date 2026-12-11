namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Classifies hit timing offsets into JudgementResult tiers and provides category predicates (early, late, miss, good, perfect, max) consumed by gameplay and scoring.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public static class JudgementResultExtension
	{
		public static JudgementResult CalculateJudgeResult(this int inputTime, int trueTime)
		{
			int offset = inputTime - trueTime;
			if (offset >= 100)
			{
				return JudgementResult.MissLate;
			}
	
			if (offset >= 50)
			{
				return JudgementResult.GoodLate;
			}
	
			if (offset >= 25)
			{
				return JudgementResult.PerfectLate;
			}
	
			if (offset >= -25)
			{
				return JudgementResult.Max;
			}
	
			if (offset >= -50)
			{
				return JudgementResult.PerfectEarly;
			}
	
			return offset >= -100 ? JudgementResult.GoodEarly : JudgementResult.MissEarly;
		}
	
		public static JudgementResult CalculateJudgeResult(this int offset)
		{
			if (offset >= 100)
			{
				return JudgementResult.MissLate;
			}
	
			if (offset >= 50)
			{
				return JudgementResult.GoodLate;
			}
	
			if (offset >= 25)
			{
				return JudgementResult.PerfectLate;
			}
	
			if (offset >= -25)
			{
				return JudgementResult.Max;
			}
	
			if (offset >= -50)
			{
				return JudgementResult.PerfectEarly;
			}
	
			return offset >= -100 ? JudgementResult.GoodEarly : JudgementResult.MissEarly;
		}
	
		public static bool IsEarly(this JudgementResult result)
		{
			return result == JudgementResult.GoodEarly || result == JudgementResult.PerfectEarly;
		}
	
		public static bool IsLate(this JudgementResult result)
		{
			return result == JudgementResult.GoodLate || result == JudgementResult.PerfectLate;
		}
	
		public static bool IsMiss(this JudgementResult result)
		{
			return result == JudgementResult.MissEarly
				|| result == JudgementResult.MissLate
				|| result == JudgementResult.MissMapped;
		}
	
		public static bool IsGood(this JudgementResult result)
		{
			return result == JudgementResult.GoodEarly
				|| result == JudgementResult.GoodLate
				|| result == JudgementResult.GoodMapped;
		}
	
		public static bool IsPerfect(this JudgementResult result)
		{
			return result == JudgementResult.PerfectEarly
				|| result == JudgementResult.Max
				|| result == JudgementResult.PerfectLate
				|| result == JudgementResult.PerfectMapped;
		}
	
		public static bool IsMax(this JudgementResult result)
		{
			return result == JudgementResult.Max;
		}
	}
	
}