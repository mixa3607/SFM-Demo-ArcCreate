using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace ArcCreate.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-13-47-050Z-187004a5", Notes = 0)]
public class ProjectSettings
{
	[YamlIgnore]
	public string Path { get; set; }

	public string LastOpenedChartPath { get; set; }

	public List<ChartSettings> Charts { get; set; }

	public EditorProjectSettings EditorSettings { get; set; }

	public ChartSettings GetClosestDifficultyToChart(ChartSettings selectedChart)
	{
		if (selectedChart != null)
		{
			return GetClosestDifficultyToConstant(selectedChart.ChartConstant, selectedChart.ChartPath);
		}
		return Charts[0];
	}

	public ChartSettings GetClosestDifficultyToConstant(double constant, string chartPath)
	{
		double closest = double.MaxValue;
		ChartSettings result = null;
		foreach (ChartSettings chart in Charts)
		{
			double difference = chart.ChartConstant - constant;
			if (closest > difference)
			{
				closest = difference;
				result = chart;
			}
			if (difference == closest && chartPath == chart.ChartPath)
			{
				result = chart;
			}
		}
		return result;
	}
}
