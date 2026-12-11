using System;

namespace EmmySharp
{
	/// <summary>Marks a class as a singleton so EmmySharpBuilder omits the generated `__inst` Lua table for it.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	[AttributeUsage(AttributeTargets.Class)]
	public class EmmySingletonAttribute : Attribute
	{
	    public EmmySingletonAttribute()
	    {
	    }
	}
	
}