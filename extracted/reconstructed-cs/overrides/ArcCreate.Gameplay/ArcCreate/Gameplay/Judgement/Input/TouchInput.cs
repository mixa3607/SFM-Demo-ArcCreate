using UnityEngine;

namespace ArcCreate.Gameplay.Judgement.Input;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public struct TouchInput
{
	public int Id;

	public float Lane;

	public Vector3 ScreenPos;

	public Vector3 VerticalPos;

	public bool IsTap;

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
