using System;
using System.IO;
using System.Linq;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Loaders;

namespace ArcCreate.Utility.Lua
{
	/// <summary>MoonSharp script loader that resolves Lua modules against a set of absolute search directories, rejecting paths that escape their base directory.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public class ScriptLoader : FileSystemScriptLoader
	{
		/// <summary>Absolute search directories, resolved from the constructor arguments, used as module resolution roots.</summary>
		private readonly string[] paths;
	
		public ScriptLoader(params string[] paths)
		{
			this.paths = paths.Select((string x) => Path.GetFullPath(x)).ToArray();
			ModulePaths = new string[2] { "?", "?.lua" };
		}
	
		/// <summary>Returns true only when the resolved script exists and stays within its search directory, preventing path traversal outside the load roots.</summary>
		public override bool ScriptFileExists(string name)
		{
			string[] searchPaths = paths;
			for (int i = 0; i < searchPaths.Length; i++)
			{
				string basePath = searchPaths[i];
				string path = Path.Combine(basePath, name);
				string fullPath = Path.GetFullPath(path);
				if (base.ScriptFileExists(fullPath) && fullPath.StartsWith(basePath))
				{
					return true;
				}
			}
			return false;
		}
	
		public override object LoadFile(string name, Table context)
		{
			string[] searchPaths = paths;
			for (int i = 0; i < searchPaths.Length; i++)
			{
				string candidatePath = Path.Combine(searchPaths[i], name);
				if (File.Exists(candidatePath))
				{
					return base.LoadFile(candidatePath, context);
				}
			}
			throw new FileNotFoundException(name);
		}
	}
	
}