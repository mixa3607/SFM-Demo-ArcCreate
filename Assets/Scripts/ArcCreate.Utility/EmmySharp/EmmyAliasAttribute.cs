using System;

namespace EmmySharp
{
	/// <summary>Overrides the reflected type or member name with Alias when EmmySharpBuilder emits EmmyLua stub classes and functions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public class EmmyAliasAttribute : Attribute
	{
		public string Alias { get; }
	
		public EmmyAliasAttribute(string alias)
		{
			Alias = alias;
		}
	}
	
}