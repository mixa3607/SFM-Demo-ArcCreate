using System.IO;

namespace ArcCreate.ChartFormat
{
	/// <summary>Chooses the ChartReader implementation for a chart file; it currently supports only AFF charts for any extension.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class ChartReaderFactory
	{
		/// <summary>Creates a reader for a chart addressed by its full path, treating the file name as both the base path and include name.</summary>
		public static ChartReader GetReader(IFileAccessWrapper fileAccess, string fullPath)
		{
			string extension = Path.GetExtension(fullPath);
			string fileName = Path.GetFileName(fullPath);
			return GetReaderFromExtension(fileAccess, extension, "", fullPath, fileName);
		}
	
		/// <summary>Creates a reader for an included file, resolving its full path against the directory of currentPath while passing the include's own relative directory.</summary>
		public static ChartReader GetReader(IFileAccessWrapper fileAccess, string currentPath, string file)
		{
			string extension = Path.GetExtension(file);
			string directoryName = Path.GetDirectoryName(file);
			string directoryName2 = Path.GetDirectoryName(currentPath);
			string fullPath = Path.Combine(directoryName2, file);
			return GetReaderFromExtension(fileAccess, extension, directoryName, fullPath, file);
		}
	
		/// <summary>Dispatches on the extension when choosing a reader; only AFF is implemented, so non-aff inputs also receive an AffChartReader.</summary>
		private static ChartReader GetReaderFromExtension(IFileAccessWrapper fileAccess, string extension, string relativeDirectory, string fullPath, string filename)
		{
			_ = extension == "aff";
			return new AffChartReader(fileAccess, relativeDirectory, fullPath, filename);
		}
	}
	
}