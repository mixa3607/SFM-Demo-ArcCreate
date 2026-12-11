using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Abstract base for all chart notes; caches its floor position in the owning timing group and defines how much combo it yields, overridden by LongNote.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public abstract class Note : ArcEvent
	{
		/// <summary>Whether the editor currently has this note selected, used by renderers to draw the selection highlight.</summary>
		public bool IsSelected { get; set; }
	
		/// <summary>Cached floor position of Timing within its timing group, computed once via RecalculateFloorPosition and used for z ordering.</summary>
		public double FloorPosition { get; set; }
	
		/// <summary>Maximum combo this note contributes; defaults to 1 for taps and is raised for long notes.</summary>
		public virtual int TotalCombo { get; protected set; } = 1;
	
		/// <summary>Returns the combo already counted for this note at the given timing (0 before it, 1 at or after it for plain notes).</summary>
		public virtual int ComboAt(int timing)
		{
			return (timing >= Timing) ? 1 : 0;
		}
	
		/// <summary>Refreshes the cached FloorPosition from the owning timing group after the note's timing or timing group changes.</summary>
		public virtual void RecalculateFloorPosition()
		{
			TimingGroup timingGroupInstance = TimingGroupInstance;
			FloorPosition = timingGroupInstance.GetFloorPosition(Timing);
		}
	
		/// <summary>Converts the floor-position offset from the given (camera) floor position into a world Z coordinate, honoring the timing group's fall behavior.</summary>
		public float ZPos(double floorPosition)
		{
			return ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
		}
	
		/// <summary>Fills the given buffers with the note's editor hit-test mesh triangles positioned relative to the given timing.</summary>
		public abstract void GenerateColliderTriangles(int timing, List<Vector3> vertices, List<int> triangles);
	}
	
}