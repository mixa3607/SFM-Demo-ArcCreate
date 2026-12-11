using ArcCreate.Gameplay.Chart;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Precomputed render segment produced by Arc.RebuildSegments, holding start/end positions, floor positions and clip progress for one slice of an arc.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public struct ArcSegmentData
	{
		public int Timing;
	
		public int EndTiming;
	
		public int TimingGroup;
	
		public Vector3 StartPosition;
	
		public Vector3 EndPosition;
	
		/// <summary>Chart-wide floor position of the segment start, used to project depth-corrected Z when rendering.</summary>
		public double FloorPosition;
	
		public double EndFloorPosition;
	
		/// <summary>Clip progress written by Arc.UpdateSegmentsAndArcCap: 0 = unclipped, 1 = fully passed, in-between values position the visible segment midpoint.</summary>
		public float From;
	
		public float CalculateZPos(double currentFloorPosition)
		{
			return ArcFormula.FloorPositionToZ(FloorPosition - currentFloorPosition, TimingGroup);
		}
	
		public float CalculateEndZPos(double currentFloorPosition)
		{
			return ArcFormula.FloorPositionToZ(EndFloorPosition - currentFloorPosition, TimingGroup);
		}
	
		/// <summary>Builds the segment transform and zeroed shadow matrix for a normal arc slice, interpolating the midpoint by From.</summary>
		public (Matrix4x4, Matrix4x4, Vector4) GetMatrices(double floorPosition, Vector3 fallDirection, float baseZ, float baseY)
		{
			float startZ = ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
			float endZ = ArcFormula.FloorPositionToZ(EndFloorPosition - floorPosition, TimingGroup);
	
			float startOffset = startZ - baseZ;
			float endOffset = endZ - baseZ;
	
			float startX = startOffset * fallDirection.x + StartPosition.x;
			float startY = startOffset * fallDirection.y + StartPosition.y;
			float startZPos = startOffset * fallDirection.z + StartPosition.z;
			float endX = endOffset * fallDirection.x + EndPosition.x;
			float endY = endOffset * fallDirection.y + EndPosition.y;
			float endZPos = endOffset * fallDirection.z + EndPosition.z;
	
			float from = From;
			float midX = startX + (endX - startX) * from;
			float midY = startY + (endY - startY) * from;
			float midZ = startZPos + (endZPos - startZPos) * from;
	
			Vector4 column3 = new Vector4(midX, midY, midZ, 1f);
			Vector4 column2 = new Vector4(endX - midX, endY - midY, endZPos - midZ, 0f);
			Vector4 column1 = new Vector4(0f, 1f, 0f, 0f);
			Vector4 column0 = new Vector4(1f, 0f, 0f, 0f);
			Matrix4x4 startMatrix = new Matrix4x4(column0, column1, column2, column3);
	
			Vector4 secondColumn3 = new Vector4(midX, 0f - baseY, midZ, 1f);
			Vector4 secondColumn2 = new Vector4(endX - midX, 0f, endZPos - midZ, 0f);
			Vector4 secondColumn1 = new Vector4(0f, 1f, 0f, 0f);
			Vector4 secondColumn0 = new Vector4(1f, 0f, 0f, 0f);
			Matrix4x4 endMatrix = new Matrix4x4(secondColumn0, secondColumn1, secondColumn2, secondColumn3);
	
			return (startMatrix, endMatrix, Vector4.zero);
		}
	
		/// <summary>Builds the flat, timing-shrunk "slam" transform used when an arc ends at a single timing point, accounting for the next arc's slope and corner offsets.</summary>
		public (Matrix4x4, Matrix4x4, Vector4) GetMatricesSlam(double floorPosition, Vector3 fallDirection, float baseZ, Vector3 basePos, TimingGroup group, Arc next, float offset)
		{
			if (From > 0f)
			{
				return (Matrix4x4.zero, Matrix4x4.zero, Vector4.zero);
			}
	
			float segZ = ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
			float zOffset = segZ - baseZ;
	
			float startX = zOffset * fallDirection.x + StartPosition.x;
			float startY = zOffset * fallDirection.y + StartPosition.y;
			float startZPos = zOffset * fallDirection.z + StartPosition.z;
			float endX = zOffset * fallDirection.x + EndPosition.x;
			float endY = zOffset * fallDirection.y + EndPosition.y;
			float endZPos = zOffset * fallDirection.z + EndPosition.z;
	
			Vector4 column3 = new Vector4(startX, startY, startZPos, 1f);
			Vector4 column2 = new Vector4(endX - startX, endY - startY, endZPos - startZPos, 0f);
			Vector4 column1 = new Vector4(0f, 1f, 0f, 0f);
			Vector4 column0 = new Vector4(1f, 0f, 0f, 0f);
			Matrix4x4 baseMatrix = new Matrix4x4(column0, column1, column2, column3);
	
			float width = offset + offset;
	
			if (next != null
				&& next.TryGetFirstSegement(out ArcSegmentData segment)
				&& segment.EndTiming > segment.Timing)
			{
				float zDistance = Mathf.Abs(ArcFormula.FloorPositionToZ(segment.EndFloorPosition - segment.FloorPosition, TimingGroup));
				float xDistance = Mathf.Abs(segment.StartPosition.x - segment.EndPosition.x);
				float numerator = offset * 4f * offset * zDistance * zDistance;
				float denominator = xDistance * xDistance + zDistance * zDistance;
				width = Mathf.Sqrt(numerator / denominator);
			}
	
			double floorPositionOffset = ArcFormula.ZToFloorPosition(width, group.GroupProperties);
			int startTiming = group.GetTimingFromFloorPosition(floorPositionOffset + FloorPosition);
			int endTiming = group.GetTimingFromFloorPosition(FloorPosition - floorPositionOffset);
			int maxTiming = (startTiming > endTiming) ? startTiming : endTiming;
	
			if (maxTiming <= Timing)
			{
				return (baseMatrix, Matrix4x4.zero, Vector4.zero);
			}
	
			float fallX;
			if (next != null && next.EndTiming > next.Timing)
			{
				fallX = next.WorldSegmentedXAt(maxTiming) - basePos.x;
			}
			else
			{
				fallX = endX;
			}
	
			float nearX;
			float farX;
			float minX;
			float maxX;
			if (startX > endX)
			{
				nearX = endX + offset;
				farX = startX + offset;
				minX = Mathf.Min(fallX + offset, farX);
				maxX = Mathf.Max(fallX + offset, farX);
			}
			else
			{
				nearX = startX - offset;
				farX = endX - offset;
				minX = Mathf.Min(fallX - offset, nearX);
				maxX = Mathf.Max(fallX - offset, nearX);
			}
	
			float scale = (farX - nearX) / (offset + offset);
			float sign = (startTiming > endTiming) ? 1f : -1f;
			float centerX = (nearX + farX) * 0.5f;
	
			Vector4 slamColumn3 = new Vector4(centerX, 0f - basePos.y, 0f, 1f);
			Vector4 slamColumn2 = new Vector4(0f, 0f, sign * width, 0f);
			Vector4 slamColumn1 = new Vector4(0f, 1f, 0f, 0f);
			Vector4 slamColumn0 = new Vector4(scale, 0f, 0f, 0f);
			Matrix4x4 slamMatrix = new Matrix4x4(slamColumn0, slamColumn1, slamColumn2, slamColumn3);
	
			Vector4 slamVector = new Vector4(0f / scale, (maxX - farX) / scale, 0f / scale, (minX - nearX) / scale);
	
			return (baseMatrix, slamMatrix, slamVector);
		}
	}
	
}