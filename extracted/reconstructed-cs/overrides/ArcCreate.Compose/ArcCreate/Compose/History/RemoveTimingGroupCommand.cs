using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;

namespace ArcCreate.Compose.History;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public class RemoveTimingGroupCommand : ICommand
{
	private readonly TimingGroup group;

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
