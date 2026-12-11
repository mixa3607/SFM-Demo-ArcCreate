using UnityEngine;

namespace ArcCreate.Utility.Extension
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class VectorExtension
	{
		public static Vector3 Multiply(this Vector3 a, Vector3 b)
		{
			return new Vector3(a.x * b.x, a.y * b.y, a.z * b.z);
		}
	
		public static Vector2 Multiply(this Vector2 a, Vector2 b)
		{
			return new Vector2(a.x * b.x, a.y * b.y);
		}
	
		public static float Dot(this Vector3 a, Vector3 b)
		{
			return a.y * b.y + a.x * b.x + a.z * b.z;
		}
	
		public static bool IsNaN(this Vector3 vec)
		{
			return float.IsNaN(vec.x) || float.IsNaN(vec.y) || float.IsNaN(vec.z);
		}
	}
	
}