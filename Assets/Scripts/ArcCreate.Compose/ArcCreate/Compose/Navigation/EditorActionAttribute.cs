using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Marks a method within an EditorScope as a navigation action discovered and registered by NavigationService.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
	public class EditorActionAttribute : Attribute
	{
		/// <summary>Action identifier within its scope; NavigationService falls back to the method name when null.</summary>
		public string Id { get; private set; }
	
		/// <summary>Whether this action is offered in the editor context menu; defaults to true.</summary>
		public bool ShouldDisplayOnContextMenu { get; private set; }
	
		/// <summary>Keybind strings parsed into Keybinds unless overridden by the user's keybind.yaml.</summary>
		public string[] DefaultHotkeys { get; private set; }
	
		public EditorActionAttribute(string id, bool shouldDisplayOnContextMenu = true, params string[] defaultHotkeys)
		{
			Id = id;
			ShouldDisplayOnContextMenu = shouldDisplayOnContextMenu;
			DefaultHotkeys = defaultHotkeys;
		}
	}
	
}