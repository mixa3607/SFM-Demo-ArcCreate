using System;
using System.IO;
using ArcCreate.Utility.Parser;

namespace ArcCreate.ChartFormat
{
	/// <summary>IFileAccessWrapper implementation that reads and writes chart files directly on the local filesystem.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class PhysicalFileAccess : IFileAccessWrapper
	{
		public Uri GetFileUri(string path)
		{
			return new Uri(path);
		}
	
		/// <summary>Returns the file's lines wrapped in Some, or None when the path does not exist.</summary>
		public Option<string[]> ReadFileByLines(string path)
		{
			if (File.Exists(path))
			{
				return Option<string[]>.Some(File.ReadAllLines(path));
			}
			return Option<string[]>.None();
		}
	
		/// <summary>Creates or truncates the file at path and returns a writer for it.</summary>
		public StreamWriter WriteFile(string path)
		{
			FileStream stream = new FileStream(path, FileMode.Create);
			return new StreamWriter(stream);
		}
	}
	
}