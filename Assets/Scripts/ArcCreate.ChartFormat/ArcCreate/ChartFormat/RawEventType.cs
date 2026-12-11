namespace ArcCreate.ChartFormat
{
	/// <summary>Discriminator identifying which Aff chart construct a parsed line or event represents; produced by AffChartReader and consumed by AffChartFileWriter.</summary>
	public enum RawEventType
	{
		/// <summary>Key/value line in the chart header section, before the terminating "-" line.</summary>
		Header,
		Timing,
		Tap,
		Hold,
		Arc,
		ArcTap,
		Camera,
		/// <summary>Fallback for lines that match no supported event grammar.</summary>
		Unknown,
		/// <summary>"scenecontrol(...)" scripted scene command with optional typed arguments.</summary>
		SceneControl,
		/// <summary>Opening "timinggroup(...) { ... }" block whose settings apply to the enclosed events.</summary>
		TimingGroup,
		/// <summary>Closing "};" line that ends the current timing group block.</summary>
		TimingGroupEnd,
		/// <summary>"include(path)" directive that merges another chart file into this one.</summary>
		Include,
		/// <summary>"fragment(timing, path)" directive that inlines a chart fragment at the given timing.</summary>
		Fragment
	}
	
}