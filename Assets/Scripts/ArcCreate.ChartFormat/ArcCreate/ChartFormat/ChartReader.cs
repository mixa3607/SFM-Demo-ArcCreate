using System.Collections.Generic;
using ArcCreate.Utility.Parser;

namespace ArcCreate.ChartFormat
{
	/// <summary>Base chart parser that reads header and event lines, merges referenced charts, and reports accumulated format errors.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
	public abstract class ChartReader
	{
		public int AudioOffset { get; protected set; }
	
		public float TimingPointDensity { get; protected set; } = 1f;
	
		public List<RawEvent> Events { get; private set; }
	
		public List<RawTimingGroup> TimingGroups { get; private set; }
	
		protected string RelativeDirectory { get; set; }
	
		protected string FullPath { get; set; }
	
		protected string Filename { get; set; }
	
		protected IFileAccessWrapper FileAccess { get; set; }
	
		protected HashSet<string> AllIncludes { get; private set; }
	
		protected HashSet<string> AllFragments { get; private set; }
	
		protected int TotalTimingGroup { get; set; }
	
		protected int CurrentTimingGroup { get; set; }
	
		protected List<ChartReader> References { get; }
	
		public ChartReader(IFileAccessWrapper fileAccess, string relativeDirectory, string fullPath, string filename)
		{
			Events = new List<RawEvent>();
			TimingGroups = new List<RawTimingGroup>();
			AllIncludes = new HashSet<string>();
			AllFragments = new HashSet<string>();
			TotalTimingGroup = 1;
			References = new List<ChartReader>();
			Filename = filename;
			FileAccess = fileAccess;
			RelativeDirectory = relativeDirectory;
			FullPath = fullPath;
		}
	
		public Result<ChartFileErrors> Parse()
		{
			List<ChartError> errors = new List<ChartError>();
			TotalTimingGroup = 1;
			CurrentTimingGroup = 0;
	
			TimingGroups.Add(new RawTimingGroup { File = Filename });
			AllIncludes.Add(Filename);
	
			Option<string[]> lines = FileAccess.ReadFileByLines(FullPath);
			if (!lines.HasValue)
			{
				errors.Add(ChartError.Format(RawEventType.Unknown, ChartError.Kind.FileDoesNotExist));
				return new ChartFileErrors(Filename, errors);
			}
	
			string[] fileLines = lines.Value;
			bool inHeader = true;
			for (int lineNumber = 0; lineNumber < fileLines.Length; lineNumber++)
			{
				string line = fileLines[lineNumber].Trim();
				if (inHeader)
				{
					Result<ChartError> result = ParseHeaderLine(line, lineNumber, FullPath, out bool endOfHeader);
					if (result.IsError)
					{
						errors.Add(result.Error);
					}
					if (endOfHeader)
					{
						inHeader = false;
					}
				}
				else
				{
					Result<ChartError> result = ParseLine(line, FullPath, lineNumber);
					if (result.IsError)
					{
						errors.Add(result.Error);
					}
				}
			}
	
			foreach (ChartReader reference in References)
			{
				int baseGroupEvents = 0;
				foreach (RawEvent rawEvent in reference.Events)
				{
					if (rawEvent.TimingGroup == 0)
					{
						baseGroupEvents++;
					}
				}
	
				int removedGroups = 0;
				if (baseGroupEvents <= 1)
				{
					reference.TimingGroups.RemoveAt(0);
					for (int i = reference.Events.Count - 1; i >= 0; i--)
					{
						if (reference.Events[i].TimingGroup == 0)
						{
							reference.Events.RemoveAt(i);
						}
					}
					removedGroups = 1;
				}
	
				foreach (RawEvent rawEvent in reference.Events)
				{
					rawEvent.TimingGroup += TimingGroups.Count - removedGroups;
				}
	
				Events.AddRange(reference.Events);
				TimingGroups.AddRange(reference.TimingGroups);
			}
	
			Result<ChartError> finalValidity = FinalValidity();
			if (finalValidity.IsError)
			{
				errors.Add(finalValidity.Error);
			}
	
			Events.Sort((firstEvent, secondEvent) => firstEvent.Timing.CompareTo(secondEvent.Timing));
	
			if (errors.Count <= 0)
			{
				return Result<ChartFileErrors>.Ok();
			}
	
			return new ChartFileErrors(Filename, errors);
		}
	
		public abstract Result<ChartError> ParseLine(string line, string path, int lineNumber);
	
		public abstract Result<ChartError> ParseHeaderLine(string line, int lineNumber, string path, out bool endOfHeader);
	
		public virtual Result<ChartError> FinalValidity()
		{
			foreach (RawEvent rawEvent in Events)
			{
				if (rawEvent is RawTiming && rawEvent.TimingGroup == 0 && rawEvent.Timing == 0)
				{
					return Result<ChartError>.Ok();
				}
			}
	
			return ChartError.Format(RawEventType.Timing, ChartError.Kind.BaseTimingInvalid);
		}
	
		/// <summary>Marks the given include and fragment paths as already consumed so they are not expanded again.</summary>
		public void BlockReferences(IEnumerable<string> includes, IEnumerable<string> fragments)
		{
			AllIncludes.UnionWith(includes);
			AllFragments.UnionWith(fragments);
		}
	
		public IEnumerable<string> GetReferencedFiles()
		{
			HashSet<string> referencedFiles = new HashSet<string>();
	
			foreach (RawTimingGroup timingGroup in TimingGroups)
			{
				referencedFiles.Add(timingGroup.File);
			}
	
			foreach (RawEvent rawEvent in Events)
			{
				if (!(rawEvent is RawArc arc) || string.IsNullOrWhiteSpace(arc.Sfx) || arc.Sfx == "none")
				{
					continue;
				}
	
				string sfx = arc.Sfx;
				if (sfx.EndsWith("_wav"))
				{
					sfx = sfx.Substring(0, sfx.Length - "_wav".Length) + ".wav";
				}
	
				if (!sfx.EndsWith(".wav"))
				{
					sfx += ".wav";
				}
	
				referencedFiles.Add(sfx);
			}
	
			return referencedFiles;
		}
	}
	
}