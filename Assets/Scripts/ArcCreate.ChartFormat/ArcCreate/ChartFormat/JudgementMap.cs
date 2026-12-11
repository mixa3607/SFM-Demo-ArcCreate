namespace ArcCreate.ChartFormat
{
	/// <summary>Judgement timing categories, plus the combined Mapped categories used as remap targets in RawTimingGroup.JudgementMaps.</summary>
	public enum JudgementMap
	{
		MissEarly,
		GoodEarly,
		PerfectEarly,
		Max,
		PerfectLate,
		GoodLate,
		MissLate,
		/// <summary>Remap target that stands for both PerfectEarly and PerfectLate when a timing group maps them to the same judgement.</summary>
		PerfectMapped,
		/// <summary>Remap target that stands for both GoodEarly and GoodLate when a timing group maps them to the same judgement.</summary>
		GoodMapped,
		/// <summary>Remap target that stands for both MissEarly and MissLate when a timing group maps them to the same judgement.</summary>
		MissMapped
	}
	
}