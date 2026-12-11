using System.Collections.Generic;

namespace ArcCreate.ChartFormat
{
	/// <summary>Raw event representing a parsed AFF `scenecontrol(...)` line, read by AffChartReader and written back by AffChartFileWriter.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class RawSceneControl : RawEvent
	{
		/// <summary>Name of the scene control handler to invoke (the first argument of the `scenecontrol` line).</summary>
		public string SceneControlTypeName { get; set; }
	
		/// <summary>Ordered control arguments; AffChartReader emits floats for bare numbers and strings for quoted tokens.</summary>
		public List<object> Arguments { get; set; }
	
		public RawSceneControl()
		{
			Length = -1;
		}
	}
	
}