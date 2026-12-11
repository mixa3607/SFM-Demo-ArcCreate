using System;

namespace EmmySharp
{
	/// <summary>Attaches documentation text to a class, method, property, or field so EmmySharpBuilder emits it as EmmyLua `---` comments.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public class EmmyDocAttribute : Attribute
	{
		/// <summary>Raw doc text; EmmySharpBuilder.AppendDoc splits it on newlines and prefixes each line with `---`.</summary>
		public string Documentation { get; }
	
		public EmmyDocAttribute(string doc)
		{
			Documentation = doc;
		}
	}
	
}