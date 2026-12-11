namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class MacroAction : IAction
{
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
