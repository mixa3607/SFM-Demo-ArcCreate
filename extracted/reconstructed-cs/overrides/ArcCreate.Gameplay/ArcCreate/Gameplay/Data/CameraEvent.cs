using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class CameraEvent : ArcEvent
{
	public Vector3 Move { get; set; }

	public Vector3 Rotate { get; set; }

	public CameraType CameraType { get; set; }

	public int Duration { get; set; }

	public bool IsReset => CameraType == CameraType.Reset;

	public override ArcEvent Clone()
	{
		return new CameraEvent
		{
			Timing = Timing,
			Duration = Duration,
			CameraType = CameraType,
			Move = Move,
			Rotate = Rotate,
			TimingGroup = TimingGroup
		};
	}

	public override void Assign(ArcEvent newValues)
	{
		base.Assign(newValues);
		CameraEvent cameraEvent = (CameraEvent)newValues;
		Move = cameraEvent.Move;
		Rotate = cameraEvent.Rotate;
		CameraType = cameraEvent.CameraType;
		Duration = cameraEvent.Duration;
		TimingGroup = cameraEvent.TimingGroup;
	}

	public int CompareTo(CameraEvent other)
	{
		if (Timing != other.Timing)
		{
			return Timing.CompareTo(other.Timing);
		}
		return Duration.CompareTo(other.Duration);
	}

	public float PercentAt(int timing)
	{
		if (timing > Timing + Duration)
		{
			return 1f;
		}
		if (timing < Timing)
		{
			return 0f;
		}
		float percent = Mathf.Clamp01((float)(timing - Timing) / Duration);
		switch (CameraType)
		{
		case CameraType.Qi:
			return ArcFormula.Qi(percent);
		case CameraType.Qo:
			return ArcFormula.Qo(percent);
		case CameraType.S:
			return ArcFormula.B(0f, 1f, percent);
		default:
			return percent;
		}
	}
}
