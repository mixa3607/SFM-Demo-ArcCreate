using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Utility.InfiniteScroll;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
public abstract class Cell : MonoBehaviour
{
	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private bool useTwoStagesLoad;

	[SerializeField]
	private float predictedLoadTime;

	private CancellationTokenSource cts = new CancellationTokenSource();

	public RectTransform RectTransform => rectTransform;

	public CellData CellData { get; set; }

	public HierarchyData HierarchyData { get; set; }

	public InfiniteScroll Scroll { get; set; }

	public float PredictedLoadTime => predictedLoadTime;

	public void ToggleCollapse()
	{
		Scroll.ToggleCollapse(HierarchyData.IndexFlat);
	}

	public abstract void SetCellData(CellData cellData);

	public async UniTask SetCellDataFully(CellData cellData)
	{
		if (useTwoStagesLoad)
		{
			CancelLoadCellFully();
			await LoadCellFully(cellData, cts.Token);
			HierarchyData.IsFullyLoaded = true;
		}
	}

	public abstract UniTask LoadCellFully(CellData cellData, CancellationToken cancellationToken);

	public void CancelLoadCellFully()
	{
		cts.Cancel();
		cts.Dispose();
		cts = new CancellationTokenSource();
	}

	public void MarkFullyLoaded()
	{
		HierarchyData.IsFullyLoaded = true;
	}
}
