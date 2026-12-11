using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.History;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class EditTimingGroupProperitesCommand : ICommand
{
	private readonly TimingGroup group;

	private readonly GroupProperties oldProperties;

	private readonly GroupProperties newProperties;

	public string Name { get; private set; }

	public EditTimingGroupProperitesCommand(string name, TimingGroup group, GroupProperties properties)
	{
		this.group = group;
		oldProperties = group.GroupProperties;
		newProperties = properties;
		Name = name;
	}

	public void Execute()
	{
		group.SetGroupProperties(newProperties);
	}

	public void Undo()
	{
		group.SetGroupProperties(oldProperties);
	}
}
