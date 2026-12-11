namespace ArcCreate.Compose.Navigation
{
	/// <summary>Adapts a macro name to IAction, used by NavigationService for composite keybind entries that do not match a registered editor action.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class MacroAction : IAction
	{
		/// <summary>Macro name passed to Services.Macros.RunMacro and also reused as the action id, full path, and i18n name.</summary>
		private readonly string macro;
	
		public string Id => macro;
	
		public string FullPath => macro;
	
		public string CategoryI18nName => macro;
	
		public string I18nName => macro;
	
		public bool ShouldDisplayOnContextMenu => false;
	
		public MacroAction(string macro)
		{
			this.macro = macro;
		}
	
		public void Execute()
		{
			Services.Macros.RunMacro(macro);
		}
	}
	
}