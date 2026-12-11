using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.InputFeedback;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Gameplay.Particle;
using ArcCreate.Gameplay.Score;
using ArcCreate.Utility;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Lane-anchored long note that consumes one tap judgement plus a stream of per-tick hold judgements until its end timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class Hold : LongNote, ILongNote, INote, IComparable<INote>, ILaneTapJudgementReceiver, ILaneHoldJudgementReceiver
	{
		private int flashCount;
	
		private bool highlight;
	
		/// <summary>Stays true until the player hits the note, allowing the initial tap judgement request to be sent.</summary>
		private bool locked = true;
	
		private bool tapJudgementRequestSent;
	
		/// <summary>Guards against dispatching more than one non-judging highlight request per hit.</summary>
		private bool holdHighlightRequestSent;
	
		/// <summary>Chart timing until which the hold particle keeps playing after the most recent hit; int.MinValue means inactive.</summary>
		private int longParticleUntil = int.MinValue;
	
		private int lastHitTime = int.MinValue;
	
		/// <summary>Count of per-tick hold judgement requests already dispatched, used as the next combo index for RequestHoldJudgement.</summary>
		private int numHoldJudgementRequestsSent;
	
		/// <summary>Prevents emitting duplicate judgement particles within a single frame; cleared each UpdateJudgement call.</summary>
		private bool spawnedParticleThisFrame;
	
		private Texture texture;
	
		public float Lane { get; set; }
	
		public bool IsLocked => locked;
	
		public override ArcEvent Clone()
		{
			Hold hold = new Hold();
			hold.Timing = Timing;
			hold.EndTiming = EndTiming;
			hold.TimingGroup = TimingGroup;
			hold.Lane = Lane;
			return hold;
		}
	
		public override void Assign(ArcEvent newValues)
		{
			Timing = newValues.Timing;
			TimingGroup = newValues.TimingGroup;
			EndTiming = ((LongNote)newValues).EndTiming;
			Lane = ((Hold)newValues).Lane;
		}
	
		public void ResetJudgeTo(int timing)
		{
			RecalculateJudgeTimings();
			highlight = false;
			locked = true;
			longParticleUntil = int.MinValue;
			tapJudgementRequestSent = false;
			int combo = ComboAt(timing);
			holdHighlightRequestSent = false;
			numHoldJudgementRequestsSent = combo;
			FloorPosition = TimingGroupInstance.GetFloorPosition(Timing);
		}
	
		/// <summary>Derives TotalCombo, FirstJudgeTime and TimeIncrement from the note's BPM, using a 30000 or 60000 base interval depending on whether BPM is below 255.</summary>
		public override void RecalculateJudgeTimings()
		{
			TotalCombo = 0;
			TimingGroup timingGroupInstance = TimingGroupInstance;
			double bpm = timingGroupInstance.GetBpm(Timing);
			if (bpm != 0.0 && EndTiming != Timing)
			{
				double absBpm = Math.Abs(bpm);
				double baseInterval = ((absBpm < 255.0) ? 30000.0 : 60000.0);
				TimeIncrement = baseInterval / absBpm / Values.TimingPointDensity;
				int combo = (int)((EndTiming - Timing) / TimeIncrement);
				if (combo > 1)
				{
					TotalCombo = combo - 1;
					FirstJudgeTime = Timing + TimeIncrement;
				}
				else
				{
					TotalCombo = 1;
					FirstJudgeTime = Timing;
				}
			}
			else
			{
				FirstJudgeTime = double.MaxValue;
				TimeIncrement = double.MaxValue;
			}
		}
	
		public void Rebuild()
		{
			RecalculateFloorPosition();
			RecalculateJudgeTimings();
		}
	
		public void ReloadSkin()
		{
			texture = Services.Skin.GetHoldSkin(this);
		}
	
		public override void GenerateColliderTriangles(int timing, List<Vector3> vertices, List<int> triangles)
		{
			Mesh holdMesh = Services.Render.HoldMesh;
			vertices.Clear();
			triangles.Clear();
			holdMesh.GetVertices(vertices);
			holdMesh.GetTriangles(triangles, 0);
			TimingGroup timingGroupInstance = TimingGroupInstance;
			double floorPosition = timingGroupInstance.GetFloorPosition(timing);
			float z = ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
			float endZ = ArcFormula.FloorPositionToZ(EndFloorPosition - floorPosition, TimingGroup);
			float laneX = ArcFormula.LaneToWorldX(Lane);
			GroupProperties groupProperties = TimingGroupInstance.GroupProperties;
			Vector3 fallDirection = groupProperties.FallDirection;
			float baseX = laneX + z * fallDirection.x;
			float baseY = z * fallDirection.y;
			float baseZ = z * fallDirection.z;
			Vector3 scale = groupProperties.ScaleIndividual;
			scale.z = (z - endZ) * scale.z;
			for (int i = 0; i < vertices.Count; i++)
			{
				Vector3 vertex = vertices[i].Multiply(scale);
				vertices[i] = new Vector3(baseX + vertex.x, baseY + vertex.y, baseZ + vertex.z);
			}
		}
	
		public void UpdateJudgement(int currentTiming, GroupProperties groupProperties)
		{
			if (currentTiming >= Timing - Values.MissJudgeWindow && locked && !tapJudgementRequestSent)
			{
				RequestTapJudgement(groupProperties);
				tapJudgementRequestSent = true;
			}
			if (currentTiming >= Timing)
			{
				RequestHoldJudgement(groupProperties);
			}
			if (currentTiming >= Timing && !holdHighlightRequestSent)
			{
				RequestHoldHighlight(currentTiming, groupProperties);
				holdHighlightRequestSent = true;
			}
			spawnedParticleThisFrame = false;
		}
	
		public void UpdateRender(int currentTiming, double currentFloorPosition, GroupProperties groupProperties)
		{
			if (texture == null)
			{
				texture = Services.Skin.GetHoldSkin(this);
			}
			float z = ArcFormula.FloorPositionToZ(FloorPosition - currentFloorPosition, TimingGroup);
			if ((!locked || groupProperties.NoInput) && !groupProperties.NoClip)
			{
				if (Timing <= currentTiming)
				{
					z = 0f;
				}
				double ratio = (currentFloorPosition - FloorPosition) / (EndFloorPosition - FloorPosition);
				if (ratio > 1.0)
				{
					return;
				}
			}
			float endZ = ArcFormula.FloorPositionToZ(EndFloorPosition - currentFloorPosition, TimingGroup);
			Vector3 fallDirection = groupProperties.FallDirection;
			Vector3 position = new Vector3(ArcFormula.LaneToWorldX(Lane) + z * fallDirection.x, z * fallDirection.y, z * fallDirection.z);
			Matrix4x4 matrix = groupProperties.GroupMatrix * Matrix4x4.TRS(position, groupProperties.RotationIndividual, groupProperties.ScaleIndividual);
			matrix *= MatrixUtility.Shear((z - endZ) * fallDirection);
			float alpha = 1f;
			if (highlight)
			{
				flashCount = (flashCount + 1) % Values.HoldFlashCycle;
				if (flashCount == 0)
				{
					alpha = Values.FlashHoldAlphaScalar;
				}
			}
			else if (currentTiming >= Timing)
			{
				if (!groupProperties.FadingHolds)
				{
					alpha = Values.MissedHoldAlphaScalar;
				}
				else
				{
					int fadeStart = Math.Max(lastHitTime + Values.HoldParticlePersistDuration, Timing);
					float progress = (currentTiming - fadeStart - Values.FadingHoldsFadeDelay) / (float)Values.FadingHoldsFadeDuration;
					alpha = Mathf.Lerp(1f, Values.MissedHoldAlphaScalar, progress);
				}
			}
			Color color = groupProperties.Color;
			color.a = alpha * Values.MaxHoldAlpha * color.a;
			Services.Render.DrawHold(texture, matrix, color, IsSelected, 0f, highlight);
			if (currentTiming <= longParticleUntil && currentTiming <= EndTiming)
			{
				Vector3 judgeOffset = groupProperties.CurrentJudgementOffset;
				Services.Particle.PlayHoldParticle(this, new Vector3(ArcFormula.LaneToWorldX(Lane) + judgeOffset.x, judgeOffset.y, judgeOffset.z));
			}
		}
	
		public int CompareTo(INote other)
		{
			LongNote longNote = (LongNote)other;
			int timing = Timing;
			if (longNote.Timing == Timing)
			{
				timing = EndTiming;
			}
			return timing.CompareTo(longNote.EndTiming);
		}
	
		public void ProcessLaneTapJudgement(int offset, GroupProperties props)
		{
			int chartTiming = Services.Audio.ChartTiming;
			if (!props.SloppyJudgement)
			{
				float deltaTiming = chartTiming - Time.unscaledDeltaTime * 1000f;
				if (deltaTiming > (float)EndTiming)
				{
					return;
				}
			}
			locked = false;
			tapJudgementRequestSent = false;
			longParticleUntil = chartTiming + Values.HoldParticlePersistDuration;
			lastHitTime = chartTiming;
			highlight = true;
			Services.InputFeedback.LaneFeedback((int)Math.Round(Lane));
			Vector3 judgeOffset = props.CurrentJudgementOffset;
			Services.Particle.PlayHoldParticle(this, new Vector3(ArcFormula.LaneToWorldX(Lane) + judgeOffset.x, judgeOffset.y, judgeOffset.z));
			Services.Hitsound.PlayTapHitsound(Timing);
			if (chartTiming < Timing)
			{
				FloorPosition = TimingGroupInstance.GetFloorPosition(chartTiming);
			}
		}
	
		/// <summary>Applies a single hold-tick judgement: refreshes highlight/lastHitTime, or resets them and scores a late miss when expired.</summary>
		public void ProcessLaneHoldJudgement(bool isExpired, bool isJudgement, GroupProperties props)
		{
			int chartTiming = Services.Audio.ChartTiming;
			if (!isJudgement)
			{
				holdHighlightRequestSent = false;
			}
			JudgementResult judgementResult;
			if (!isExpired)
			{
				lastHitTime = chartTiming;
				longParticleUntil = chartTiming + Values.HoldParticlePersistDuration;
				highlight = true;
				judgementResult = JudgementResult.Max;
			}
			else
			{
				longParticleUntil = int.MinValue;
				highlight = false;
				judgementResult = JudgementResult.MissLate;
			}
			JudgementResult result = props.MapJudgementResult(judgementResult);
			if (isJudgement)
			{
				Services.Score.ProcessJudgement(result, Option<int>.None());
				if (!spawnedParticleThisFrame)
				{
					PlayParticle(result, props.CurrentJudgementOffset);
					spawnedParticleThisFrame = true;
				}
			}
		}
	
		private void RequestTapJudgement(GroupProperties props)
		{
			Services.Judgement.Request(new LaneTapJudgementRequest
			{
				ExpireAtTiming = EndTiming + Values.HoldParticlePersistDuration,
				AutoAtTiming = Timing,
				Lane = Lane,
				Receiver = this,
				Properties = props
			});
		}
	
		private void RequestHoldJudgement(GroupProperties props)
		{
			while (numHoldJudgementRequestsSent < TotalCombo)
			{
				int startAtTiming = (int)Math.Round(numHoldJudgementRequestsSent * TimeIncrement + FirstJudgeTime);
				float duration = Mathf.Min((float)TimeIncrement, Values.LongNoteMaxJudgeWindow);
				Services.Judgement.Request(new LaneHoldJudgementRequest
				{
					StartAtTiming = startAtTiming,
					ExpireAtTiming = startAtTiming + (int)(duration * 2f),
					AutoAtTiming = startAtTiming,
					Lane = Lane,
					IsJudgement = true,
					Receiver = this,
					Properties = props
				});
				numHoldJudgementRequestsSent++;
			}
			numHoldJudgementRequestsSent = TotalCombo;
		}
	
		protected void RequestHoldHighlight(int timing, GroupProperties props)
		{
			Services.Judgement.Request(new LaneHoldJudgementRequest
			{
				StartAtTiming = timing,
				ExpireAtTiming = timing + Values.HoldHighlightPersistDuration,
				AutoAtTiming = timing,
				Lane = Lane,
				IsJudgement = false,
				Receiver = this,
				Properties = props
			});
		}
	
		private void PlayParticle(JudgementResult result, Vector3 judgeOffset)
		{
			Services.Particle.PlayTextParticle(new Vector3(ArcFormula.LaneToWorldX(Lane) + judgeOffset.x, judgeOffset.y, judgeOffset.z), result, Option<int>.None());
		}
	
		public Hold()
		{
			TotalCombo = 1;
			TimingGroup = int.MinValue;
		}
	}
	
}