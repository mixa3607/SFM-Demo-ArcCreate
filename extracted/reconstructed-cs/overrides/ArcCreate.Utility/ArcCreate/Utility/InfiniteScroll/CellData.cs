using System.Collections.Generic;

namespace ArcCreate.Utility.InfiniteScroll;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public class CellData
{
	public Pool<Cell> Pool { get; set; }

	public float Size { get; set; }

	public bool CollapsedByDefault { get; set; }

	public List<CellData> Children { get; set; }
}
