using System;

namespace EmmySharp
{
	/// <summary>Describes one field or property of a type so EmmySharpBuilder can emit its EmmyLua annotation, doc comment, and static/instance placement.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class EmmySharpValue
	{
		/// <summary>Raw EmmyLua documentation text emitted as leading `---` lines by EmmySharpBuilder.AppendDoc; null when the member has no EmmyDoc attribute.</summary>
		public string Doc { get; }
	
		public string Name { get; }
	
		/// <summary>Allowed string literals from EmmyChoiceAttribute, rendered as a `('a' | 'b')` union in place of plain `string`.</summary>
		public string[] Options { get; }
	
		public Type Type { get; }
	
		/// <summary>Determines whether the member is emitted as a class-level `Type.name = nil` entry or as an instance `---@field`.</summary>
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
	
}