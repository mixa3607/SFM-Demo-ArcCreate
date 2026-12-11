namespace ArcCreate.Compose.Navigation
{
	/// <summary>Contract for a navigable navigation command exposing its identity, localization keys, context-menu visibility, and an execution entry point.</summary>
	public interface IAction
	{
		string Id { get; }
	
		/// <summary>Scope-qualified dotted path used as the action's lookup identity when starting it by string.</summary>
		string FullPath { get; }
	
		/// <summary>Localization key of the category under which the action is grouped in menus.</summary>
		string CategoryI18nName { get; }
	
		string I18nName { get; }
	
		bool ShouldDisplayOnContextMenu { get; }
	
		/// <summary>Runs the action, typically via the navigation service or a direct editor method invocation.</summary>
		void Execute();
	}
	
}