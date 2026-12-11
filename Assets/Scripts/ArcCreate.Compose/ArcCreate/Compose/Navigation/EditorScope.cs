using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Describes a navigation action scope: the owning type, its ID, and the instance whose methods the navigation service invokes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class EditorScope
	{
		/// <summary>Scope type, matched against an action's whitelist to decide whether its actions may execute.</summary>
		public Type Type { get; private set; }
	
		public string Id { get; private set; }
	
		/// <summary>Instance on which the scope's action methods are invoked via reflection.</summary>
		public object Instance { get; private set; }
	
		/// <summary>Localization key prefix derived from the scope name, used as the action category name.</summary>
		public string I18nName { get; private set; }
	
		public EditorScope(Type type, string scopeName, object scopeInstance)
		{
			Type = type;
			Id = scopeName;
			Instance = scopeInstance;
			I18nName = "Compose.Navigation.Actions." + scopeName + ".Name";
		}
	}
	
}