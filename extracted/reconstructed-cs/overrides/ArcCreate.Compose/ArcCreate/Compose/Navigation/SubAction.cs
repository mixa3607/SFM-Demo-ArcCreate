namespace ArcCreate.Compose.Navigation;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class SubAction : IAction
{
	private bool executed;

	private bool forceDisabled;

	public string Id { get; private set; }

	public string FullPath { get; private set; }

	public string CategoryI18nName { get; private set; }

	public string I18nName { get; private set; }

	public bool ShouldDisplayOnContextMenu { get; private set; }

	public bool WasExecuted
	{
		get
		{
			bool result = executed;
			executed = false;
			return result;
		}
	}

	public bool ForceDisabled
	{
		get
		{
			return forceDisabled;
		}
		set
		{
			forceDisabled = value;
			Services.Navigation.RefreshKeybindHint();
		}
	}

	public SubAction(string id, string scopeId, string actionId, bool shouldDisplayOnContextMenu)
	{
		Id = id;
		FullPath = scopeId + "." + actionId + "." + id;
		CategoryI18nName = "Compose.Navigation.Actions." + scopeId + "." + actionId;
		I18nName = "Compose.Navigation.Actions." + FullPath;
		ShouldDisplayOnContextMenu = shouldDisplayOnContextMenu;
	}

	public void Execute()
	{
		executed = true;
	}
}
