namespace ArcCreate.Compose.History;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class CombinedCommand : ICommand
{
	private readonly ICommand[] commands;

	public string Name { get; private set; }

	public CombinedCommand(string name, params ICommand[] commands)
	{
		Name = name;
		this.commands = commands;
	}

	public void Execute()
	{
		foreach (ICommand command in commands)
		{
			command.Execute();
		}
	}

	public void Undo()
	{
		foreach (ICommand command in commands)
		{
			command.Undo();
		}
	}
}
