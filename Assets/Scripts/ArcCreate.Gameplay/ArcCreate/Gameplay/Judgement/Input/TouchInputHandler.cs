using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.GameplayCamera;
using ArcCreate.Gameplay.InputFeedback;
using ArcCreate.Utility;
using UnityEngine;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>Default IInputHandler that polls Unity touches into per-frame TouchInput snapshots and resolves lane tap/hold and arc judgement requests against playfield hitboxes.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class TouchInputHandler : IInputHandler
	{
		/// <summary>Touch snapshots collected for the current frame; MouseInputHandler reuses and overrides this list.</summary>
		protected List<TouchInput> CurrentInputs { get; } = new List<TouchInput>(10);
	
		public virtual void PollInput()
		{
			CurrentInputs.Clear();
			int touchCount = UnityEngine.Input.touchCount;
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = UnityEngine.Input.GetTouch(i);
				Vector3 screenPosition = new Vector3(touch.position.x, touch.position.y, 0f);
				Ray cameraRay = Services.Camera.GameplayCamera.ScreenPointToRay(screenPosition);
				(int lane, float x, float y) = Projection.CastRayOntoPlayfield(cameraRay);
				CurrentInputs.Add(new TouchInput(touch, cameraRay));
				Services.InputFeedback.LaneFeedback((int)Math.Round((double)lane));
				Services.InputFeedback.FloatlineFeedback(y);
			}
			Services.Judgement.Debug.SetTouchState(CurrentInputs);
		}
	
		/// <summary>Per tap, picks the request with the earliest expiry and then the closest screen distance, preferring arc-tap over lane-tap when both qualify.</summary>
		public void HandleTapRequests(int currentTiming, UnorderedList<LaneTapJudgementRequest> laneTapRequests, UnorderedList<ArcTapJudgementRequest> arcTapRequests)
		{
			foreach (TouchInput touch in CurrentInputs)
			{
				if (!touch.IsTap)
				{
					continue;
				}
	
				int bestTimingDiff = int.MaxValue;
				float bestDistance = float.MaxValue;
				ILaneTapJudgementReceiver laneReceiver = null;
				GroupProperties laneProperties = null;
				int laneTiming = 0;
				int laneIndex = 0;
				bool laneFound = false;
	
				for (int i = laneTapRequests.Count - 1; i >= 0; i--)
				{
					LaneTapJudgementRequest request = laneTapRequests[i];
					int timingDiff = request.ExpireAtTiming - currentTiming;
					if (timingDiff > bestTimingDiff)
					{
						continue;
					}
	
					GroupProperties properties = request.Properties;
					Vector2 judgementSize = properties.CurrentJudgementSize;
					Vector3 judgementOffset = properties.CurrentJudgementOffset;
					bool useLane = judgementOffset.y == 0f;
					Vector3 worldPosition = new Vector3(
						judgementOffset.x + ArcFormula.LaneToWorldX(request.Lane),
						judgementOffset.y,
						judgementOffset.z);
					Vector3 screenPosition = Services.Camera.GameplayCamera.WorldToScreenPoint(worldPosition);
					if (!LaneCollide(touch, screenPosition, request.Lane, judgementSize, useLane))
					{
						continue;
					}
	
					float dx = screenPosition.x - touch.ScreenPos.x;
					float dy = screenPosition.y - touch.ScreenPos.y;
					float dz = screenPosition.z - touch.ScreenPos.z;
					float distance = dx * dx + dy * dy + dz * dz;
					if (timingDiff >= bestTimingDiff && bestDistance < distance)
					{
						continue;
					}
	
					bestTimingDiff = timingDiff;
					bestDistance = distance;
					laneReceiver = request.Receiver;
					laneProperties = properties;
					laneTiming = request.ExpireAtTiming;
					laneIndex = i;
					laneFound = true;
				}
	
				IArcTapJudgementReceiver arcReceiver = null;
				GroupProperties arcProperties = null;
				int arcTiming = 0;
				int arcIndex = 0;
				bool arcFound = false;
	
				for (int i = arcTapRequests.Count - 1; i >= 0; i--)
				{
					ArcTapJudgementRequest request = arcTapRequests[i];
					int timingDiff = request.AutoAtTiming - currentTiming;
					if (timingDiff > bestTimingDiff)
					{
						continue;
					}
	
					GroupProperties properties = request.Properties;
					Vector2 judgementSize = properties.CurrentJudgementSize;
					Vector3 judgementOffset = properties.CurrentJudgementOffset;
					Vector3 worldPosition = new Vector3(
						judgementOffset.x + request.X,
						judgementOffset.y + request.Y,
						judgementOffset.z);
					Vector3 screenPosition = Services.Camera.GameplayCamera.WorldToScreenPoint(worldPosition);
					if (!ArcTapCollide(touch, screenPosition, worldPosition, request.Width, judgementSize))
					{
						continue;
					}
	
					float dx = screenPosition.x - touch.ScreenPos.x;
					float dy = screenPosition.y - touch.ScreenPos.y;
					float dz = screenPosition.z - touch.ScreenPos.z;
					float distance = dx * dx + dy * dy + dz * dz;
					if (timingDiff >= bestTimingDiff && bestDistance < distance)
					{
						continue;
					}
	
					bestTimingDiff = timingDiff;
					bestDistance = distance;
					arcReceiver = request.Receiver;
					arcProperties = properties;
					arcTiming = request.AutoAtTiming;
					arcIndex = i;
					arcFound = true;
				}
	
				if (arcFound)
				{
					arcReceiver.ProcessArcTapJudgement(currentTiming - arcTiming, arcProperties);
					arcTapRequests.RemoveAt(arcIndex);
					continue;
				}
	
				if (laneFound)
				{
					laneReceiver.ProcessLaneTapJudgement(currentTiming - laneTiming, laneProperties);
					laneTapRequests.RemoveAt(laneIndex);
				}
			}
		}
	
		public void HandleLaneHoldRequests(int currentTiming, UnorderedList<LaneHoldJudgementRequest> requests)
		{
			foreach (TouchInput touch in CurrentInputs)
			{
				for (int i = requests.Count - 1; i >= 0; i--)
				{
					LaneHoldJudgementRequest request = requests[i];
					if (currentTiming < request.StartAtTiming || request.Receiver.IsLocked)
					{
						continue;
					}
	
					GroupProperties properties = request.Properties;
					Vector2 judgementSize = properties.CurrentJudgementSize;
					Vector3 judgementOffset = properties.CurrentJudgementOffset;
					float lane = request.Lane;
					Vector3 worldPosition = new Vector3(
						judgementOffset.x + ArcFormula.LaneToWorldX(lane),
						judgementOffset.y,
						judgementOffset.z);
					Vector3 screenPosition = Services.Camera.GameplayCamera.WorldToScreenPoint(worldPosition);
					bool useLane = judgementOffset.y == 0f;
					if (LaneCollide(touch, screenPosition, lane, judgementSize, useLane))
					{
						request.Receiver.ProcessLaneHoldJudgement(currentTiming >= request.ExpireAtTiming, request.IsJudgement, properties);
						requests.RemoveAt(i);
					}
				}
			}
		}
	
		/// <summary>Runs the multi-pass arc pipeline: per-color finger tracking, lift handling, start of a grace period when overlapping arcs collide, then hit/miss and acceptance resolution before applying the red value.</summary>
		public void HandleArcRequests(int currentTiming, UnorderedList<ArcJudgementRequest> requests)
		{
			ArcColorLogic.NewFrame(currentTiming);
	
			for (int color = 0; color <= ArcColorLogic.MaxColor; color++)
			{
				ArcColorLogic logic = ArcColorLogic.Get(color);
				bool exists = false;
				for (int i = requests.Count - 1; i >= 0; i--)
				{
					ArcJudgementRequest request = requests[i];
					if (currentTiming >= request.Arc.Timing
						&& currentTiming <= request.Arc.EndTiming
						&& request.Arc.Color == logic.Color)
					{
						exists = true;
						break;
					}
				}
				logic.ExistsArcWithinRange(exists);
	
				foreach (TouchInput touch in CurrentInputs)
				{
					logic.FingerExists(touch.Id);
				}
			}
	
			foreach (TouchInput touch in CurrentInputs)
			{
				if (touch.Phase != TouchPhase.Ended && touch.Phase != TouchPhase.Canceled)
				{
					continue;
				}
	
				for (int color = 0; color <= ArcColorLogic.MaxColor; color++)
				{
					ArcColorLogic logic = ArcColorLogic.Get(color);
					bool fingerLifted = false;
					for (int i = requests.Count - 1; i >= 0; i--)
					{
						ArcJudgementRequest request = requests[i];
						if (currentTiming >= request.StartAtTiming
							&& currentTiming <= request.Arc.EndTiming)
						{
							logic.FingerLifted(touch.Id, (float)request.Arc.TimeIncrement);
							fingerLifted = true;
						}
					}
					if (!fingerLifted)
					{
						logic.FingerLifted(touch.Id, 0f);
					}
				}
			}
	
			bool overlappingArcCollision = false;
			for (int i = requests.Count - 1; i >= 0 && !overlappingArcCollision; i--)
			{
				ArcJudgementRequest request = requests[i];
				if (currentTiming > request.Arc.EndTiming || currentTiming < request.StartAtTiming)
				{
					continue;
				}
	
				for (int j = i - 1; j >= 0; j--)
				{
					ArcJudgementRequest other = requests[j];
					if (other.Arc.Color == request.Arc.Color
						|| currentTiming > other.Arc.EndTiming
						|| currentTiming < other.StartAtTiming)
					{
						continue;
					}
	
					GroupProperties properties = other.Properties;
					Vector2 judgementSize = properties.CurrentJudgementSize;
					Vector3 judgementOffset = properties.CurrentJudgementOffset;
					float z = judgementOffset.z;
					Vector3 worldPosition1 = new Vector3(
						judgementOffset.x + request.Arc.WorldSegmentedXAt(currentTiming),
						judgementOffset.y + request.Arc.WorldSegmentedYAt(currentTiming),
						z);
					Vector3 worldPosition2 = new Vector3(
						judgementOffset.x + other.Arc.WorldSegmentedXAt(currentTiming),
						judgementOffset.y + other.Arc.WorldSegmentedYAt(currentTiming),
						z);
					Vector3 screenPosition1 = Services.Camera.GameplayCamera.WorldToScreenPoint(worldPosition1);
					Vector3 screenPosition2 = Services.Camera.GameplayCamera.WorldToScreenPoint(worldPosition2);
					if (ArcHitboxCollide(screenPosition1, screenPosition2, worldPosition1, worldPosition2, judgementSize))
					{
						overlappingArcCollision = true;
						break;
					}
				}
			}
			if (overlappingArcCollision)
			{
				ArcColorLogic.StartGracePeriodForAllColors();
			}
	
			foreach (TouchInput touch in CurrentInputs)
			{
				if (touch.Phase == TouchPhase.Ended || touch.Phase == TouchPhase.Canceled)
				{
					continue;
				}
	
				for (int i = requests.Count - 1; i >= 0; i--)
				{
					ArcJudgementRequest request = requests[i];
					ArcColorLogic logic = ArcColorLogic.Get(request.Arc.Color);
					if (currentTiming > request.Arc.EndTiming && !request.Properties.SloppyJudgement)
					{
						continue;
					}
					if (currentTiming < request.StartAtTiming)
					{
						continue;
					}
	
					GroupProperties properties = request.Properties;
					Vector2 judgementSize = properties.CurrentJudgementSize;
					Vector3 judgementOffset = properties.CurrentJudgementOffset;
					Vector3 touchJudgementOffset = new Vector3(judgementOffset.x, judgementOffset.y, 0f);
					if (ArcCollide(touch, request.Arc, currentTiming, judgementSize, touchJudgementOffset))
					{
						Vector3 worldPosition = new Vector3(
							request.Arc.WorldSegmentedXAt(currentTiming),
							request.Arc.WorldSegmentedYAt(currentTiming),
							0f);
						Vector3 screenPosition = Services.Camera.GameplayCamera.WorldToScreenPoint(worldPosition);
						float dx = screenPosition.x - touch.ScreenPos.x;
						float dy = screenPosition.y - touch.ScreenPos.y;
						float dz = screenPosition.z - touch.ScreenPos.z;
						float distance = dx * dx + dy * dy + dz * dz;
						logic.FingerHit(touch.Id, distance, (float)request.Arc.TimeIncrement);
					}
					else
					{
						logic.FingerMiss(touch.Id, (float)request.Arc.TimeIncrement);
					}
				}
			}
	
			foreach (TouchInput touch in CurrentInputs)
			{
				for (int i = requests.Count - 1; i >= 0; i--)
				{
					ArcJudgementRequest request = requests[i];
					if (currentTiming < request.StartAtTiming)
					{
						continue;
					}
	
					ArcColorLogic logic = ArcColorLogic.Get(request.Arc.Color);
					GroupProperties properties = request.Properties;
					Vector2 judgementSize = properties.CurrentJudgementSize;
					Vector3 judgementOffset = properties.CurrentJudgementOffset;
					Vector3 touchJudgementOffset = new Vector3(judgementOffset.x, judgementOffset.y, 0f);
					bool collide = ArcCollide(touch, request.Arc, currentTiming, judgementSize, touchJudgementOffset);
					if (logic.ShouldAcceptInput(touch.Id) && collide)
					{
						request.Receiver.ProcessArcJudgement(currentTiming >= request.ExpireAtTiming, request.IsJudgement, properties);
						requests.RemoveAt(i);
					}
				}
			}
	
			ArcColorLogic.ApplyRedValue();
		}
	
		public void ResetJudge()
		{
			ArcColorLogic.ResetAll();
		}
	
		protected Ray GetCameraRay(Vector2 screenPosition)
		{
			Vector3 position = new Vector3(screenPosition.x, screenPosition.y, 0f);
			return Services.Camera.GameplayCamera.ScreenPointToRay(position);
		}
	
		/// <summary>Tests arc hit using screen-space and world-space hitboxes scaled by judgement size (factors 1.9/2.5 over 4.25), clamping the touch's vertical position at the sky input line.</summary>
		private bool ArcCollide(TouchInput touch, Arc arc, int currentTiming, Vector2 judgementSize, Vector3 judgementOffset)
		{
			float worldX = arc.WorldSegmentedXAt(currentTiming) + judgementOffset.x;
			float worldY = arc.WorldSegmentedYAt(currentTiming) + judgementOffset.y;
			float z = judgementOffset.z;
			float skyInputY = Services.Judgement.SkyInputY;
			if (skyInputY >= worldY)
			{
				touch.VerticalPos = new Vector3(
					touch.VerticalPos.x,
					Mathf.Min(touch.VerticalPos.y, skyInputY),
					touch.VerticalPos.z);
			}
	
			Vector3 arcScreenPosition = Services.Camera.GameplayCamera.WorldToScreenPoint(new Vector3(worldX, worldY, z));
			Vector3 touchScreenPosition = Services.Camera.GameplayCamera.WorldToScreenPoint(touch.VerticalPos);
			float dx = Mathf.Abs(arcScreenPosition.x - touchScreenPosition.x);
			float dy = Mathf.Abs(arcScreenPosition.y - touchScreenPosition.y);
			bool screenCollide = (Values.LaneScreenHitboxHorizontal + Values.LaneScreenHitboxHorizontal) * 1.9f / 4.25f * judgementSize.x >= dx
				&& (Values.LaneScreenHitboxVertical + Values.LaneScreenHitboxVertical) * 2.5f / 4.25f * judgementSize.y >= dy;
			bool worldCollide = judgementSize.x * 1.9f >= Mathf.Abs(touch.VerticalPos.x - worldX)
				&& judgementSize.y * 2.5f >= Mathf.Abs(touch.VerticalPos.y - worldY);
			return screenCollide || worldCollide;
		}
	
		private bool ArcHitboxCollide(Vector3 screenPosition1, Vector3 screenPosition2, Vector3 worldPosition1, Vector3 worldPosition2, Vector2 judgementSize)
		{
			float dx = Mathf.Abs(screenPosition1.x - screenPosition2.x);
			float dy = Mathf.Abs(screenPosition1.y - screenPosition2.y);
			bool screenCollide = (Values.LaneScreenHitboxHorizontal + Values.LaneScreenHitboxHorizontal) * 1.9f / 4.25f * judgementSize.x >= dx
				&& (Values.LaneScreenHitboxVertical + Values.LaneScreenHitboxVertical) * 2.5f / 4.25f * judgementSize.y >= dy;
			bool worldCollide = judgementSize.x * 1.9f >= Mathf.Abs(worldPosition1.x - worldPosition2.x)
				&& judgementSize.y * 2.5f >= Mathf.Abs(worldPosition1.y - worldPosition2.y);
			return screenCollide || worldCollide;
		}
	
		/// <summary>Tests arc-tap hit; widthFactor expands the horizontal hitbox from note width (2.125 slope plus 3.02 base) and the vertical band is asymmetric (-3.1 below, 2.5 above, relative to 4.25).</summary>
		private bool ArcTapCollide(TouchInput input, Vector3 screenPosition, Vector3 worldPosition, float width, Vector2 judgementSize)
		{
			float skyInputY = Services.Judgement.SkyInputY;
			if (skyInputY >= worldPosition.y)
			{
				input.VerticalPos = new Vector3(
					input.VerticalPos.x,
					Mathf.Min(input.VerticalPos.y, skyInputY),
					input.VerticalPos.z);
			}
	
			float widthFactor = (width - 1f) * 2.125f + 3.02f;
			float horizontalHitbox = (Values.LaneScreenHitboxHorizontal + Values.LaneScreenHitboxHorizontal) * widthFactor / 4.25f * judgementSize.x;
			float dx = Mathf.Abs(input.ScreenPos.x - screenPosition.x);
			bool screenCollide = horizontalHitbox >= dx;
			if (screenCollide)
			{
				float dy = input.ScreenPos.y - screenPosition.y;
				screenCollide = dy >= -(Values.LaneScreenHitboxVertical + Values.LaneScreenHitboxVertical) * 3.1f / 4.25f * judgementSize.y
					&& (Values.LaneScreenHitboxVertical + Values.LaneScreenHitboxVertical) * 2.5f / 4.25f * judgementSize.y >= dy;
			}
	
			bool worldCollide = judgementSize.x * widthFactor >= Mathf.Abs(input.VerticalPos.x - worldPosition.x);
			if (worldCollide)
			{
				float dy = input.VerticalPos.y - worldPosition.y;
				worldCollide = dy >= judgementSize.y * -3.1f
					&& judgementSize.y * 2.5f >= dy;
			}
	
			return screenCollide || worldCollide;
		}
	
		/// <summary>Returns true on screen-space overlap, or on lane proximity when the lane hitbox is wider than half the touch's lane distance.</summary>
		private bool LaneCollide(TouchInput input, Vector3 screenPosition, float lane, Vector2 judgementSize, bool useLane)
		{
			float laneDistance = Mathf.Abs(input.Lane - lane);
			bool screenCollide = Values.LaneScreenHitboxHorizontal * judgementSize.x >= Mathf.Abs(input.ScreenPos.x - screenPosition.x)
				&& Values.LaneScreenHitboxVertical * judgementSize.y >= Mathf.Abs(input.ScreenPos.y - screenPosition.y);
			if (judgementSize.x * 0.5f < laneDistance)
			{
				useLane = false;
			}
			return screenCollide || useLane;
		}
	}
	
}