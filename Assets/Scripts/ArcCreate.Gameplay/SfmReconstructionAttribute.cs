using System;

namespace Sfm
{
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface | AttributeTargets.Enum | AttributeTargets.Delegate, Inherited = false)]
	internal sealed class ReconstructionAttribute : Attribute
	{
	    public string Model { get; set; } = string.Empty;
	    public string Run { get; set; } = string.Empty;
	    public int Notes { get; set; }
	}
	
}