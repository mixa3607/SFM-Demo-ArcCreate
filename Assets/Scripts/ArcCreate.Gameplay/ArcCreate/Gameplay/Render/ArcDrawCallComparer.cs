using System.Collections.Generic;

namespace ArcCreate.Gameplay.Render
{
	/// <summary>Orders arc draw calls by descending Depth so that far arcs are batched and drawn before near ones (back-to-front painter ordering).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ArcDrawCallComparer : IComparer<ArcDrawCall>
	{
		/// <summary>Returns a reversed Depth comparison, placing larger (farther) depths first in the sorted draw list.</summary>
		public int Compare(ArcDrawCall x, ArcDrawCall y)
		{
			return -x.Depth.CompareTo(y.Depth);
		}
	}
	
}