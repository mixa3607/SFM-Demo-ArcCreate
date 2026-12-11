using System.Collections.Generic;
using System.IO;

namespace ArcCreate.ChartFormat
{
	/// <summary>Serializes timing groups and their raw events into a chart format for a target file (e.g. AFF), either directly to a stream or as a string; writers are selected per file by ChartFileWriterFactory and consumed by ChartSerializer.</summary>
	public interface IChartFileWriter
	{
		void Write(StreamWriter stream, int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups);
	
		string WriteToString(int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups);
	}
	
}