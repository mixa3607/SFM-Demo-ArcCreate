using System.IO;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
public class ChartReaderFactory
{
	public static ChartReader GetReader(IFileAccessWrapper fileAccess, string fullPath)
	{
		string extension = Path.GetExtension(fullPath);
		string fileName = Path.GetFileName(fullPath);
		return GetReaderFromExtension(fileAccess, extension, "", fullPath, fileName);
	}

	public static ChartReader GetReader(IFileAccessWrapper fileAccess, string currentPath, string file)
	{
		string extension = Path.GetExtension(file);
		string directoryName = Path.GetDirectoryName(file);
		string directoryName2 = Path.GetDirectoryName(currentPath);
		string fullPath = Path.Combine(directoryName2, file);
		return GetReaderFromExtension(fileAccess, extension, directoryName, fullPath, file);
	}

	private static ChartReader GetReaderFromExtension(IFileAccessWrapper fileAccess, string extension, string relativeDirectory, string fullPath, string filename)
	{
		_ = extension == "aff";
		return new AffChartReader(fileAccess, relativeDirectory, fullPath, filename);
	}
}
