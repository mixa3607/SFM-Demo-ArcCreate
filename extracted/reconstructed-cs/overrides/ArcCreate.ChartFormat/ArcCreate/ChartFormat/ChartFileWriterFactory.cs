using System.IO;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
public class ChartFileWriterFactory
{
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
