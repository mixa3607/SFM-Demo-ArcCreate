using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Base attribute for decorating editor-action methods with a context predicate that NavigationService polls to enable or disable those actions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public abstract class ContextRequirementAttribute : Attribute, IContextRequirement
	{
		/// <summary>Evaluated by NavigationService on context changes; returning the new value rebuilds keybind hints when it differs from the cached state.</summary>
		public abstract bool CheckRequirement();
	}
	
}