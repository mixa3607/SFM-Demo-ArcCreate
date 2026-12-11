using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Editor-facing contract for timing and vertical grid snapping/navigation, implemented by GridService on top of TimingGrid and VerticalGrid.</summary>
	public interface IGridService
	{
		bool IsGridEnabled { get; set; }
	
		/// <summary>Snaps the timing to the nearest beatline only when IsGridEnabled is true; otherwise returns sourceTiming unchanged.</summary>
		int SnapTimingToGridIfGridIsEnabled(int sourceTiming);
	
		/// <summary>Snaps the timing to the nearest beatline regardless of whether the grid is enabled.</summary>
		int SnapTimingToGrid(int sourceTiming);
	
		/// <summary>Returns the timing of the nearest beatline strictly before sourceTiming, or sourceTiming if none exists.</summary>
		int MoveTimingBackward(int sourceTiming);
	
		/// <summary>Returns the timing of the nearest beatline strictly after sourceTiming, or sourceTiming if none exists.</summary>
		int MoveTimingForward(int sourceTiming);
	
		/// <summary>Moves backward to the previous full-beat beatline (density 1), skipping finer subdivisions.</summary>
		int MoveTimingBackwardByBeat(int sourceTiming);
	
		/// <summary>Moves forward to the next full-beat beatline (density 1), skipping finer subdivisions.</summary>
		int MoveTimingForwardByBeat(int sourceTiming);
	
		/// <summary>Snaps a world-space point to the vertical grid only when IsGridEnabled is true; otherwise returns point unchanged.</summary>
		Vector2 SnapPointToGridIfEnabled(Vector2 point);
	
		/// <summary>Snaps a world-space point to the nearest vertical grid intersection regardless of whether the grid is enabled.</summary>
		Vector2 SnapPointToGrid(Vector2 point);
	
		/// <summary>Returns the vertical grid area as (minX, minY, maxX, maxY) in world space, with the vertical scale applied.</summary>
		(float, float, float, float) GetVerticalGridBound();
	
		/// <summary>Returns the horizontal extent of the timing grid for the configured lane range as (laneFromX, minY, laneToX, maxY).</summary>
		(float, float, float, float) GetTimingGridBound();
	}
	
}