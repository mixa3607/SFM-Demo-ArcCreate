using System.Collections.Generic;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Selection;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public static class NoteRaycaster
{
	private static readonly List<Vector3> Vertices;

	private static readonly List<int> Triangles;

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
			Vector3 h = Vector3.Cross(ray.direction, edge2);
			float determinant = Vector3.Dot(edge1, h);
			if (Mathf.Approximately(determinant, 0f))
			{
				continue;
			}

			float inverseDeterminant = 1f / determinant;
			Vector3 s = ray.origin - vertex0;
			float u = Vector3.Dot(s, h) * inverseDeterminant;
			if (u < 0f || u > 1f)
			{
				continue;
			}

			Vector3 q = Vector3.Cross(s, edge1);
			float v = Vector3.Dot(ray.direction, q) * inverseDeterminant;
			if (v < 0f || u + v > 1f)
			{
				continue;
			}

			float t = Vector3.Dot(edge2, q) * inverseDeterminant;
			if (t > Mathf.Epsilon)
			{
				point = ray.origin + ray.direction * t;
				distance = t;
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
