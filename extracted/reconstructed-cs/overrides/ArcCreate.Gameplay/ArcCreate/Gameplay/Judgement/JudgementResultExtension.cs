namespace ArcCreate.Gameplay.Judgement;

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

	public static bool IsEarly(this JudgementResult res)
	{
		return res == JudgementResult.GoodEarly || res == JudgementResult.PerfectEarly;
	}

	public static bool IsLate(this JudgementResult res)
	{
		return res == JudgementResult.GoodLate || res == JudgementResult.PerfectLate;
	}

	public static bool IsMiss(this JudgementResult res)
	{
		return res == JudgementResult.MissEarly
			|| res == JudgementResult.MissLate
			|| res == JudgementResult.MissMapped;
	}

	public static bool IsGood(this JudgementResult res)
	{
		return res == JudgementResult.GoodEarly
			|| res == JudgementResult.GoodLate
			|| res == JudgementResult.GoodMapped;
	}

	public static bool IsPerfect(this JudgementResult res)
	{
		return res == JudgementResult.PerfectEarly
			|| res == JudgementResult.Max
			|| res == JudgementResult.PerfectLate
			|| res == JudgementResult.PerfectMapped;
	}

	public static bool IsMax(this JudgementResult res)
	{
		return res == JudgementResult.Max;
	}
}
