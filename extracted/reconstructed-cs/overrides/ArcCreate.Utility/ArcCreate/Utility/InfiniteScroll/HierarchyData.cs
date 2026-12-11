namespace ArcCreate.Utility.InfiniteScroll;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 0)]
public class HierarchyData
{
	public int IndexFlat { get; private set; }

	public float Size { get; private set; }

	public int IndentDepth { get; private set; }

	public int ParentIndex { get; private set; }

	public float PositionInRect { get; set; }

	public bool IsCollapsed { get; set; }

	public bool IsVisible { get; set; }

	public bool SecondStageStarted { get; set; }

	public bool IsFullyLoaded { get; set; }

	public float ValueToCenterCell
	{
		get
		{
			float num = Size * 0.5f;
			return num + PositionInRect;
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
