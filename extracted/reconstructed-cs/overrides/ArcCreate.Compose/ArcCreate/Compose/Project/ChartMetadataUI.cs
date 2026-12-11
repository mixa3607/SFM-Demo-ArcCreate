using ArcCreate.Data;
using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Compose.Project;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
public abstract class ChartMetadataUI : MonoBehaviour
{
	[SerializeField]
	private GameplayData gameplayData;

	protected ChartSettings Target { get; private set; }

	protected GameplayData GameplayData => gameplayData;

	protected abstract void ApplyChartSettings(ChartSettings chart);

	protected void Start()
	{
		gameplayData.OnChartFileLoad += OnChartLoad;
	}

	private void OnChartLoad()
	{
		ApplyChartSettings(Target = Services.Project.CurrentChart);
	}
}
