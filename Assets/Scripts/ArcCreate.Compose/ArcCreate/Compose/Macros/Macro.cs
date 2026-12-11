using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-exposed entry point registered as the `Macro` global, creating MacroBuilder instances bound to the shared environment and script.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[EmmySingleton]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class Macro
	{
		/// <summary>Environment that owns the macro tree and receives every builder's node on Add().</summary>
		private readonly MacroLuaEnvironment env;
	
		/// <summary>Lua script state in which the macro definition functions are created and later executed.</summary>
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
	
}