using System;

namespace EmmySharp
{
	/// <summary>Marks a class as a member of a named EmmyLua documentation group that EmmySharpBuilder.AppendGroup emits when building lib.lua.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[AttributeUsage(AttributeTargets.Class)]
	public class EmmyGroupAttribute : Attribute
	{
		/// <summary>Group key matched by EmmySharpBuilder.AppendGroup(string) to decide which types are included.</summary>
		public string GroupName { get; }
	
		public EmmyGroupAttribute(string groupName)
		{
			GroupName = groupName;
		}
	}
	
}