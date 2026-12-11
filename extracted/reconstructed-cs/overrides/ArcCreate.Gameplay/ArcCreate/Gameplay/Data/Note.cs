using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using UnityEngine;

namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public abstract class Note : ArcEvent
{
	public bool IsSelected { get; set; }

	public double FloorPosition { get; set; }

	public virtual int TotalCombo { get; protected set; } = 1;

	public virtual int ComboAt(int timing)
	{
		return (timing >= Timing) ? 1 : 0;
	}

	public virtual void RecalculateFloorPosition()
	{
		TimingGroup timingGroupInstance = TimingGroupInstance;
		FloorPosition = timingGroupInstance.GetFloorPosition(Timing);
	}

	public float ZPos(double floorPosition)
	{
		return ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
	}

	public abstract void GenerateColliderTriangles(int timing, List<Vector3> vertices, List<int> triangles);
}
