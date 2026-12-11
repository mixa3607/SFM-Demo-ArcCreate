using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ArcCreate.ChartFormat;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
internal class BackupHelper
{
	private readonly string projectPath;

	public BackupHelper(string projectPath)
	{
		this.projectPath = projectPath;
	}

	public void Serialize(int offset, float density, List<(RawTimingGroup groups, IEnumerable<RawEvent> events)> chartData)
	{
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(projectPath);
		string timestamp = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
		string directoryName = Path.GetDirectoryName(projectPath);
		string backupRoot = Path.Combine(directoryName, "." + fileNameWithoutExtension + "_backup");
		ClearBackupRoot(backupRoot);
		string backupDirectory = Path.Combine(backupRoot, timestamp);
		if (!Directory.Exists(backupDirectory))
		{
			Directory.CreateDirectory(backupDirectory);
		}
		PhysicalFileAccess fileAccess = new PhysicalFileAccess();
		ChartSerializer chartSerializer = new ChartSerializer(fileAccess, backupDirectory);
		chartSerializer.Write(offset, density, chartData);
	}

	public void ClearBackupRoot(string dir)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(dir);
		if (!directoryInfo.Exists)
		{
			return;
		}
		List<DirectoryInfo> backups = directoryInfo.GetDirectories().ToList();
		backups.Sort((DirectoryInfo a, DirectoryInfo b) => a.Name.CompareTo(b.Name));
		int backupCount = Settings.BackupCount.Value;
		for (int i = 0; i < backups.Count + 1 - backupCount; i++)
		{
			backups[i].Delete(recursive: true);
		}
	}
}
