using System;
using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>Adapts the left mouse button into a single synthetic TouchInput so the touch-based judgement pipeline can be driven by a mouse.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class MouseInputHandler : TouchInputHandler
	{
		/// <summary>Rebuilds CurrentInputs from the left mouse button each frame, mapping button down/up/held to the Began/Ended/Moved touch phases and casting the cursor ray onto the playfield for lane, vertical, and screen coordinates.</summary>
		public override void PollInput()
		{
			Vector2 screenPosition = UnityEngine.Input.mousePosition;
			List<TouchInput> currentInputs = CurrentInputs;
			currentInputs.Clear();
	
			bool isTap;
			TouchPhase phase;
			if (UnityEngine.Input.GetMouseButtonDown(0))
			{
				isTap = true;
				phase = TouchPhase.Began;
			}
			else if (UnityEngine.Input.GetMouseButtonUp(0))
			{
				isTap = false;
				phase = TouchPhase.Ended;
			}
			else if (UnityEngine.Input.GetMouseButton(0))
			{
				isTap = false;
				phase = TouchPhase.Moved;
			}
			else
			{
				return;
			}
	
			Ray cameraRay = GetCameraRay(screenPosition);
			(float lane, float x, float y) = Projection.CastRayOntoPlayfield(cameraRay);
			if (phase == TouchPhase.Moved)
			{
				Services.InputFeedback.LaneFeedback((int)Math.Round(lane));
				Services.InputFeedback.FloatlineFeedback(y);
			}
	
			currentInputs.Add(new TouchInput
			{
				Id = 0,
				Lane = lane,
				ScreenPos = new Vector3(screenPosition.x, screenPosition.y, 0f),
				VerticalPos = new Vector3(x, y, 0f),
				IsTap = isTap,
				Phase = phase,
			});
			Services.Judgement.Debug.SetTouchState(currentInputs);
		}
	}
	
}