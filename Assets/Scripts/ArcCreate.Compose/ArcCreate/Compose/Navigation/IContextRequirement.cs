namespace ArcCreate.Compose.Navigation
{
	/// <summary>Context gate for editor actions that NavigationService polls every frame, rebuilding keybind hints whenever a requirement's state flips.</summary>
	public interface IContextRequirement
	{
		/// <summary>Returns whether the current editor context satisfies this requirement; NavigationService caches and compares the result each frame.</summary>
		bool CheckRequirement();
	}
	
}