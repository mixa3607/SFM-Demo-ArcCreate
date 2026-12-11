using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Utility.InfiniteScroll
{
	/// <summary>Abstract pooled list entry that InfiniteScroll positions, collapses, and drives through its optional two-stage loading.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public abstract class Cell : MonoBehaviour
	{
		/// <summary>Cached cell rect that InfiniteScroll resizes and positions inside the scroll content.</summary>
		[SerializeField]
		private RectTransform rectTransform;
	
		/// <summary>When set, SetCellDataFully performs a deferred detailed load via LoadCellFully after the initial SetCellData pass.</summary>
		[SerializeField]
		private bool useTwoStagesLoad;
	
		/// <summary>Seconds of scroll look-ahead used by InfiniteScroll to start the second-stage load before the cell enters the viewport.</summary>
		[SerializeField]
		private float predictedLoadTime;
	
		/// <summary>Token source for the in-flight second-stage load; replaced on cancel so recycled cells get a fresh token.</summary>
		private CancellationTokenSource cts = new CancellationTokenSource();
	
		public RectTransform RectTransform => rectTransform;
	
		public CellData CellData { get; set; }
	
		public HierarchyData HierarchyData { get; set; }
	
		public InfiniteScroll Scroll { get; set; }
	
		public float PredictedLoadTime => predictedLoadTime;
	
		/// <summary>Asks the owning InfiniteScroll to toggle this cell's collapse state using its flat hierarchy index.</summary>
		public void ToggleCollapse()
		{
			Scroll.ToggleCollapse(HierarchyData.IndexFlat);
		}
	
		public abstract void SetCellData(CellData cellData);
	
		/// <summary>Cancels any prior second-stage load, awaits the detailed load, then flags the hierarchy entry as fully loaded.</summary>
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
	
		/// <summary>Cancels and disposes the current token source, then creates a new one for a subsequent load.</summary>
		public void CancelLoadCellFully()
		{
			cts.Cancel();
			cts.Dispose();
			cts = new CancellationTokenSource();
		}
	
		/// <summary>Flags the hierarchy entry as fully loaded without starting an async load, e.g. when content is populated synchronously.</summary>
		public void MarkFullyLoaded()
		{
			HierarchyData.IsFullyLoaded = true;
		}
	}
	
}