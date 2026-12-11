using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[MoonSharpUserData]
[EmmyGroup("Macros")]
public class MacroBuilder
{
	private readonly MacroLuaEnvironment env;

	private readonly Script script;

	private readonly string id;

	private string name;

	private string icon;

	private string parent;

	private DynValue function;

	public MacroBuilder(MacroLuaEnvironment env, Script script, string id)
	{
		this.id = id;
		this.env = env;
		this.script = script;
		name = id;
	}

	[EmmyDoc("Set the macro display name.")]
	public MacroBuilder WithName(string name)
	{
		this.name = name;
		return this;
	}

	[EmmyDoc("Set the display icon display code. Should be a Material icon unicode (example: e1666).")]
	public MacroBuilder WithIcon(string icon)
	{
		this.icon = icon;
		return this;
	}

	[EmmyDoc("Set the parent node. The value should be the id of the parent node.")]
	public MacroBuilder WithParent(string parent)
	{
		this.parent = parent;
		return this;
	}

	[EmmyDoc("Set the macro definition. The value is a function that will be executed every time the macro is run (example: `funcion() ... end`)")]
	public MacroBuilder WithDefinition(DynValue function)
	{
		this.function = function;
		return this;
	}

	[EmmyDoc("Add the macro to the application.")]
	public MacroBuilder Add()
	{
		env.AddNode(parent, id, name, icon, function, script);
		return this;
	}

	[EmmyDoc("Create a new macro builder inheriting the same settings from the current instance")]
	public MacroBuilder New(string id)
	{
		MacroBuilder macroBuilder = new MacroBuilder(env, script, id);
		macroBuilder.name = name;
		macroBuilder.icon = icon;
		macroBuilder.parent = parent;
		macroBuilder.function = function;
		return macroBuilder;
	}
}
