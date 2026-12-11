using ArcCreate.Data;
using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Compose.Project
{
	/// <summary>Abstract base for project panel sections that repopulate their controls from the current chart whenever a chart file is loaded.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	public abstract class ChartMetadataUI : MonoBehaviour
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		/// <summary>The chart settings most recently loaded, which subclasses use as the target when writing UI edits back to the project.</summary>
		protected ChartSettings Target { get; private set; }
	
		protected GameplayData GameplayData => gameplayData;
	
		/// <summary>Populates the subclass's controls from the newly loaded chart settings without raising modification events.</summary>
		protected abstract void ApplyChartSettings(ChartSettings chart);
	
		/// <summary>Hooks into the chart file load event so the panel stays in sync when a new chart is opened.</summary>
		protected void Start()
		{
			gameplayData.OnChartFileLoad += OnChartLoad;
		}
	
		private void OnChartLoad()
		{
			ApplyChartSettings(Target = Services.Project.CurrentChart);
		}
	}
	
}