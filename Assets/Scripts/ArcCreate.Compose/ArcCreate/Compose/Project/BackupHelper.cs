using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ArcCreate.ChartFormat;

namespace ArcCreate.Compose.Project
{
	/// <summary>Writes timestamped chart backups under the project's hidden ".&lt;name&gt;_backup" folder and prunes the oldest ones via ClearBackupRoot.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	internal class BackupHelper
	{
		private readonly string projectPath;
	
		public BackupHelper(string projectPath)
		{
			this.projectPath = projectPath;
		}
	
		/// <summary>Creates a new timestamped backup directory under the project backup root and serializes the chart into it.</summary>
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
	
		/// <summary>Deletes the oldest timestamp-named backup folders so that at most Settings.BackupCount remain.</summary>
		public void ClearBackupRoot(string dir)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(dir);
			if (!directoryInfo.Exists)
			{
				return;
			}
			List<DirectoryInfo> backups = directoryInfo.GetDirectories().ToList();
			backups.Sort((DirectoryInfo left, DirectoryInfo right) => left.Name.CompareTo(right.Name));
			int backupCount = Settings.BackupCount.Value;
			for (int i = 0; i < backups.Count + 1 - backupCount; i++)
			{
				backups[i].Delete(recursive: true);
			}
		}
	}
	
}