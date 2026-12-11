using System.Collections.Generic;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Selection
{
	/// <summary>Static utility that hits-tests editable notes' collider meshes against a ray, used by SelectionService to pick notes on screen.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public static class NoteRaycaster
	{
		/// <summary>Reusable scratch buffer for the current note's collider mesh vertices, refilled by GenerateColliderTriangles each test.</summary>
		private static readonly List<Vector3> Vertices;
	
		/// <summary>Reusable scratch buffer of vertex indices (3 per triangle) for the current note's collider mesh.</summary>
		private static readonly List<int> Triangles;
	
		/// <summary>Collects up to hitResults.Length editable notes intersected by the ray, writing hit point, distance and note, and returns the number of hits.</summary>
		public static int Raycast(Ray ray, NoteRaycastHit[] hitResults, int maxDistance)
		{
			IAudioControl audio = Services.Gameplay.Audio;
			int chartTiming = audio.ChartTiming;
			IChartControl chart = Services.Gameplay.Chart;
			int count = 0;
			foreach (Note note in chart.GetRenderingNotes())
			{
				if (count >= hitResults.Length)
				{
					break;
				}
	
				if (note.TimingGroupInstance.GroupProperties.Editable)
				{
					if (RayHitsNote(chartTiming, ray, note, out Vector3 point, out float distance))
					{
						hitResults[count].HitPoint = point;
						hitResults[count].HitDistance = distance;
						hitResults[count].Note = note;
						count++;
					}
				}
			}
	
			return count;
		}
	
		/// <summary>Moller-Trumbore ray-triangle test over the note's collider mesh, returning the first intersection as a world point and ray-parameter distance.</summary>
		private static bool RayHitsNote(int timing, Ray ray, Note note, out Vector3 point, out float distance)
		{
			point = default;
			distance = 0f;
			note.GenerateColliderTriangles(timing, Vertices, Triangles);
			for (int i = 0; i < Triangles.Count / 3; i++)
			{
				Vector3 vertex0 = Vertices[Triangles[i * 3]];
				Vector3 vertex1 = Vertices[Triangles[i * 3 + 1]];
				Vector3 vertex2 = Vertices[Triangles[i * 3 + 2]];
	
				Vector3 edge1 = vertex1 - vertex0;
				Vector3 edge2 = vertex2 - vertex0;
				Vector3 crossRayEdge2 = Vector3.Cross(ray.direction, edge2);
				float determinant = Vector3.Dot(edge1, crossRayEdge2);
				if (Mathf.Approximately(determinant, 0f))
				{
					continue;
				}
	
				float inverseDeterminant = 1f / determinant;
				Vector3 originToVertex = ray.origin - vertex0;
				float barycentricU = Vector3.Dot(originToVertex, crossRayEdge2) * inverseDeterminant;
				if (barycentricU < 0f || barycentricU > 1f)
				{
					continue;
				}
	
				Vector3 crossOriginEdge1 = Vector3.Cross(originToVertex, edge1);
				float barycentricV = Vector3.Dot(ray.direction, crossOriginEdge1) * inverseDeterminant;
				if (barycentricV < 0f || barycentricU + barycentricV > 1f)
				{
					continue;
				}
	
				float rayDistance = Vector3.Dot(edge2, crossOriginEdge1) * inverseDeterminant;
				if (rayDistance > Mathf.Epsilon)
				{
					point = ray.origin + ray.direction * rayDistance;
					distance = rayDistance;
					return true;
				}
			}
	
			return false;
		}
	
		static NoteRaycaster()
		{
			Vertices = new List<Vector3>();
			Triangles = new List<int>();
		}
	}
	
}