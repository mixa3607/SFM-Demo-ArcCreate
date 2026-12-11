namespace ArcCreate.Compose.History
{
	/// <summary>Composite ICommand that groups several commands so they are executed and undone together as a single history entry.</summary>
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
	
		/// <summary>Undoes the contained commands in their original execution order (not reversed), mirroring Execute.</summary>
		public void Undo()
		{
			foreach (ICommand command in commands)
			{
				command.Undo();
			}
		}
	}
	
}