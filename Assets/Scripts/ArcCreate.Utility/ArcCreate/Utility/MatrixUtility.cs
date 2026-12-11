using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>Provides a shear matrix builder for transforming vertices along an arbitrary direction.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class MatrixUtility
	{
		/// <summary>Builds a 4x4 shear matrix whose third column encodes the direction, leaving the homogeneous row unchanged.</summary>
		public static Matrix4x4 Shear(Vector3 dir)
		{
			Vector4 column0 = new Vector4(1f, 0f, 0f, 0f);
			Vector4 column1 = new Vector4(0f, 1f, 0f, 0f);
			Vector4 column2 = new Vector4(dir.x, dir.y, dir.z, 0f);
			Vector4 column3 = new Vector4(0f, 0f, 0f, 1f);
			return new Matrix4x4(column0, column1, column2, column3);
		}
	}
	
}