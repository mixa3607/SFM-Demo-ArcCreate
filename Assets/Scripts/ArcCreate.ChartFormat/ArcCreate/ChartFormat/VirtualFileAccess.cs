using System;
using System.IO;

namespace ArcCreate.ChartFormat
{
	/// <summary>In-memory IFileAccessWrapper that serves pre-supplied chart text as lines instead of touching the real filesystem.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
	public class VirtualFileAccess : IFileAccessWrapper
	{
		private readonly StreamWriter streamWriter;
	
		/// <summary>Chart text split into lines, returned by ReadFileByLines regardless of the requested path.</summary>
		private readonly string[] data;
	
		public VirtualFileAccess(string data)
		{
			string[] lines = data.Split('\n');
			this.data = lines;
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
	
}