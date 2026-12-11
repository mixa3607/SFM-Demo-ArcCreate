using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Stateless geometry helpers backing vertical grid snapping: point/line proximity, pairwise line intersections, and segment nearest-point queries.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public static class VerticalGridHelper
	{
		/// <summary>Snaps to the nearest precomputed intersection first, then falls back to the nearest point on any line within the squared tolerance.</summary>
		public static Vector2 SnapPoint(List<Line> lines, List<Vector2> cachedIntersections, Vector2 point, float tolerance)
		{
			float toleranceSquared = tolerance * tolerance;
			if (cachedIntersections.Count > 0)
			{
				float bestDistance = float.MaxValue;
				Vector2 result = point;
				bool snapped = false;
				for (int i = 0; i < cachedIntersections.Count; i++)
				{
					Vector2 intersection = cachedIntersections[i];
					float dx = intersection.x - point.x;
					float dy = intersection.y - point.y;
					float distanceSquared = dy * dy + dx * dx;
					if (distanceSquared <= toleranceSquared && bestDistance > distanceSquared)
					{
						bestDistance = distanceSquared;
						result = intersection;
						snapped = true;
					}
				}
				if (snapped)
				{
					return result;
				}
			}
			Vector2 lineSnapResult = point;
			float bestLineDistance = float.MaxValue;
			for (int j = 0; j < lines.Count; j++)
			{
				Line line = lines[j];
				float dxLine = line.End.x - line.Start.x;
				float dyLine = line.End.y - line.Start.y;
				float toStartX = line.Start.x - point.x;
				float toStartY = line.Start.y - point.y;
				float t = (0f - (dyLine * toStartY + dxLine * toStartX)) / (dyLine * dyLine + dxLine * dxLine);
				float closestX;
				float closestY;
				if (t < 0f)
				{
					closestX = line.Start.x;
					closestY = line.Start.y;
				}
				else if (t > 1f)
				{
					closestX = line.End.x;
					closestY = line.End.y;
				}
				else
				{
					closestX = line.End.x * t + line.Start.x * (1f - t);
					closestY = line.End.y * t + line.Start.y * (1f - t);
				}
				float dx = closestX - point.x;
				float dy = closestY - point.y;
				float distanceSquared = dy * dy + dx * dx;
				if (distanceSquared <= toleranceSquared && bestLineDistance > distanceSquared)
				{
					lineSnapResult = new Vector2(closestX, closestY);
					bestLineDistance = distanceSquared;
				}
			}
			return lineSnapResult;
		}
	
		/// <summary>Adds the intersection of every ordered line pair, skipping near-parallel pairs whose cross product is below Mathf.Epsilon.</summary>
		public static List<Vector2> PrecalculateIntersections(List<Line> lines)
		{
			List<Vector2> intersections = new List<Vector2>();
			for (int i = 0; i < lines.Count; i++)
			{
				Line line = lines[i];
				for (int j = 0; j < lines.Count; j++)
				{
					Line otherLine = lines[j];
					float dx1 = line.End.x - line.Start.x;
					float dx2 = otherLine.End.x - otherLine.Start.x;
					float dy1 = line.End.y - line.Start.y;
					float dy2 = otherLine.End.y - otherLine.Start.y;
					float cross = dx1 * dy2 - dy1 * dx2;
					if (Mathf.Epsilon > Mathf.Abs(cross))
					{
						continue;
					}
					float t = ((line.Start.y - otherLine.Start.y) * dx2 - (line.Start.x - otherLine.Start.x) * dy2) / cross;
					float x = t * dx1 + line.Start.x;
					float y = t * dy1 + line.Start.y;
					intersections.Add(new Vector2(x, y));
				}
			}
			return intersections;
		}
	
		public static Vector2 ClosestPointToLine(Line line, Vector2 point)
		{
			float dx = line.End.x - line.Start.x;
			float dy = line.End.y - line.Start.y;
			float toStartX = line.Start.x - point.x;
			float toStartY = line.Start.y - point.y;
			float t = (0f - (dy * toStartY + dx * toStartX)) / (dy * dy + dx * dx);
			if (t < 0f)
			{
				return line.Start;
			}
			if (t > 1f)
			{
				return line.End;
			}
			return new Vector2(line.End.x * t + (1f - t) * line.Start.x, line.End.y * t + (1f - t) * line.Start.y);
		}
	
		/// <summary>Returns false and a zero point when the lines are near-parallel; otherwise outputs the intersection point on firstLine's parameterization.</summary>
		public static bool LinesIntersect(out Vector2 point, Line firstLine, Line secondLine)
		{
			float dx1 = firstLine.End.x - firstLine.Start.x;
			float dy1 = firstLine.End.y - firstLine.Start.y;
			float dx2 = secondLine.End.x - secondLine.Start.x;
			float dy2 = secondLine.End.y - secondLine.Start.y;
			float cross = dx1 * dy2 - dy1 * dx2;
			if (Mathf.Epsilon > Mathf.Abs(cross))
			{
				point = default;
				return false;
			}
			float t = ((firstLine.Start.y - secondLine.Start.y) * dx2 - (firstLine.Start.x - secondLine.Start.x) * dy2) / cross;
			point = new Vector2(t * dx1 + firstLine.Start.x, t * dy1 + firstLine.Start.y);
			return true;
		}
	}
	
}