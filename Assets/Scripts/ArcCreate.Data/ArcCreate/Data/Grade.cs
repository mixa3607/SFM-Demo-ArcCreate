namespace ArcCreate.Data
{
	/// <summary>Score grades for a play result, where each value is the minimum score (out of 10,000,000) required to earn that grade.</summary>
	public enum Grade
	{
		/// <summary>Requires at least 9,900,000 of the 10,000,000 maximum score.</summary>
		EXPlus = 9900000,
		EX = 9800000,
		AA = 9500000,
		A = 9200000,
		B = 8900000,
		C = 8600000,
		D = 0,
		/// <summary>Sentinel used when no result has been recorded yet.</summary>
		Unknown = -1
	}
	
}