using System;

namespace EmmySharp;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public class EmmySharpValue
{
	public string Doc { get; }

	public string Name { get; }

	public string[] Options { get; }

	public Type Type { get; }

	public bool IsStatic { get; }

	public EmmySharpValue(string doc, string name, Type type, string[] options = null, bool isStatic = true)
	{
		Options = options;
		IsStatic = isStatic;
		Doc = doc;
		Name = name;
		Type = type;
	}

	public EmmySharpValue(string name, Type type, string[] options = null, bool isStatic = true)
	{
		IsStatic = isStatic;
		Doc = null;
		Name = name;
		Type = type;
		Options = options;
	}
}
