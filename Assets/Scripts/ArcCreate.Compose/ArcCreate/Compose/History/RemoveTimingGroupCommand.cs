using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;

namespace ArcCreate.Compose.History
{
	/// <summary>History command that removes a timing group from the chart and reinserts it on undo.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public class RemoveTimingGroupCommand : ICommand
	{
		/// <summary>Timing group captured at construction so undo can restore the exact same instance.</summary>
		private readonly TimingGroup group;
	
		/// <summary>Localized label displayed for this entry in the history panel.</summary>
		public string Name { get; private set; }
	
		public RemoveTimingGroupCommand(string name, TimingGroup group)
		{
			Name = name;
			this.group = group;
		}
	
		public void Execute()
		{
			IChartControl chart = Services.Gameplay.Chart;
			chart.RemoveTimingGroup(group);
		}
	
		public void Undo()
		{
			IChartControl chart = Services.Gameplay.Chart;
			chart.InsertTimingGroup(group);
		}
	}
	
}