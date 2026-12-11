using System;
using System.IO;

namespace ArcCreate.ChartFormat
{
	/// <summary>Abstraction over file storage used by chart readers and serializers, implemented for on-disk files by PhysicalFileAccess and for in-memory data by VirtualFileAccess.</summary>
	public interface IFileAccessWrapper
	{
		/// <summary>Resolves the given chart-relative path into a URI for loading referenced assets.</summary>
		Uri GetFileUri(string path);
	
		/// <summary>Reads the file as lines, returning None when the underlying file does not exist.</summary>
		Option<string[]> ReadFileByLines(string path);
	
		/// <summary>Opens the path for writing (creating or truncating it) and returns the writer owned by the implementation.</summary>
		StreamWriter WriteFile(string path);
	}
	
}