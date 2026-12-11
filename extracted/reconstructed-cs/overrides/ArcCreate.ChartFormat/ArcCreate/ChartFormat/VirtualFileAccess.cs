using System;
using System.IO;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
public class VirtualFileAccess : IFileAccessWrapper
{
	private readonly StreamWriter streamWriter;

	private readonly string[] data;

	public VirtualFileAccess(string data)
	{
		string[] array = data.Split('\n');
		this.data = array;
	}

	public VirtualFileAccess(Stream stream)
	{
		StreamWriter streamWriter = new StreamWriter(stream);
		this.streamWriter = streamWriter;
	}

	public Uri GetFileUri(string path)
	{
		return new Uri(path);
	}

	public Option<string[]> ReadFileByLines(string path)
	{
		return Option<string[]>.Some(data);
	}

	public StreamWriter WriteFile(string path)
	{
		return streamWriter;
	}
}
