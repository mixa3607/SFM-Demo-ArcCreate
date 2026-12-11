using System.IO;

namespace ArcCreate.ChartFormat
{
	/// <summary>Resolves the chart writer implementation used by ChartSerializer to persist timing groups; only the AFF format is currently supported.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
	public class ChartFileWriterFactory
	{
		/// <summary>Maps a chart file path to its writer, always returning AffChartFileWriter because no other format is implemented.</summary>
		public static IChartFileWriter GetWriterFromFilename(string file)
		{
			string extension = Path.GetExtension(file);
			if (extension == "aff")
			{
				return new AffChartFileWriter();
			}
			return new AffChartFileWriter();
		}
	}
	
}