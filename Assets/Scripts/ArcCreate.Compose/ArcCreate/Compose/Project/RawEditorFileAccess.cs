using System;
using System.IO;
using ArcCreate.ChartFormat;

namespace ArcCreate.Compose.Project
{
	/// <summary>IFileAccessWrapper that serves the raw-editor's in-memory chart text for the main chart path while delegating all other paths to physical disk access.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class RawEditorFileAccess : IFileAccessWrapper
	{
		/// <summary>Path of the main chart whose contents should be read from the virtual (in-memory) source instead of disk.</summary>
		private readonly string chartPath;
	
		private readonly PhysicalFileAccess physical = new PhysicalFileAccess();
	
		/// <summary>In-memory file access over the unsaved raw chart text currently shown in the editor.</summary>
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
	
		/// <summary>Returns the in-memory lines for the main chart path, falling back to reading the given path from disk.</summary>
		public Option<string[]> ReadFileByLines(string path)
		{
			if (path == chartPath)
			{
				return virt.ReadFileByLines(path);
			}
			return physical.ReadFileByLines(path);
		}
	
		/// <summary>Always throws, since raw-editor file access is read-only and never persists changes directly.</summary>
		public StreamWriter WriteFile(string path)
		{
			NotImplementedException exception = new NotImplementedException();
			throw exception;
		}
	}
	
}