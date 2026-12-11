using System;

namespace EmmySharp;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
[AttributeUsage(AttributeTargets.Class)]
public class EmmyGroupAttribute : Attribute
{
	public string GroupName { get; }

	public EmmyGroupAttribute(string groupName)
	{
		GroupName = groupName;
	}
}
