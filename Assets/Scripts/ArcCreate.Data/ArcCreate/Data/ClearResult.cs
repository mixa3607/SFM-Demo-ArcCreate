namespace ArcCreate.Data
{
	/// <summary>Overall chart clear outcome, ranked from Fail up to Max; computed by PlayResult.ClearResult from gauge, combo, and judgment counts.</summary>
	public enum ClearResult
	{
		/// <summary>No play recorded, e.g. a chart with zero notes.</summary>
		Unknown = -1,
		/// <summary>Gauge did not exceed the stage's clear requirement.</summary>
		Fail = 0,
		/// <summary>Gauge passed, but not every note was hit or maxed.</summary>
		Clear = 10,
		/// <summary>Every note was hit (max combo equals note count) but accuracy was below all-good.</summary>
		FullCombo = 20,
		AllGood = 21,
		/// <summary>Every note was judged Perfect or better, but not all were Max judgments.</summary>
		AllPerfect = 22,
		/// <summary>Every note received the highest Max judgment.</summary>
		Max = 23
	}
	
}