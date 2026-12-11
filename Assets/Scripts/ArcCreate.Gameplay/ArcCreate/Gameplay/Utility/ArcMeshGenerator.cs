using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Gameplay.Utility
{
	/// <summary>Builds and caches the Unity meshes (segment strip, shadow, and head cap) and collider triangle lists used to render Arc and Trace notes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	public static class ArcMeshGenerator
	{
		private static Mesh cachedTraceShadowMesh;
	
		private static Mesh cachedArcShadowMesh;
	
		private static Mesh cachedTraceMesh;
	
		private static Mesh cachedArcMesh;
	
		private static Mesh cachedTraceHeadMesh;
	
		private static Mesh cachedArcHeadMesh;
	
		/// <summary>Returns the cached segment mesh, using width 0.9 for arcs and 0.15 for traces.</summary>
		public static Mesh GetSegmentMesh(bool isTrace)
		{
			if (!isTrace)
			{
				if (cachedArcMesh == null)
				{
					cachedArcMesh = GenerateMesh(0.9f);
				}
				return cachedArcMesh;
			}
			if (cachedTraceMesh == null)
			{
				cachedTraceMesh = GenerateMesh(0.15f);
			}
			return cachedTraceMesh;
		}
	
		/// <summary>Returns the cached flat shadow mesh, using width 0.9 for arcs and 0.15 for traces.</summary>
		public static Mesh GetShadowMesh(bool isTrace)
		{
			if (!isTrace)
			{
				if (cachedArcShadowMesh == null)
				{
					cachedArcShadowMesh = GenerateShadowMesh(0.9f);
				}
				return cachedArcShadowMesh;
			}
			if (cachedTraceShadowMesh == null)
			{
				cachedTraceShadowMesh = GenerateShadowMesh(0.15f);
			}
			return cachedTraceShadowMesh;
		}
	
		/// <summary>Returns the cached head-cap mesh, using width 0.9 for arcs and 0.15 for traces.</summary>
		public static Mesh GetHeadMesh(bool isTrace)
		{
			if (!isTrace)
			{
				if (cachedArcHeadMesh == null)
				{
					cachedArcHeadMesh = GenerateHeadMesh(0.9f);
				}
				return cachedArcHeadMesh;
			}
			if (cachedTraceHeadMesh == null)
			{
				cachedTraceHeadMesh = GenerateHeadMesh(0.15f);
			}
			return cachedTraceHeadMesh;
		}
	
		/// <summary>Builds a six-vertex quad-strip segment mesh whose total width is the given offset.</summary>
		public static Mesh GenerateMesh(float offset)
		{
			float halfWidth = offset * 0.5f;
			Mesh mesh = new Mesh();
			Vector3[] vertices = new Vector3[6];
			vertices[0] = new Vector3(0f, halfWidth, 0f);
			vertices[1] = new Vector3(0f, halfWidth, 1f);
			vertices[2] = new Vector3(offset, -halfWidth, 1f);
			vertices[3] = new Vector3(offset, -halfWidth, 0f);
			vertices[4] = new Vector3(-offset, -halfWidth, 1f);
			vertices[5] = new Vector3(-offset, -halfWidth, 0f);
			mesh.vertices = vertices;
			mesh.uv = new Vector2[6]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			};
			mesh.triangles = new int[12]
			{
				0, 3, 2, 0, 2, 1, 0, 1, 4, 0,
				4, 5
			};
			return mesh;
		}
	
		public static Mesh GenerateShadowMesh(float offset)
		{
			Mesh mesh = new Mesh();
			Vector3[] vertices = new Vector3[4];
			vertices[0] = new Vector3(offset, 0f, 0f);
			vertices[1] = new Vector3(offset, 0f, 1f);
			vertices[2] = new Vector3(-offset, 0f, 1f);
			vertices[3] = new Vector3(-offset, 0f, 0f);
			mesh.vertices = vertices;
			mesh.uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(0f, 1f),
				new Vector2(1f, 1f),
				new Vector2(1f, 0f)
			};
			mesh.triangles = new int[6] { 0, 1, 3, 1, 2, 3 };
			return mesh;
		}
	
		/// <summary>Builds the four-vertex diamond-shaped head cap placed at the arc endpoint.</summary>
		public static Mesh GenerateHeadMesh(float offset)
		{
			float halfWidth = offset * 0.5f;
			Mesh mesh = new Mesh();
			Vector3[] vertices = new Vector3[4];
			vertices[0] = new Vector3(0f, halfWidth, 0f);
			vertices[1] = new Vector3(offset, -halfWidth, 0f);
			vertices[2] = new Vector3(0f, -halfWidth, offset);
			vertices[3] = new Vector3(-offset, -halfWidth, 0f);
			mesh.vertices = vertices;
			mesh.uv = new Vector2[4]
			{
				new Vector2(0f, 0f),
				new Vector2(1f, 0f),
				new Vector2(1f, 1f),
				new Vector2(1f, 1f)
			};
			mesh.triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
			return mesh;
		}
	
		/// <summary>Rebuilds vertices and triangles as a world-space triangle strip following the arc path, transformed by scl and offset by pos.</summary>
		public static void GenerateColliderTriangles(Arc arc, List<Vector3> vertices, List<int> triangles, Vector3 pos, Vector3 scl)
		{
			vertices.Clear();
			triangles.Clear();
			float width = (arc.IsTrace ? 0.15f : 0.9f);
			float halfWidth = width * 0.5f;
			int segmentCount = Math.Max(1, (int)Math.Ceiling((arc.EndTiming - arc.Timing) / arc.SegmentLength));
			float segmentLength = arc.SegmentLength;
			TimingGroup timingGroup = arc.TimingGroupInstance;
			float startX = arc.XStart * -8.5f + 4.25f;
			float startY = arc.YStart * 4.5f + 1f;
			float startZ = ArcFormula.FloorPositionToZ(arc.FloorPosition, arc.TimingGroup);
			if (!arc.IsFirstArcOfGroup)
			{
				vertices.Add(new Vector3(0f, halfWidth, 0f));
				vertices.Add(new Vector3(width, -halfWidth, 0f));
				vertices.Add(new Vector3(-width, -halfWidth, 0f));
				for (int i = 0; i < segmentCount; i++)
				{
					int roundedTiming = (int)Math.Round((i + 1) * segmentLength + arc.Timing);
					int endTiming = arc.EndTiming;
					float worldX;
					if (roundedTiming < arc.EndTiming)
					{
						endTiming = roundedTiming;
						worldX = arc.WorldXAt(roundedTiming);
					}
					else
					{
						worldX = arc.XEnd * -8.5f + 4.25f;
					}
					float worldY = ((endTiming == arc.EndTiming) ? (arc.YEnd * 4.5f + 1f) : arc.WorldYAt(endTiming));
					double floorPosition = timingGroup.GetFloorPosition(endTiming);
					float z = ArcFormula.FloorPositionToZ(floorPosition, arc.TimingGroup) - startZ;
					float x = worldX - startX;
					float y = worldY - startY;
					vertices.Add(new Vector3(x, y + halfWidth, z));
					vertices.Add(new Vector3(x + width, y - halfWidth, z));
					vertices.Add(new Vector3(x - width, y - halfWidth, z));
					int baseIndex = 3 * i;
					triangles.Add(baseIndex);
					triangles.Add(baseIndex + 1);
					triangles.Add(baseIndex + 4);
					triangles.Add(baseIndex);
					triangles.Add(baseIndex + 4);
					triangles.Add(baseIndex + 3);
					triangles.Add(baseIndex);
					triangles.Add(baseIndex + 3);
					triangles.Add(baseIndex + 2);
					triangles.Add(baseIndex + 2);
					triangles.Add(baseIndex + 3);
					triangles.Add(baseIndex + 5);
				}
			}
			else
			{
				int endTiming = Math.Min(arc.EndTiming, arc.Timing + (int)segmentLength);
				double floorPosition = timingGroup.GetFloorPosition(endTiming);
				float capZ = ((arc.FloorPosition <= floorPosition) ? halfWidth : -halfWidth);
				vertices.Add(new Vector3(0f, -halfWidth, capZ));
				vertices.Add(new Vector3(0f, halfWidth, 0f));
				vertices.Add(new Vector3(width, -halfWidth, 0f));
				vertices.Add(new Vector3(-width, -halfWidth, 0f));
				triangles.Add(0);
				triangles.Add(2);
				triangles.Add(1);
				triangles.Add(0);
				triangles.Add(1);
				triangles.Add(3);
				for (int j = 0; j < segmentCount; j++)
				{
					int roundedTiming = (int)Math.Round((j + 1) * segmentLength + arc.Timing);
					int timing = arc.EndTiming;
					float worldX;
					if (roundedTiming < arc.EndTiming)
					{
						timing = roundedTiming;
						worldX = arc.WorldXAt(roundedTiming);
					}
					else
					{
						worldX = arc.XEnd * -8.5f + 4.25f;
					}
					float worldY = ((timing == arc.EndTiming) ? (arc.YEnd * 4.5f + 1f) : arc.WorldYAt(timing));
					double floorPosition2 = timingGroup.GetFloorPosition(timing);
					float z = ArcFormula.FloorPositionToZ(floorPosition2, arc.TimingGroup) - startZ;
					float x = worldX - startX;
					float y = worldY - startY;
					vertices.Add(new Vector3(x, y + halfWidth, z));
					vertices.Add(new Vector3(x + width, y - halfWidth, z));
					vertices.Add(new Vector3(x - width, y - halfWidth, z));
					int baseIndex = 3 * j;
					triangles.Add(baseIndex + 1);
					triangles.Add(baseIndex + 2);
					triangles.Add(baseIndex + 5);
					triangles.Add(baseIndex + 1);
					triangles.Add(baseIndex + 5);
					triangles.Add(baseIndex + 4);
					triangles.Add(baseIndex + 1);
					triangles.Add(baseIndex + 4);
					triangles.Add(baseIndex + 3);
					triangles.Add(baseIndex + 3);
					triangles.Add(baseIndex + 4);
					triangles.Add(baseIndex + 6);
				}
			}
			for (int k = 0; k < vertices.Count; k++)
			{
				Vector3 vertex = vertices[k];
				vertex.Multiply(scl);
				vertices[k] = vertex + pos;
			}
		}
	}
	
}