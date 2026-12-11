using System;

namespace EmmySharp
{
	/// <summary>Marks a string field, property, parameter, or return value with the allowed literal options that EmmySharpBuilder renders as a Lua union type annotation.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class EmmyChoiceAttribute : Attribute
	{
		/// <summary>Literal option strings emitted as the '(... | ...)' type union, or null when no choices are declared.</summary>
		public string[] Values { get; }
	
		public EmmyChoiceAttribute(params string[] values)
		{
			Values = values;
		}
	}
	
}