using MoonSharp.Interpreter;

namespace ArcCreate.Utility.Lua
{
	/// <summary>Hook invoked by LuaRunner.RunScript after the common globals are registered and before the script body executes, letting callers inject extra globals or types into the MoonSharp script.</summary>
	public interface IScriptSetup
	{
		/// <summary>Customizes the MoonSharp Script instance (typically by adding globals) before LuaRunner runs the script text.</summary>
		void SetupScript(Script scriptObject);
	}
	
}