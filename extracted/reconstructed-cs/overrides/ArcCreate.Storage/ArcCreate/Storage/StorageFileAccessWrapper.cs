using System;
using System.IO;
using ArcCreate.ChartFormat;
using ArcCreate.Storage.Data;

namespace ArcCreate.Storage;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 1)]
public class StorageFileAccessWrapper : IFileAccessWrapper
{
	private readonly LevelStorage level;

	public StorageFileAccessWrapper(LevelStorage level)
	{
		this.level = level;
	}

	public Uri GetFileUri(string path)
	{
		Option<string> realPath = level.GetRealPath(path);
		if (!realPath.HasValue)
		{
			return null;
		}
		return new Uri(realPath.Value);
	}

	public Option<string[]> ReadFileByLines(string path)
	{
		Option<string> realPath = level.GetRealPath(path);
		if (realPath.HasValue)
		{
			return Option<string[]>.Some(File.ReadAllLines(realPath.Value));
		}
		return Option<string[]>.None();
	}

	public StreamWriter WriteFile(string path)
	{
		NotImplementedException ex = new NotImplementedException();
		throw ex;
	}
}
