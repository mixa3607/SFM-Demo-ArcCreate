using System;

namespace ArcCreate.Compose.Navigation
{
	/// <summary>Marks an editor action with the scope types it may run under; NavigationService reads it to build the action's whitelist and whitelist-all flag.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class WhitelistScopesAttribute : Attribute
	{
		/// <summary>Scope types under which the action is allowed to execute; empty when the boolean constructor is used.</summary>
		public Type[] Scopes { get; private set; }
	
		/// <summary>Whether the action is allowed in every scope, bypassing the Scopes list.</summary>
		public bool All { get; private set; }
	
		public WhitelistScopesAttribute(params Type[] scopes)
		{
			Scopes = scopes;
			All = false;
		}
	
		public WhitelistScopesAttribute(bool all)
		{
			Type[] noScopes = new Type[0];
			Scopes = noScopes;
			All = all;
		}
	}
	
}