using UnityEngine;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>Pointer snapshot for a single touch/mouse input, resolved into a playfield lane and projected vertical position via a camera ray at construction.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public struct TouchInput
	{
		/// <summary>Finger id used to correlate the same pointer across frames in the arc logic.</summary>
		public int Id;
	
		/// <summary>Playfield lane index from Projection.CastRayOntoPlayfield, or Values.InvalidLane when the ray misses the playfield.</summary>
		public float Lane;
	
		public Vector3 ScreenPos;
	
		/// <summary>Ray intersection with the playfield plane (x, y, 0), later clamped to the sky-input line during collision checks.</summary>
		public Vector3 VerticalPos;
	
		/// <summary>True only on the frame the touch begins (TouchPhase.Began).</summary>
		public bool IsTap;
	
		/// <summary>Current touch phase, used to detect lift/cancel when releasing arc fingers.</summary>
		public TouchPhase Phase;
	
		public TouchInput(Touch touch, Ray cameraRay)
		{
			Id = touch.fingerId;
			ScreenPos = new Vector3(touch.position.x, touch.position.y, 0f);
			IsTap = touch.phase == TouchPhase.Began;
			Phase = touch.phase;
			(int lane, float x, float y) = Projection.CastRayOntoPlayfield(cameraRay);
			Lane = lane;
			VerticalPos = new Vector3(x, y, 0f);
		}
	
		public TouchInput(int id, Vector3 screenPos, bool isTap, TouchPhase phase, Ray cameraRay)
		{
			ScreenPos = screenPos;
			Phase = phase;
			Id = id;
			IsTap = isTap;
			(int lane, float x, float y) = Projection.CastRayOntoPlayfield(cameraRay);
			Lane = lane;
			VerticalPos = new Vector3(x, y, 0f);
		}
	}
	
}