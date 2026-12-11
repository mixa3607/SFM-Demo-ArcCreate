using System;
using System.IO;
using ArcCreate.ChartFormat;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class RawEditorFileAccess : IFileAccessWrapper
{
	private readonly string chartPath;

	private readonly PhysicalFileAccess physical = new PhysicalFileAccess();

	private readonly VirtualFileAccess virt;

	public RawEditorFileAccess(string chartData, string chartPath)
	{
		this.chartPath = chartPath;
		virt = new VirtualFileAccess(chartData);
	}

	public Uri GetFileUri(string path)
	{
		return new Uri(path);
	}

	public Option<string[]> ReadFileByLines(string path)
	{
		if (path == chartPath)
		{
			return virt.ReadFileByLines(path);
		}
		return physical.ReadFileByLines(path);
	}

	public StreamWriter WriteFile(string path)
	{
		NotImplementedException exception = new NotImplementedException();
		throw exception;
	}
}
