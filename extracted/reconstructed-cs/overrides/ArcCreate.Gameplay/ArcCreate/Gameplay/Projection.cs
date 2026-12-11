using UnityEngine;

namespace ArcCreate.Gameplay;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public static class Projection
{
	public static (int, float, float) CastRayOntoPlayfield(Ray cameraRay)
	{
		Vector3 origin = cameraRay.origin;
		Vector3 direction = cameraRay.direction.normalized;

		float distanceToPlayfield = -origin.z / direction.z;
		float projectedX = origin.x + (direction.x * distanceToPlayfield);
		float projectedY = origin.y + (direction.y * distanceToPlayfield);

		float distanceToGround = -origin.y / direction.y;
		float groundX = origin.x + (direction.x * distanceToGround);
		float groundZ = origin.z + (direction.z * distanceToGround);

		int lane = Values.InvalidLane;
		if (groundZ >= -Values.MinInputLaneZ && groundZ <= Values.TrackLengthBackward)
		{
			float laneValue = (groundX - 10.625f) / -Values.LaneWidth;
			lane = (int)Mathf.Clamp(Mathf.RoundToInt(laneValue), Values.LaneFrom, Values.LaneTo);
		}

		return (lane, projectedX, projectedY);
	}
}
