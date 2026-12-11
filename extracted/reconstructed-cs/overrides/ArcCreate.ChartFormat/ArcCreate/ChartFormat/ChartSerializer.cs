using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ArcCreate.ChartFormat;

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

	public void Write(int audioOffset, float density, IEnumerable<(RawTimingGroup properties, IEnumerable<RawEvent> events)> groups)
	{
		Dictionary<string, List<(RawTimingGroup, IEnumerable<RawEvent>)>> dictionary = new Dictionary<string, List<(RawTimingGroup, IEnumerable<RawEvent>)>>();
		foreach ((RawTimingGroup properties, IEnumerable<RawEvent> events) group in groups)
		{
			string file = group.properties.File;
			if (!dictionary.ContainsKey(file))
			{
				dictionary.Add(file, new List<(RawTimingGroup, IEnumerable<RawEvent>)>());
			}
			dictionary[file].Add(group);
		}
		foreach (KeyValuePair<string, List<(RawTimingGroup, IEnumerable<RawEvent>)>> item in dictionary)
		{
			if (!item.Value.Any((g) => !g.Item1.Editable))
			{
				string path = Path.Combine(directory, item.Key);
				StreamWriter stream = fileAccess.WriteFile(path);
				ChartFileWriterFactory.GetWriterFromFilename(item.Key).Write(stream, audioOffset, density, item.Value);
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
