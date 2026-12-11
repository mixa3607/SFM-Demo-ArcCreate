using System;
using System.IO;
using System.Linq;
using MoonSharp.Interpreter;
using MoonSharp.Interpreter.Loaders;

namespace ArcCreate.Utility.Lua;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public class ScriptLoader : FileSystemScriptLoader
{
	private readonly string[] paths;

	public ScriptLoader(params string[] paths)
	{
		this.paths = paths.Select((string x) => Path.GetFullPath(x)).ToArray();
		ModulePaths = new string[2] { "?", "?.lua" };
	}

	public override bool ScriptFileExists(string name)
	{
		string[] array = paths;
		for (int i = 0; i < array.Length; i++)
		{
			string text = array[i];
			string path = Path.Combine(text, name);
			string fullPath = Path.GetFullPath(path);
			if (base.ScriptFileExists(fullPath) && fullPath.StartsWith(text))
			{
				return true;
			}
		}
		return false;
	}

	public override object LoadFile(string name, Table context)
	{
		string[] array = paths;
		for (int i = 0; i < array.Length; i++)
		{
			string text = Path.Combine(array[i], name);
			if (File.Exists(text))
			{
				return base.LoadFile(text, context);
			}
		}
		throw new FileNotFoundException(name);
	}
}
