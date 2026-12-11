using System.Collections.Generic;
using YamlDotNet.Serialization;

namespace ArcCreate.Data
{
	/// <summary>Root YAML document describing a project: the list of its charts, the last opened chart, and editor preferences.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-13-47-050Z-187004a5", Notes = 0)]
	public class ProjectSettings
	{
		/// <summary>Filesystem path of the project file; excluded from YAML serialization.</summary>
		[YamlIgnore]
		public string Path { get; set; }
	
		/// <summary>Chart path restored on project load so the editor reopens the previously edited difficulty.</summary>
		public string LastOpenedChartPath { get; set; }
	
		/// <summary>All chart entries belonging to this project; must be non-empty for the fallback lookup in GetClosestDifficultyToChart.</summary>
		public List<ChartSettings> Charts { get; set; }
	
		/// <summary>Per-project editor state persisted alongside the chart list.</summary>
		public EditorProjectSettings EditorSettings { get; set; }
	
		/// <summary>Resolves the entry closest to the given chart's constant (matching its path on ties), falling back to the first chart when none is selected.</summary>
		public ChartSettings GetClosestDifficultyToChart(ChartSettings selectedChart)
		{
			if (selectedChart != null)
			{
				return GetClosestDifficultyToConstant(selectedChart.ChartConstant, selectedChart.ChartPath);
			}
			return Charts[0];
		}
	
		/// <summary>Scans all charts for the smallest ChartConstant minus constant offset, preferring the entry with the exact chartPath when offsets tie.</summary>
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
	
}