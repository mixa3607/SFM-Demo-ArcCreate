using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-facing singleton (the `Folder` script global) that starts clipboard-style folder definitions via FolderBuilder.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	[EmmySingleton]
	public class Folder
	{
		/// <summary>Environment that ultimately receives the folder node when the builder's Add is called.</summary>
		private readonly MacroLuaEnvironment env;
	
		/// <summary>Lua script defining this folder; forwarded to builders so nodes are tied to their originating script.</summary>
		private readonly Script script;
	
		public Folder(MacroLuaEnvironment env, Script script)
		{
			this.env = env;
			this.script = script;
		}
	
		/// <summary>Creates a FolderBuilder for the given node id, reusing this instance's environment and script.</summary>
		public FolderBuilder New(string id)
		{
			return new FolderBuilder(env, script, id);
		}
	}
	
}