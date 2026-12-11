using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EmmyGroup("Macros")]
	[EmmyDoc("Containment of data retuend from user input requests.")]
	[MoonSharpUserData]
	public class MacroRequest : IRequest
	{
		/// <summary>Named values (e.g. "lane", "x", "y", "xy", "timing") populated by MacroService once the request completes, exposed to Lua as the request result.</summary>
		public Dictionary<string, DynValue> Result { get; set; }
	
		/// <summary>Whether the pending user-input request has been fulfilled; hidden from Lua and used by MacroLuaEnvironment to resume the waiting macro.</summary>
		[MoonSharpHidden]
		public bool Complete { get; set; }
	
		public MacroRequest()
		{
			Result = new Dictionary<string, DynValue>();
		}
	}
	
}