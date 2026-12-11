using System.Collections.Generic;

namespace ArcCreate.Utility.InfiniteScroll
{
	/// <summary>View model describing one entry in an InfiniteScroll list, carrying its cell pool, size, initial collapse state, and nested children.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
	public class CellData
	{
		/// <summary>Instance pool used by InfiniteScroll to spawn and recycle the Cell view for this entry.</summary>
		public Pool<Cell> Pool { get; set; }
	
		/// <summary>Extent of this cell along the scroll axis, forwarded to HierarchyData for layout.</summary>
		public float Size { get; set; }
	
		/// <summary>Initial collapsed state applied to the entry's HierarchyData when added.</summary>
		public bool CollapsedByDefault { get; set; }
	
		/// <summary>Nested entries added as indented children of this cell; null when the entry has no sub-items.</summary>
		public List<CellData> Children { get; set; }
	}
	
}