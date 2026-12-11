using System.Collections.Generic;
using System.Text;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-35-50-478Z-917168a6", Notes = 0)]
public class ChartFileErrors : Error
{
	public string File { get; private set; }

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
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("File", File);
			dictionary.Add("Error", stringBuilder);
			return I18n.S("Format.Exception.File", dictionary);
		}
	}

	public ChartFileErrors(string file, List<ChartError> errors)
	{
		File = file;
		Errors = errors;
	}
}
