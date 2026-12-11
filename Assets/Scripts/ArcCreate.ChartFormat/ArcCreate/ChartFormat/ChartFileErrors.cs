using System.Collections.Generic;
using System.Text;

namespace ArcCreate.ChartFormat
{
	/// <summary>Aggregates all ChartError entries produced while parsing a single chart file and renders them as one localized message.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
	public class ChartFileErrors : Error
	{
		/// <summary>Name of the chart file these errors were collected from, used as the File argument in the localized message.</summary>
		public string File { get; private set; }
	
		/// <summary>Individual parse errors gathered from the file; their messages are concatenated line by line in Message.</summary>
		public List<ChartError> Errors { get; private set; }
	
		public override string Message
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (ChartError error in Errors)
				{
					stringBuilder.AppendLine(error.Message);
				}
				Dictionary<string, object> formatArgs = new Dictionary<string, object>();
				formatArgs.Add("File", File);
				formatArgs.Add("Error", stringBuilder);
				return I18n.S("Format.Exception.File", formatArgs);
			}
		}
	
		public ChartFileErrors(string file, List<ChartError> errors)
		{
			File = file;
			Errors = errors;
		}
	}
	
}