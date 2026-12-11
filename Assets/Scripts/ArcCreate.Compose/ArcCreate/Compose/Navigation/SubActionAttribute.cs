using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Marks an EditorAction method as an invocable sub-action, discovered by NavigationService and turned into a SubAction keyed by id under the action's full path.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public class SubActionAttribute : Attribute
	{
		/// <summary>Sub-action identifier appended to the owning action's full path; defaults to the annotated method's name when null.</summary>
		public string Id { get; private set; }
	
		/// <summary>Whether NavigationService lists this sub-action in the context menu.</summary>
		public bool ShouldDisplayOnContextMenu { get; private set; }
	
		/// <summary>Hotkey strings parsed into keybinds for this sub-action, superseded by any override in keybind.yaml.</summary>
		public string[] DefaultHotkeys { get; private set; }
	
		public SubActionAttribute(string id = null, bool shouldDisplayOnContextMenu = true, params string[] defaultHotkeys)
		{
			Id = id;
			ShouldDisplayOnContextMenu = shouldDisplayOnContextMenu;
			DefaultHotkeys = defaultHotkeys;
		}
	}
	
}