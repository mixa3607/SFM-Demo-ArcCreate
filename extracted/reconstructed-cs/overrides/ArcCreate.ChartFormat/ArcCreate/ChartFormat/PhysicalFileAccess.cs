using System;
using System.IO;
using ArcCreate.Utility.Parser;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
public class PhysicalFileAccess : IFileAccessWrapper
{
	public Uri GetFileUri(string path)
	{
		return new Uri(path);
	}

	public Option<string[]> ReadFileByLines(string path)
	{
		if (File.Exists(path))
		{
			return Option<string[]>.Some(File.ReadAllLines(path));
		}
		return Option<string[]>.None();
	}

	public StreamWriter WriteFile(string path)
	{
		FileStream stream = new FileStream(path, FileMode.Create);
		return new StreamWriter(stream);
	}
}
