using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[EmmySingleton]
[EmmyGroup("Macros")]
[MoonSharpUserData]
public class Macro
{
	private readonly MacroLuaEnvironment env;

	private readonly Script script;

	public Macro(MacroLuaEnvironment env, Script script)
	{
		this.env = env;
		this.script = script;
	}

	[EmmyDoc("Create a new macro builder. The id should be unique.")]
	public MacroBuilder New(string id)
	{
		return new MacroBuilder(env, script, id);
	}
}
