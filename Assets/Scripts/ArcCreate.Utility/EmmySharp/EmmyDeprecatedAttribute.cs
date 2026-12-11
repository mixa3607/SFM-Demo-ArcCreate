using System;

namespace EmmySharp
{
	/// <summary>Marks a member as deprecated; EmmySharpBuilder emits its DeprecationNotice as an '---@deprecated' line in the generated EmmyLua stubs.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
	public class EmmyDeprecatedAttribute : Attribute
	{
		public string DeprecationNotice { get; private set; }
	
		public EmmyDeprecatedAttribute(string deprecationNotice)
		{
			DeprecationNotice = deprecationNotice;
		}
	}
	
}