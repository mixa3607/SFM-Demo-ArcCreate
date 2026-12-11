using UnityEngine;

namespace ArcCreate.Gameplay.Chart;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class Beatline
{
	private BeatlineBehaviour instance;

	private readonly int timing;

	private readonly TimingGroup timingGroup;

	private readonly double floorPosition;

	private readonly float thickness;

	private readonly Color color;

	public int Timing => timing;

	public bool IsAssignedInstance => instance != null;

	public double FloorPosition => floorPosition;

	public Color Color => color;

	public Beatline(int timing, TimingGroup timingGroup, double floorPosition, float thickness, Color color)
	{
		this.floorPosition = floorPosition;
		this.timing = timing;
		this.color = color;
		this.timingGroup = timingGroup;
		this.thickness = thickness;
	}

	public void AssignInstance(BeatlineBehaviour behaviour)
	{
		instance = behaviour;
	}

	public BeatlineBehaviour RevokeInstance()
	{
		BeatlineBehaviour result = instance;
		instance = null;
		return result;
	}

	public void UpdateInstance(double floorPosition)
	{
		if (instance != null)
		{
			float z = ArcFormula.FloorPositionToZ(this.floorPosition - floorPosition, timingGroup);
			instance.transform.localPosition = new Vector3(0f, 0f, z);
			float x = instance.transform.localScale.x;
			float y = ArcFormula.CalculateBeatlineSizeScalar(thickness, z);
			instance.transform.localScale = new Vector3(x, y, 1f);
		}
		instance.SetColor(color);
	}
}
