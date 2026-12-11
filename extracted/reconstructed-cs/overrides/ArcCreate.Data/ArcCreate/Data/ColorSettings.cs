using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace ArcCreate.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-12-16-576Z-7999e325", Notes = 0)]
public class ColorSettings
{
	public string Trace
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		set;
	}

	public string Shadow
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		set;
	}

	public List<string> Arc
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		set;
	}

	public List<string> ArcLow
	{
		[CompilerGenerated]
		get;
		[CompilerGenerated]
		set;
	}

	public ColorSettings Clone()
	{
		ColorSettings colorSettings = new ColorSettings();
		colorSettings.Trace = Trace;
		colorSettings.Shadow = Shadow;
		colorSettings.Arc = new List<string>(Arc);
		colorSettings.ArcLow = new List<string>(ArcLow);
		return colorSettings;
	}

	public ColorSettings()
	{
		Arc = new List<string>();
		ArcLow = new List<string>();
	}
}
