using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
[EmmyGroup("Macros")]
[EmmyDoc("Containment of data retuend from user input requests.")]
[MoonSharpUserData]
public class MacroRequest : IRequest
{
	public Dictionary<string, DynValue> Result { get; set; }

	[MoonSharpHidden]
	public bool Complete { get; set; }

	public MacroRequest()
	{
		Result = new Dictionary<string, DynValue>();
	}
}
