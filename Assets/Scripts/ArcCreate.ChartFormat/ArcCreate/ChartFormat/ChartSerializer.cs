using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ArcCreate.ChartFormat
{
	/// <summary>Writes chart timing groups to disk or memory, splitting them by each group's target file via ChartFileWriterFactory.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public class ChartSerializer
	{
		private readonly IFileAccessWrapper fileAccess;
	
		private readonly string directory;
	
		public ChartSerializer(IFileAccessWrapper fileAccess, string directory)
		{
			this.fileAccess = fileAccess;
			this.directory = directory;
		}
	
		/// <summary>Groups the supplied timing groups by their File name and appends each file, skipping a file entirely when any of its groups is not Editable.</summary>
		public void Write(int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
		{
			Dictionary<string, List<(RawTimingGroup, IEnumerable<RawEvent>)>> groupsByFile = new Dictionary<string, List<(RawTimingGroup, IEnumerable<RawEvent>)>>();
			foreach ((RawTimingGroup properties, IEnumerable<RawEvent> events) group in groups)
			{
				string file = group.properties.File;
				if (!groupsByFile.ContainsKey(file))
				{
					groupsByFile.Add(file, new List<(RawTimingGroup, IEnumerable<RawEvent>)>());
				}
				groupsByFile[file].Add(group);
			}
			foreach (KeyValuePair<string, List<(RawTimingGroup, IEnumerable<RawEvent>)>> fileGroups in groupsByFile)
			{
				if (!fileGroups.Value.Any((groupPair) => !groupPair.Item1.Editable))
				{
					string path = Path.Combine(directory, fileGroups.Key);
					StreamWriter stream = fileAccess.WriteFile(path);
					ChartFileWriterFactory.GetWriterFromFilename(fileGroups.Key).Write(stream, audioOffset, density, fileGroups.Value);
				}
			}
		}
	
		public void WriteSingleFile(string file, int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
		{
			IChartFileWriter writerFromFilename = ChartFileWriterFactory.GetWriterFromFilename(file);
			string path = Path.Combine(directory, file);
			StreamWriter stream = fileAccess.WriteFile(path);
			writerFromFilename.Write(stream, audioOffset, density, groups);
		}
	
		public string WriteToString(string file, int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
		{
			IChartFileWriter writerFromFilename = ChartFileWriterFactory.GetWriterFromFilename(file);
			return writerFromFilename.WriteToString(audioOffset, density, groups);
		}
	}
	
}