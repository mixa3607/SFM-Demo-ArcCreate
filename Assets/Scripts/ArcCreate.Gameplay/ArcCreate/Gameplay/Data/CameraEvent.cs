using ArcCreate.Gameplay;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Timed camera keyframe consumed by CameraService, carrying a move/rotate offset applied over its duration with easing set by CameraType.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class CameraEvent : ArcEvent
	{
		/// <summary>Position offset in world units, scaled by 1/100 and the eased event progress in CameraService.</summary>
		public Vector3 Move { get; set; }
	
		/// <summary>Rotation offset in degrees, applied per axis as the eased event progress accumulates.</summary>
		public Vector3 Rotate { get; set; }
	
		public CameraType CameraType { get; set; }
	
		/// <summary>Length of the event in timing units; events with zero duration apply instantly.</summary>
		public int Duration { get; set; }
	
		/// <summary>Whether this event resets the camera to the default position/rotation before applying its offsets.</summary>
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
	
		/// <summary>Orders events by timing, then by duration so simultaneous events stay consistently sorted.</summary>
		public int CompareTo(CameraEvent other)
		{
			if (Timing != other.Timing)
			{
				return Timing.CompareTo(other.Timing);
			}
			return Duration.CompareTo(other.Duration);
		}
	
		/// <summary>Returns the easing curve value (per CameraType) for the event's progress at the given timing, clamped to 0..1.</summary>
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
	
}