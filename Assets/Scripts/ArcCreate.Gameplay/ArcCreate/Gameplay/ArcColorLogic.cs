using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Judgement;
using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Tracks per-color finger assignment and red-arc flash state that arbitrates which touched arc (hold) each finger is judging; one instance per color is created on demand via Get.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ArcColorLogic
	{
		/// <summary>Sentinel finger id and timing value indicating that no finger is assigned and no lock/grace period is active.</summary>
		public const int UnassignedFingerId = int.MinValue;
	
		private static readonly List<ArcColorLogic> Instances = new List<ArcColorLogic>();
	
		private static int frameTiming;
	
		private readonly int color;
	
		private int assignedFingerId = UnassignedFingerId;
	
		/// <summary>Closest finger-to-arc hit distance observed this frame, used to pick which finger claims this color.</summary>
		private float minDistanceThisFrame = float.MaxValue;
	
		private bool assignedFingerMissedThisFrame;
	
		private bool wrongFingerHitThisFrame;
	
		private bool existsArcWithinRangeThisFrame;
	
		private bool isAssigningThisFrame;
	
		private bool assignedFingerExistsThisFrame;
	
		/// <summary>Frame timing until which input for this color is rejected after a finger is lifted while an arc remains in range.</summary>
		private int lockUntil = UnassignedFingerId;
	
		/// <summary>Frame timing until which wrong-finger hits are ignored while the color's assignment is being re-established.</summary>
		private int graceUntil = UnassignedFingerId;
	
		/// <summary>Red-arc indicator intensity in [0,1] that decays over redArcDuration and is pushed to the skin via ApplyRedValue.</summary>
		private float currentRedArcValue;
	
		/// <summary>Timing span over which currentRedArcValue decays from 1 to 0, set to arcJudgeInterval * 4 capped at 1000.</summary>
		private float redArcDuration = 1f;
	
		private bool IsFingerAssigned { get; set; }
	
		public static int MaxColor => Instances.Count - 1;
	
		public int Color => color;
	
		public int AssignedFingerId
		{
			get => assignedFingerId;
			private set
			{
				assignedFingerId = value;
				IsFingerAssigned = value != UnassignedFingerId;
			}
		}
	
		public float RedArcValue => currentRedArcValue;
	
		private bool IsInputLocked => frameTiming <= lockUntil;
	
		private bool IsGraceActive => frameTiming <= graceUntil;
	
		private ArcColorLogic(int color)
		{
			this.color = color;
		}
	
		public static ArcColorLogic Get(int color)
		{
			if (color < 0)
			{
				throw new Exception();
			}
			while (color >= Instances.Count)
			{
				Instances.Add(new ArcColorLogic(Instances.Count));
			}
			return Instances[color];
		}
	
		public static void ResetAll()
		{
			for (int i = 0; i < Instances.Count; i++)
			{
				Services.Skin.ApplyRedArcValue(i, 0f);
			}
			Instances.Clear();
		}
	
		public static void ApplyRedValue()
		{
			for (int i = 0; i < Instances.Count; i++)
			{
				Services.Skin.ApplyRedArcValue(i, Instances[i].currentRedArcValue);
			}
		}
	
		/// <summary>Advances every color instance to the given timing, resetting per-frame flags and decaying the red-arc indicators.</summary>
		public static void NewFrame(int timing)
		{
			int previousTiming = frameTiming;
			frameTiming = timing;
			for (int i = 0; i < Instances.Count; i++)
			{
				ArcColorLogic arcColorLogic = Instances[i];
				arcColorLogic.ResetIntraframeState();
				float deltaTiming = frameTiming - previousTiming;
				arcColorLogic.currentRedArcValue -= deltaTiming / arcColorLogic.redArcDuration;
				if (arcColorLogic.currentRedArcValue < 0f)
				{
					arcColorLogic.currentRedArcValue = 0f;
				}
			}
		}
	
		public static void StartGracePeriodForAllColors()
		{
			for (int i = 0; i < Instances.Count; i++)
			{
				ArcColorLogic arcColorLogic = Instances[i];
				arcColorLogic.lockUntil = UnassignedFingerId;
				arcColorLogic.graceUntil = frameTiming + 600;
				arcColorLogic.AssignedFingerId = UnassignedFingerId;
			}
		}
	
		/// <summary>Clears the current lock and assignment and ignores wrong-finger input for the next 600 timing units.</summary>
		public void StartGracePeriod()
		{
			lockUntil = UnassignedFingerId;
			graceUntil = frameTiming + 600;
			AssignedFingerId = UnassignedFingerId;
		}
	
		public void FingerLifted(int fingerId, float arcJudgeInterval)
		{
			if (fingerId == assignedFingerId)
			{
				bool stillExists = existsArcWithinRangeThisFrame;
				AssignedFingerId = UnassignedFingerId;
				if (stillExists)
				{
					lockUntil = frameTiming + Mathf.Min(Mathf.RoundToInt(arcJudgeInterval * 4f), 1000);
				}
			}
		}
	
		/// <summary>Registers a touching finger, triggering red-arc flashes for wrong/missed assignments and claiming the color for the nearest finger when unassigned.</summary>
		public void FingerHit(int fingerId, float distance, float arcJudgeInterval)
		{
			if (IsFingerAssigned)
			{
				if (frameTiming > graceUntil && assignedFingerMissedThisFrame)
				{
					FlashRedArc(arcJudgeInterval);
				}
				else if (fingerId != assignedFingerId)
				{
					if (!IsGraceActive)
					{
						wrongFingerHitThisFrame = true;
					}
				}
				else
				{
					currentRedArcValue = 0f;
				}
			}
	
			if (IsInputLocked && !(currentRedArcValue > 0f))
			{
				currentRedArcValue = 1f;
				redArcDuration = Mathf.Min(Mathf.RoundToInt(arcJudgeInterval * 4f), 1000);
			}
	
			if (!IsFingerAssigned || isAssigningThisFrame)
			{
				bool assignedToAnotherColor = false;
				if (frameTiming > graceUntil)
				{
					for (int i = 0; i < Instances.Count; i++)
					{
						ArcColorLogic arcColorLogic = Instances[i];
						if (arcColorLogic != this && arcColorLogic.assignedFingerId == fingerId)
						{
							assignedToAnotherColor = true;
							break;
						}
					}
				}
				if (assignedToAnotherColor)
				{
					currentRedArcValue = 1f;
				}
				else if (frameTiming > lockUntil && frameTiming > graceUntil)
				{
					if (minDistanceThisFrame > distance)
					{
						minDistanceThisFrame = distance;
						AssignedFingerId = fingerId;
						assignedFingerExistsThisFrame = true;
						currentRedArcValue = 0f;
					}
					isAssigningThisFrame = true;
				}
			}
	
			Services.Judgement.Debug.ShowFingerHit(color, fingerId);
		}
	
		public void FingerMiss(int fingerId, float arcJudgeInterval)
		{
			if (fingerId == assignedFingerId)
			{
				bool wrongFingerHit = wrongFingerHitThisFrame;
				assignedFingerMissedThisFrame = true;
				if (wrongFingerHit && !(currentRedArcValue > 0f))
				{
					currentRedArcValue = 1f;
					redArcDuration = Mathf.Min(Mathf.RoundToInt(arcJudgeInterval * 4f), 1000);
				}
			}
			Services.Judgement.Debug.ShowFingerMiss(color, fingerId);
		}
	
		public void ExistsArcWithinRange(bool exists)
		{
			if (!exists)
			{
				lockUntil = UnassignedFingerId;
				currentRedArcValue = 0f;
			}
			Services.Judgement.Debug.ShowExistsArc(color, exists);
			existsArcWithinRangeThisFrame = exists;
		}
	
		public void FingerExists(int id)
		{
			if (id == assignedFingerId)
			{
				assignedFingerExistsThisFrame = true;
			}
		}
	
		public bool ShouldAcceptInput(int fingerId)
		{
			if (frameTiming > lockUntil)
			{
				if (frameTiming <= graceUntil)
				{
					return true;
				}
				if (fingerId == assignedFingerId)
				{
					currentRedArcValue = 0f;
					return true;
				}
			}
			return false;
		}
	
		private void ResetIntraframeState()
		{
			minDistanceThisFrame = float.MaxValue;
			assignedFingerMissedThisFrame = false;
			wrongFingerHitThisFrame = false;
			existsArcWithinRangeThisFrame = false;
			isAssigningThisFrame = false;
	
			if (!assignedFingerExistsThisFrame && IsFingerAssigned)
			{
				AssignedFingerId = UnassignedFingerId;
			}
			assignedFingerExistsThisFrame = false;
	
			float inputLock = 0f;
			if (lockUntil != UnassignedFingerId)
			{
				inputLock = (lockUntil - frameTiming) / 500f;
			}
			if (inputLock < 0f)
			{
				inputLock = 0f;
			}
			else if (inputLock > 1f)
			{
				inputLock = 1f;
			}
			Services.Judgement.Debug.ShowInputLock(color, inputLock);
	
			float grace = 0f;
			if (graceUntil != UnassignedFingerId)
			{
				grace = (graceUntil - frameTiming) / 600f;
			}
			if (grace < 0f)
			{
				grace = 0f;
			}
			else if (grace > 1f)
			{
				grace = 1f;
			}
			Services.Judgement.Debug.ShowGrace(grace);
	
			Services.Judgement.Debug.ShowAssignedFinger(color, assignedFingerId);
		}
	
		private void ResetAssignedFinger()
		{
			assignedFingerId = UnassignedFingerId;
			IsFingerAssigned = false;
		}
	
		private void LockInput(float arcJudgeInterval)
		{
			lockUntil = frameTiming + Mathf.Min(Mathf.RoundToInt(arcJudgeInterval * 4f), 1000);
		}
	
		private void UnlockInput()
		{
			lockUntil = UnassignedFingerId;
		}
	
		private bool IsFingerAssignedToAnotherColor(int fingerId)
		{
			for (int i = 0; i < Instances.Count; i++)
			{
				ArcColorLogic arcColorLogic = Instances[i];
				if (arcColorLogic != this && arcColorLogic.assignedFingerId == fingerId)
				{
					return true;
				}
			}
			return false;
		}
	
		private void FlashRedArc(float arcJudgeInterval)
		{
			if (!(currentRedArcValue > 0f))
			{
				currentRedArcValue = 1f;
				redArcDuration = Mathf.Min(Mathf.RoundToInt(arcJudgeInterval * 4f), 1000);
			}
		}
	
		private void ConstantRedArc()
		{
			currentRedArcValue = 1f;
		}
	
		private void ResetRedArcValue()
		{
			currentRedArcValue = 0f;
		}
	
		private void UpdateRedArcValue(float deltaTime)
		{
			currentRedArcValue -= deltaTime / redArcDuration;
			if (currentRedArcValue < 0f)
			{
				currentRedArcValue = 0f;
			}
		}
	}
	
}