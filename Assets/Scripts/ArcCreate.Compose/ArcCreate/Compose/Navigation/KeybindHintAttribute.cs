using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Marks an editor action method with display-hint settings that NavigationService applies to the keybinds it registers for that action or its sub-actions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class KeybindHintAttribute : Attribute
	{
		/// <summary>Sort weight for hint list ordering; higher values are shown first by NavigationService.</summary>
		public int Priority { get; set; }
	
		/// <summary>When set, NavigationService omits this action's keybinds from the on-screen hint list.</summary>
		public bool Exclude { get; set; }
	
		/// <summary>Id of the SubAction this hint targets; null or empty targets the action itself.</summary>
		public string SubActionId { get; private set; }
	
		public KeybindHintAttribute(string subActionId = null)
		{
			SubActionId = subActionId;
		}
	}
	
}