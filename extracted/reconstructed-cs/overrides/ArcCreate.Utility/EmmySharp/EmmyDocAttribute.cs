using System;

namespace EmmySharp;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field)]
public class EmmyDocAttribute : Attribute
{
	public string Documentation { get; }

	public EmmyDocAttribute(string doc)
	{
		Documentation = doc;
	}
}
