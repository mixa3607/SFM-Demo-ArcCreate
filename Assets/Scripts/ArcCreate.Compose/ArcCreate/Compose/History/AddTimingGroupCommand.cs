using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;

namespace ArcCreate.Compose.History
{
	/// <summary>Undoable chart-history command that inserts a timing group on execute and removes it on undo.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class AddTimingGroupCommand : ICommand
	{
		private readonly TimingGroup group;
	
		public string Name { get; private set; }
	
		public AddTimingGroupCommand(string name, TimingGroup group)
		{
			Name = name;
			this.group = group;
		}
	
		/// <summary>Inserts the timing group into the gameplay chart.</summary>
		public void Execute()
		{
			Services.Gameplay.Chart.InsertTimingGroup(group);
		}
	
		/// <summary>Removes the inserted timing group from the gameplay chart.</summary>
		public void Undo()
		{
			Services.Gameplay.Chart.RemoveTimingGroup(group);
		}
	}
	
}