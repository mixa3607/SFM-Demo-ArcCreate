namespace ArcCreate.Data
{
	/// <summary>Provides display-string projections for gameplay result values such as Grade.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-33-58-899Z-dc02f354", Notes = 0)]
	public static class ClearResultUtility
	{
		/// <summary>Returns the short display label for a grade, falling back to "D" for D and Unknown.</summary>
		public static string GetText(this Grade grade)
		{
			return grade switch
			{
				Grade.EX => "EX", 
				Grade.EXPlus => "EX+", 
				Grade.A => "A", 
				Grade.AA => "AA", 
				Grade.C => "C", 
				Grade.B => "B", 
				_ => "D", 
			};
		}
	}
	
}