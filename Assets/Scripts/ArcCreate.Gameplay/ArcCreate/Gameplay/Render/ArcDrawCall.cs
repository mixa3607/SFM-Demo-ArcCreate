using UnityEngine;

namespace ArcCreate.Gameplay.Render
{
	/// <summary>Deferred instanced draw command for an arc or trace segment, queued by RenderService and sorted by ArcDrawCallComparer before being submitted.</summary>
	public struct ArcDrawCall
	{
		public Matrix4x4 Matrix;
	
		public Vector4 Color;
	
		/// <summary>Per-instance shader properties: X holds the selected flag (1 or 0) and Y holds the highlight flag for arc calls; Z and W are unused.</summary>
		public Vector4 Properties;
	
		/// <summary>Sort key consumed by ArcDrawCallComparer, which orders draw calls by descending depth before rendering.</summary>
		public float Depth;
	}
	
}