namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Timing judgement produced by JudgementResultExtension.CalculateJudgeResult, ordered from earliest to latest offset with Max as the perfect center.</summary>
	public enum JudgementResult
	{
		MissEarly,
		GoodEarly,
		PerfectEarly,
		/// <summary>Perfect hit whose input offset falls within ±25ms of the note timing.</summary>
		Max,
		PerfectLate,
		GoodLate,
		MissLate,
		PerfectMapped,
		GoodMapped,
		MissMapped
	}
	
}