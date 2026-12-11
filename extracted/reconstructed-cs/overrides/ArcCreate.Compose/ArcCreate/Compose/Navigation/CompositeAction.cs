using System.Collections.Generic;

namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class CompositeAction : IAction
{
	private readonly List<IAction> actions;

	public string Id { get; private set; }

	public string FullPath => Id;

	public string CategoryI18nName => null;

	public string I18nName => null;

	public bool ShouldDisplayOnContextMenu => false;

	public CompositeAction(string id, List<IAction> actions)
	{
		Id = id;
		this.actions = actions;
	}

	public void Execute()
	{
		Services.Navigation.StartActionsInSequence(actions);
	}
}
