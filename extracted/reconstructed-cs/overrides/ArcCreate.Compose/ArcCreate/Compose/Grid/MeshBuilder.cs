using UnityEngine;

namespace ArcCreate.Compose.Grid;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public static class MeshBuilder
{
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
