using System.Collections.Generic;

namespace ArcCreate.Gameplay.Render;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class ArcDrawCallComparer : IComparer<ArcDrawCall>
{
	public int Compare(ArcDrawCall x, ArcDrawCall y)
	{
		return -x.Depth.CompareTo(y.Depth);
	}
}
