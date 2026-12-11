using System;

namespace EmmySharp;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
public class EmmyChoiceAttribute : Attribute
{
	public string[] Values { get; }

	public EmmyChoiceAttribute(params string[] values)
	{
		Values = values;
	}
}
