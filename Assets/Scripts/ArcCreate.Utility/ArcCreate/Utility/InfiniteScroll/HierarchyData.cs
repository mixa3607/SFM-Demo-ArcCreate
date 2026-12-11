namespace ArcCreate.Utility.InfiniteScroll
{
	/// <summary>Per-cell layout and visibility state used by InfiniteScroll to build its flat hierarchy grid.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class HierarchyData
	{
		/// <summary>Index of this cell in InfiniteScroll's flattened data/hierarchy lists.</summary>
		public int IndexFlat { get; private set; }
	
		public float Size { get; private set; }
	
		public int IndentDepth { get; private set; }
	
		/// <summary>Flat index of the parent cell, or -1 for a root cell.</summary>
		public int ParentIndex { get; private set; }
	
		/// <summary>Offset along the scroll axis, accumulated from margins, spacing, and visible cell sizes.</summary>
		public float PositionInRect { get; set; }
	
		public bool IsCollapsed { get; set; }
	
		public bool IsVisible { get; set; }
	
		/// <summary>Whether the two-stage async load for this cell has been scheduled.</summary>
		public bool SecondStageStarted { get; set; }
	
		public bool IsFullyLoaded { get; set; }
	
		/// <summary>Scroll-axis coordinate of the cell's center, used to test whether the cell lies in the viewport.</summary>
		public float ValueToCenterCell
		{
			get
			{
				float halfSize = Size * 0.5f;
				return halfSize + PositionInRect;
			}
		}
	
		public HierarchyData(int indexFlat, float size, int indentDepth, int parentIndex)
		{
			Size = size;
			IndexFlat = indexFlat;
			IndentDepth = indentDepth;
			ParentIndex = parentIndex;
		}
	}
	
}