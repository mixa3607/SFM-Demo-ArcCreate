using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Builds the runtime meshes consumed by VerticalGrid: the world-space grid panel, the lane floor quad, and arbitrary area polygons.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public static class MeshBuilder
	{
		/// <summary>Builds a two-triangle quad spanning the given world-space rect in the XY plane with full 0..1 UV coverage.</summary>
		public static Mesh BuildQuadMeshVertical(Rect worldSpaceRect)
		{
			float xMin = worldSpaceRect.xMin;
			float yMin = worldSpaceRect.yMin;
			float xMax = worldSpaceRect.xMax;
			float yMax = worldSpaceRect.yMax;
			Vector3[] vertices = new Vector3[4]
			{
				new Vector3(xMin, yMin, 0f),
				new Vector3(xMax, yMin, 0f),
				new Vector3(xMax, yMax, 0f),
				new Vector3(xMin, yMax, 0f)
			};
			Vector2[] uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(1f, 1f),
				new Vector2(0f, 1f)
			};
			Mesh mesh = new Mesh();
			mesh.vertices = vertices;
			mesh.uv = uv;
			mesh.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
			return mesh;
		}
	
		/// <summary>Builds a horizontal floor quad between the given X bounds, extruded along Z from -100 up to the playfield plane at 0.</summary>
		public static Mesh BuildQuadMeshLane(float fromX, float toX)
		{
			Vector3[] vertices = new Vector3[4]
			{
				new Vector3(fromX, 0f, -100f),
				new Vector3(toX, 0f, -100f),
				new Vector3(toX, 0f, 0f),
				new Vector3(fromX, 0f, 0f)
			};
			Vector2[] uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(1f, 1f),
				new Vector2(0f, 1f)
			};
			Mesh mesh = new Mesh();
			mesh.vertices = vertices;
			mesh.uv = uv;
			mesh.triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
			return mesh;
		}
	
		/// <summary>Builds a triangle-fan mesh anchored at the first point so any ordered polygon of area vertices can be rendered; UVs are left at zero.</summary>
		public static Mesh BuildGenericVerticalMesh(Vector3[] points)
		{
			Vector2[] uv = new Vector2[points.Length];
			int[] triangles = new int[3 * (points.Length - 2)];
			for (int i = 0; i < points.Length; i++)
			{
				uv[i] = Vector2.zero;
			}
			if (points.Length - 2 > 0)
			{
				for (int j = 0; j < points.Length - 2; j++)
				{
					triangles[3 * j] = 0;
					triangles[3 * j + 1] = j + 1;
					triangles[3 * j + 2] = j + 2;
				}
			}
			Mesh mesh = new Mesh();
			mesh.vertices = points;
			mesh.uv = uv;
			mesh.triangles = triangles;
			return mesh;
		}
	}
	
}