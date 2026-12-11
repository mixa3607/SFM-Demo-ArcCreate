using System;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public abstract class ContextRequirementAttribute : Attribute, IContextRequirement
{
	public abstract bool CheckRequirement();
}
