using ArcCreate.Compose.Popups;

namespace ArcCreate.Compose.Project
{
	/// <summary>A single chart validation diagnostic produced by ChartAnalyzer and surfaced through FaultNavigation.</summary>
	public struct ChartFault
	{
		public Severity Severity;
	
		/// <summary>Zero-based line of the offending chart element, or None when the fault has no source location.</summary>
		public Option<int> LineNumber;
	
		/// <summary>Zero-based column where the offending element begins within its line, when known.</summary>
		public Option<int> StartCharPos;
	
		/// <summary>Number of characters spanned by the offending element in the source line, or None when unavailable.</summary>
		public Option<int> Length;
	
		/// <summary>Localized human-readable message explaining the diagnostic.</summary>
		public string Description;
	}
	
}