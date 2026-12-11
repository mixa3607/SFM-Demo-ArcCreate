using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.GameplayCamera;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Gameplay.Particle;
using ArcCreate.Gameplay.Render;
using ArcCreate.Gameplay.Score;
using ArcCreate.Gameplay.Utility;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Long note rendered as a curved/straight arc between XStart/YStart and XEnd/YEnd, split into ArcSegmentData for drawing and judged at fixed intervals along its timing span.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class Arc : LongNote, ILongNote, INote, IComparable<INote>, IArcJudgementReceiver
	{
		private int numJudgementRequestsSent;
	
		private bool highlightRequestSent;
	
		private bool spawnedParticleThisFrame;
	
		private static bool isControllerMode;
	
		private bool highlight;
	
		private bool hasBeenHitOnce;
	
		private int flashCount;
	
		private float arcGroupAlpha = 1f;
	
		private int longParticleUntil = int.MinValue;
	
		private Arc firstArcOfBranch;
	
		private Texture arcCap;
	
		private Color heightIndicatorColor;
	
		private readonly List<ArcSegmentData> segments;
	
		private bool recursivelyCalled;
	
		private float arcRes;
	
		public float XStart { get; set; }
	
		public float YStart { get; set; }
	
		public float XEnd { get; set; }
	
		public float YEnd { get; set; }
	
		public int Color { get; set; }
	
		public bool IsTrace { get; set; }
	
		public string Sfx { get; set; }
	
		public float ArcResolutionMultiplier
		{
			get
			{
				return arcRes;
			}
			set
			{
				arcRes = ((value >= 0f) ? value : 1f);
			}
		}
	
		public ArcLineType LineType { get; set; }
	
		public Arc NextArc { get; set; }
	
		public Arc PreviousArc { get; set; }
	
		public IEnumerable<ArcTap> ArcTaps
		{
			get
			{
				foreach (ArcTap arcTap in Services.Chart.GetAll<ArcTap>())
				{
					if (arcTap.Arc == this)
					{
						yield return arcTap;
					}
				}
			}
		}
	
		public float SegmentLength
		{
			get
			{
				int duration = EndTiming - Timing;
				GroupProperties groupProperties = TimingGroupInstance.GroupProperties;
				float arcResolution = arcRes * groupProperties.ArcResolution;
				return ArcFormula.CalculateArcSegmentLength(duration, arcResolution);
			}
		}
	
		public bool ShouldDrawHeightIndicator
		{
			get
			{
				if (IsTrace)
				{
					return false;
				}
				if (YStart == YEnd)
				{
					return PreviousArc == null;
				}
				return true;
			}
		}
	
		public float ArcCapSize
		{
			get
			{
				if (IsTrace)
				{
					return 0.21f;
				}
				return 0.35f;
			}
		}
	
		public bool IsFirstArcOfGroup => PreviousArc == null;
	
		public bool IsFirstArcOfBranch
		{
			get
			{
				if (PreviousArc == null)
				{
					return true;
				}
				return PreviousArc.NextArc != this;
			}
		}
	
		public bool IsLastArcOfGroup => NextArc == null;
	
		public float CurrentDepth { get; private set; }
	
		public void ResetJudgeTo(int timing)
		{
			RecalculateJudgeTimings();
			highlight = highlight && timing >= Timing && timing <= EndTiming;
			longParticleUntil = int.MinValue;
			int combo = ComboAt(timing);
			bool wasHit = hasBeenHitOnce;
			numJudgementRequestsSent = combo;
			highlightRequestSent = false;
			arcGroupAlpha = 1f;
			hasBeenHitOnce = wasHit && timing >= Timing && timing <= EndTiming;
			for (int i = 0; i < segments.Count; i++)
			{
				ArcSegmentData value = segments[i];
				value.From = 0f;
				segments[i] = value;
			}
		}
	
		public override void RecalculateJudgeTimings()
		{
			TotalCombo = 0;
			FirstJudgeTime = double.MaxValue;
			TimeIncrement = double.MaxValue;
			if (IsTrace || EndTiming == Timing)
			{
				return;
			}
			TimingGroup timingGroup = TimingGroupInstance;
			float bpm = timingGroup.GetBpm(Timing);
			if (bpm == 0f)
			{
				return;
			}
			double absBpm = Math.Abs((double)bpm);
			double noteInterval = ((absBpm < 255.0) ? 30000.0 : 60000.0);
			TimeIncrement = noteInterval / absBpm / Values.TimingPointDensity;
			int count = (int)((double)(EndTiming - Timing) / TimeIncrement);
			int firstArcOffset = ((PreviousArc == null) ? 1 : 0);
			if (count > firstArcOffset)
			{
				TotalCombo = count - firstArcOffset;
				FirstJudgeTime = (double)firstArcOffset * TimeIncrement + (double)Timing;
			}
			else
			{
				TotalCombo = 1;
				FirstJudgeTime = (double)(Timing + (EndTiming - Timing) / 2);
			}
		}
	
		public void UpdateJudgement(int currentTiming, GroupProperties groupProperties)
		{
			int judgeStart = Timing - 100;
			if (!groupProperties.EarlyJudgement)
			{
				judgeStart = Timing;
			}
			if (!IsTrace)
			{
				if (currentTiming >= judgeStart && Timing < EndTiming)
				{
					RequestJudgement(groupProperties);
				}
				if (currentTiming >= Timing && Timing < EndTiming && !highlightRequestSent)
				{
					ArcJudgementRequest request = new ArcJudgementRequest
					{
						StartAtTiming = currentTiming,
						ExpireAtTiming = currentTiming + 50,
						AutoAtTiming = currentTiming,
						Arc = this,
						IsJudgement = false,
						Receiver = this,
						Properties = groupProperties
					};
					Services.Judgement.Request(request);
					highlightRequestSent = true;
				}
			}
			spawnedParticleThisFrame = false;
		}
	
		public void ProcessArcJudgement(bool isExpired, bool isJudgement, GroupProperties props)
		{
			int chartTiming = Services.Audio.ChartTiming;
			highlightRequestSent = false;
			float worldX = WorldXAt(chartTiming);
			float worldY = WorldYAt(chartTiming);
			if (!isExpired)
			{
				if (chartTiming > EndTiming + 240)
				{
					return;
				}
				if (!recursivelyCalled)
				{
					int until = chartTiming + 100;
					recursivelyCalled = true;
					NextArc?.SetGroupHighlight(highlight: true, until);
					highlight = true;
					longParticleUntil = until;
					recursivelyCalled = false;
				}
				if (!hasBeenHitOnce)
				{
					Services.Hitsound.PlayArcHitsound(Timing);
				}
				hasBeenHitOnce = true;
				JudgementResult result = props.MapJudgementResult(JudgementResult.Max);
				if (!isJudgement)
				{
					return;
				}
				if (!spawnedParticleThisFrame)
				{
					Vector3 offset = props.CurrentJudgementOffset;
					Services.Particle.PlayTextParticle(new Vector3(worldX + offset.x, worldY + offset.y, offset.z), result, Option<int>.None());
					spawnedParticleThisFrame = true;
				}
				Services.Score.ProcessJudgement(result, Option<int>.None());
			}
			else
			{
				if (!recursivelyCalled)
				{
					recursivelyCalled = true;
					NextArc?.SetGroupHighlight(highlight: false, int.MinValue);
					highlight = false;
					longParticleUntil = int.MinValue;
					recursivelyCalled = false;
				}
				JudgementResult result = props.MapJudgementResult(JudgementResult.MissLate);
				if (!isJudgement)
				{
					return;
				}
				if (!spawnedParticleThisFrame)
				{
					Vector3 offset = props.CurrentJudgementOffset;
					Services.Particle.PlayTextParticle(new Vector3(worldX + offset.x, worldY + offset.y, offset.z), result, Option<int>.None());
					spawnedParticleThisFrame = true;
				}
				Services.Score.ProcessJudgement(result, Option<int>.None());
			}
		}
	
		/// <summary>Emits ArcJudgementRequest objects for every combo point not yet sent (from numJudgementRequestsSent up to TotalCombo), spacing them by TimeIncrement.</summary>
		private void RequestJudgement(GroupProperties props)
		{
			int judgementIndex = numJudgementRequestsSent;
			if (judgementIndex < TotalCombo)
			{
				do
				{
					double judgeTiming = (double)judgementIndex * TimeIncrement + (double)Timing;
					int roundedTiming = (int)Math.Round(judgeTiming);
					int startAtTiming = roundedTiming;
					if (props.EarlyJudgement && judgementIndex == 0)
					{
						startAtTiming = roundedTiming - 100;
					}
					float maxIncrement = Mathf.Min((float)TimeIncrement, 2000f);
					int expireAtTiming = (int)Math.Round((double)((float)(judgementIndex + 2) * maxIncrement) + FirstJudgeTime);
					ArcJudgementRequest request = new ArcJudgementRequest
					{
						StartAtTiming = startAtTiming,
						ExpireAtTiming = expireAtTiming,
						AutoAtTiming = roundedTiming,
						Arc = this,
						IsJudgement = true,
						Receiver = this,
						Properties = props
					};
					Services.Judgement.Request(request);
					judgementIndex++;
				}
				while (judgementIndex < TotalCombo);
			}
			numJudgementRequestsSent = TotalCombo;
		}
	
		private void RequestHighlight(int timing, GroupProperties props)
		{
			ArcJudgementRequest request = new ArcJudgementRequest
			{
				StartAtTiming = timing,
				ExpireAtTiming = timing + 50,
				AutoAtTiming = timing,
				Arc = this,
				IsJudgement = false,
				Receiver = this,
				Properties = props
			};
			Services.Judgement.Request(request);
		}
	
		public override ArcEvent Clone()
		{
			Arc arc = new Arc
			{
				Timing = Timing,
				EndTiming = EndTiming,
				XStart = XStart,
				XEnd = XEnd,
				LineType = LineType,
				YStart = YStart,
				YEnd = YEnd,
				Color = Color,
				IsTrace = IsTrace
			};
			arc.TimingGroup = TimingGroup;
			arc.Sfx = Sfx;
			arc.ArcResolutionMultiplier = arcRes;
			return arc;
		}
	
		public override void Assign(ArcEvent newValues)
		{
			Timing = newValues.Timing;
			TimingGroup = newValues.TimingGroup;
			EndTiming = ((LongNote)newValues).EndTiming;
			Arc arc = (Arc)newValues;
			XStart = arc.XStart;
			XEnd = arc.XEnd;
			LineType = arc.LineType;
			YStart = arc.YStart;
			YEnd = arc.YEnd;
			Color = arc.Color;
			IsTrace = arc.IsTrace;
			TimingGroup = newValues.TimingGroup;
			Sfx = arc.Sfx;
			ArcResolutionMultiplier = arc.arcRes;
			foreach (ArcTap arcTap in ArcTaps)
			{
				arcTap.TimingGroup = newValues.TimingGroup;
			}
		}
	
		public override int ComboAt(int timing)
		{
			if (IsTrace)
			{
				return 0;
			}
			if (FirstJudgeTime > (double)timing)
			{
				return 0;
			}
			int totalCombo = TotalCombo;
			int combo = (int)(((double)timing - FirstJudgeTime) / TimeIncrement) + 1;
			if (combo < 0 || combo <= totalCombo)
			{
				if (combo < 0)
				{
					return 0;
				}
				return combo;
			}
			return totalCombo;
		}
	
		public void Rebuild()
		{
			if ((PreviousArc == null || PreviousArc.NextArc != this) && !recursivelyCalled)
			{
				recursivelyCalled = true;
				NextArc?.SetBranchFirst(this);
				firstArcOfBranch = this;
				recursivelyCalled = false;
			}
			RecalculateFloorPosition();
			RecalculateJudgeTimings();
			int inputMode = Settings.InputMode.Value;
			isControllerMode = inputMode == 1 || inputMode == 3;
			(Texture, Color) arcSkin = Services.Skin.GetArcSkin(this);
			arcCap = arcSkin.Item1;
			heightIndicatorColor = arcSkin.Item2;
			RebuildSegments();
		}
	
		public void ReloadSkin()
		{
			int inputMode = Settings.InputMode.Value;
			isControllerMode = inputMode == 1 || inputMode == 3;
			(Texture, Color) arcSkin = Services.Skin.GetArcSkin(this);
			arcCap = arcSkin.Item1;
			heightIndicatorColor = arcSkin.Item2;
		}
	
		public override void GenerateColliderTriangles(int timing, List<Vector3> vertices, List<int> triangles)
		{
			double floorPosition = TimingGroupInstance.GetFloorPosition(timing);
			float z = ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
			float worldX = ArcFormula.ArcXToWorld(XStart);
			float worldY = ArcFormula.ArcYToWorld(YStart);
			Vector3 fallDirection = TimingGroupInstance.GroupProperties.FallDirection;
			Vector3 pos = new Vector3(worldX + z * fallDirection.x, worldY + z * fallDirection.y, z * fallDirection.z);
			Vector3 scale = TimingGroupInstance.GroupProperties.ScaleIndividual;
			ArcMeshGenerator.GenerateColliderTriangles(this, vertices, triangles, pos, scale);
		}
	
		public void UpdateRender(int currentTiming, double currentFloorPosition, GroupProperties groupProperties)
		{
			float z = ArcFormula.FloorPositionToZ(FloorPosition - currentFloorPosition, TimingGroup);
			float worldX = ArcFormula.ArcXToWorld(XStart);
			float worldY = ArcFormula.ArcYToWorld(YStart);
			Vector3 fallDirection = groupProperties.FallDirection;
			float baseX = worldX + z * fallDirection.x;
			float baseY = worldY + z * fallDirection.y;
			Matrix4x4 groupTransform = groupProperties.GroupMatrix * Matrix4x4.TRS(new Vector3(baseX, baseY, z * fallDirection.z), groupProperties.RotationIndividual, groupProperties.ScaleIndividual);
			float redValue = Services.Skin.GetRedArcValue(Color);
			Color groupColor = groupProperties.Color;
			float groupAlpha = 1f;
			if (!IsTrace)
			{
				if (highlight)
				{
					flashCount = (flashCount + 1) % 5;
					groupAlpha = ((flashCount == 0) ? 0.85f : 1f);
					if (currentTiming >= Timing && currentTiming <= EndTiming)
					{
						Services.Camera.AddTiltToCamera(WorldXAt(currentTiming));
					}
				}
				else
				{
					Arc arc = ((firstArcOfBranch == null) ? this : firstArcOfBranch);
					groupAlpha = ((currentTiming < arc.Timing) ? 1f : 0.75f);
				}
				groupAlpha *= 0.8823592f;
			}
			float preFadeAlpha = Mathf.Min(groupAlpha, arcGroupAlpha) * groupColor.a;
			float fadedAlpha = preFadeAlpha;
			if (!IsTrace)
			{
				fadedAlpha = ArcFormula.CalculateFadeOutAlpha(z - 5f) * fadedAlpha;
			}
			int clipTiming;
			double clipFloorPosition;
			if (!hasBeenHitOnce && !IsTrace && !groupProperties.NoInput && Timing != EndTiming)
			{
				clipTiming = Timing;
				clipFloorPosition = FloorPosition;
			}
			else
			{
				clipTiming = currentTiming;
				clipFloorPosition = currentFloorPosition;
			}
			(bool, Matrix4x4, Vector4) updated = UpdateSegmentsAndArcCap(currentTiming, currentFloorPosition, clipTiming, clipFloorPosition, groupProperties.FallDirection, z, groupProperties.NoClip);
			bool hasCap = updated.Item1;
			Matrix4x4 capMatrix = updated.Item2;
			Vector4 capColor = updated.Item3;
			for (int i = 0; i < segments.Count; i++)
			{
				ArcSegmentData segment = segments[i];
				float startZ = ArcFormula.FloorPositionToZ(segment.FloorPosition - currentFloorPosition, segment.TimingGroup);
				float endZ = ArcFormula.FloorPositionToZ(segment.EndFloorPosition - currentFloorPosition, segment.TimingGroup);
				if (segment.From > 1f || (startZ < -100f && endZ < -100f) || (startZ > 53.5f && endZ > 53.5f) || (Timing != EndTiming && startZ == endZ))
				{
					continue;
				}
				Vector3 center = new Vector3((segment.StartPosition.x + segment.EndPosition.x) * 0.5f + baseX, (segment.StartPosition.y + segment.EndPosition.y) * 0.5f + baseY, (startZ + endZ) * 0.5f);
				float depth = Services.Camera.CalculateDepthSquared(center);
				(Matrix4x4, Matrix4x4, Vector4) matrices;
				if (EndTiming > Timing || IsTrace)
				{
					matrices = segment.GetMatrices(currentFloorPosition, groupProperties.FallDirection, z, baseY);
				}
				else
				{
					matrices = segment.GetMatricesSlam(currentFloorPosition, groupProperties.FallDirection, z, new Vector3(baseX, baseY, z * fallDirection.z), TimingGroupInstance, NextArc, 0.9f);
				}
				Matrix4x4 segmentMatrix = matrices.Item1;
				Matrix4x4 shadowMatrix = matrices.Item2;
				Vector4 cornerOffset = matrices.Item3;
				if (IsTrace)
				{
					Matrix4x4 matrix = groupTransform * segmentMatrix;
					Services.Render.DrawTraceSegment(matrix, new Color(groupColor.r, groupColor.g, groupColor.b, fadedAlpha), IsSelected, depth);
					if (!groupProperties.NoShadow)
					{
						Matrix4x4 matrix2 = groupTransform * shadowMatrix;
						Services.Render.DrawTraceShadow(matrix2, new Color(groupColor.r, groupColor.g, groupColor.b, fadedAlpha));
					}
				}
				else
				{
					float segmentFade = ArcFormula.CalculateFadeOutAlpha(startZ - 5f);
					Matrix4x4 matrix3 = groupTransform * segmentMatrix;
					float segmentAlpha = segmentFade * preFadeAlpha;
					Services.Render.DrawArcSegment(Color, highlight, matrix3, new Color(groupColor.r, groupColor.g, groupColor.b, segmentAlpha), IsSelected, redValue, segment.EndPosition.y + worldY, depth);
					if (!groupProperties.NoShadow)
					{
						Matrix4x4 matrix4 = groupTransform * shadowMatrix;
						Services.Render.DrawArcShadow(matrix4, new Color(1f, 1f, 1f, segmentAlpha), cornerOffset);
					}
				}
			}
			if (!groupProperties.NoHeightIndicator && (clipTiming <= Timing || groupProperties.NoClip) && !IsTrace && (YStart != YEnd || PreviousArc == null))
			{
				Matrix4x4 scale = Matrix4x4.Scale(new Vector3(1f, baseY - 0.075f, 1f));
				float r = heightIndicatorColor.r * groupColor.r;
				float g = heightIndicatorColor.g * groupColor.g;
				float b = heightIndicatorColor.b * groupColor.b;
				float a = heightIndicatorColor.a * groupColor.a * fadedAlpha;
				Services.Render.DrawHeightIndicator(groupTransform * scale, new Color(r, g, b, a));
			}
			if (!groupProperties.NoHead && (clipTiming <= Timing || groupProperties.NoClip) && PreviousArc == null)
			{
				if (!IsTrace)
				{
					ArcSegmentData first = segments[0];
					float headY = first.EndPosition.y + worldY;
					Services.Render.DrawArcHead(Color, highlight, groupTransform, new Color(groupColor.r, groupColor.g, groupColor.b, fadedAlpha), IsSelected, redValue, headY);
				}
				else
				{
					Services.Render.DrawTraceHead(groupTransform, new Color(groupColor.r, groupColor.g, groupColor.b, fadedAlpha), IsSelected);
				}
			}
			if (!groupProperties.NoArcCap && hasCap)
			{
				Matrix4x4 matrix = groupTransform * capMatrix;
				Color color = new Color(capColor.x * groupColor.r, capColor.y * groupColor.g, capColor.z * groupColor.b, capColor.w * groupColor.a);
				Services.Render.DrawArcCap(arcCap, matrix, color, isControllerMode);
			}
			if (currentTiming <= longParticleUntil && currentTiming >= Timing && currentTiming <= EndTiming)
			{
				Arc reference = ((firstArcOfBranch == null) ? this : firstArcOfBranch);
				Vector3 position = WorldSegmentedPosAt(currentTiming);
				Vector3 offset = groupProperties.CurrentJudgementOffset;
				Services.Particle.PlayArcParticle(Color, reference, new Vector3(position.x + offset.x, position.y + offset.y, position.z + offset.z));
			}
		}
	
		public int CompareTo(INote other)
		{
			LongNote otherNote = (LongNote)other;
			int timing = Timing;
			if (otherNote.Timing == Timing)
			{
				timing = EndTiming;
			}
			return timing.CompareTo(otherNote.EndTiming);
		}
	
		public float WorldXAt(int timing)
		{
			if (EndTiming != Timing)
			{
				float t = (float)(timing - Timing) / (float)(EndTiming - Timing);
				if (t < 0f)
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
				return ArcFormula.ArcXToWorld(ArcFormula.X(XStart, XEnd, t, LineType));
			}
			return ArcFormula.ArcXToWorld((timing > Timing) ? XEnd : XStart);
		}
	
		public float WorldYAt(int timing)
		{
			if (EndTiming != Timing)
			{
				float t = (float)(timing - Timing) / (float)(EndTiming - Timing);
				if (t < 0f)
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
				return ArcFormula.ArcYToWorld(ArcFormula.Y(YStart, YEnd, t, LineType));
			}
			return ArcFormula.ArcYToWorld((timing > Timing) ? YEnd : YStart);
		}
	
		public float ArcXAt(int timing)
		{
			if (EndTiming != Timing)
			{
				float t = (float)(timing - Timing) / (float)(EndTiming - Timing);
				if (t < 0f)
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
				return ArcFormula.X(XStart, XEnd, t, LineType);
			}
			return (timing > Timing) ? XEnd : XStart;
		}
	
		public float ArcYAt(int timing)
		{
			if (EndTiming != Timing)
			{
				float t = (float)(timing - Timing) / (float)(EndTiming - Timing);
				if (t < 0f)
				{
					t = 0f;
				}
				else if (t > 1f)
				{
					t = 1f;
				}
				return ArcFormula.Y(YStart, YEnd, t, LineType);
			}
			return (timing > Timing) ? YEnd : YStart;
		}
	
		public bool TryGetFirstSegement(out ArcSegmentData segment)
		{
			if (segments.Count < 1)
			{
				segment = default;
				return false;
			}
			segment = segments[0];
			return true;
		}
	
		public float WorldSegmentedXAt(int timing)
		{
			foreach (ArcSegmentData segment in segments)
			{
				if (timing < segment.Timing || timing > segment.EndTiming)
				{
					continue;
				}
				float worldX = ArcFormula.ArcXToWorld(XStart);
				if (segment.Timing == segment.EndTiming)
				{
					return worldX + segment.StartPosition.x;
				}
				float t = (float)(timing - segment.Timing) / (float)(segment.EndTiming - segment.Timing);
				return t * (segment.EndPosition.x - segment.StartPosition.x) + segment.StartPosition.x + worldX;
			}
			return WorldXAt(timing);
		}
	
		public float WorldSegmentedYAt(int timing)
		{
			foreach (ArcSegmentData segment in segments)
			{
				if (timing < segment.Timing || timing > segment.EndTiming)
				{
					continue;
				}
				float worldY = ArcFormula.ArcYToWorld(YStart);
				if (segment.Timing == segment.EndTiming)
				{
					return worldY + segment.StartPosition.y;
				}
				float t = (float)(timing - segment.Timing) / (float)(segment.EndTiming - segment.Timing);
				return t * (segment.EndPosition.y - segment.StartPosition.y) + segment.StartPosition.y + worldY;
			}
			return WorldYAt(timing);
		}
	
		public Vector3 WorldSegmentedPosAt(int timing)
		{
			foreach (ArcSegmentData segment in segments)
			{
				if (timing < segment.Timing || timing > segment.EndTiming)
				{
					continue;
				}
				float worldX = ArcFormula.ArcXToWorld(XStart);
				float worldY = ArcFormula.ArcYToWorld(YStart);
				if (segment.Timing == segment.EndTiming)
				{
					return new Vector3(segment.StartPosition.x + worldX, segment.StartPosition.y + worldY, 0f);
				}
				float t = (float)(timing - segment.Timing) / (float)(segment.EndTiming - segment.Timing);
				return new Vector3((segment.EndPosition.x - segment.StartPosition.x) * t + segment.StartPosition.x + worldX, (segment.EndPosition.y - segment.StartPosition.y) * t + segment.StartPosition.y + worldY, 0f);
			}
			return new Vector3(WorldXAt(timing), WorldYAt(timing), 0f);
		}
	
		private void RebuildSegments()
		{
			if (!Values.EnableArcRebuildSegment)
			{
				if (segments.Count != 0)
				{
					ArcSegmentData first = segments[0];
					int timingOffset = first.Timing;
					double floorOffset = first.FloorPosition;
					for (int i = 0; i < segments.Count; i++)
					{
						ArcSegmentData segment = segments[i];
						segment.FloorPosition = segment.FloorPosition - floorOffset + FloorPosition;
						segment.EndFloorPosition = segment.EndFloorPosition - floorOffset + FloorPosition;
						segment.Timing = Timing + segment.Timing - timingOffset;
						segment.EndTiming = Timing + segment.EndTiming - timingOffset;
						segments[i] = segment;
					}
					return;
				}
			}
			int timing = Timing;
			int current = Timing;
			double floor = TimingGroupInstance.GetFloorPosition(Timing);
			float worldXStart = ArcFormula.ArcXToWorld(XStart);
			float worldYStart = ArcFormula.ArcYToWorld(YStart);
			int termination = EndTiming;
			float worldXEnd = ArcFormula.ArcXToWorld(XEnd);
			float worldYEnd = ArcFormula.ArcYToWorld(YEnd);
			if (NextArc != null)
			{
				termination = NextArc.Timing;
				worldXEnd = ArcFormula.ArcXToWorld(NextArc.XStart);
				worldYEnd = ArcFormula.ArcYToWorld(NextArc.YStart);
			}
			int arcStart = Timing;
			int arcEnd = EndTiming;
			int index = 0;
			double previousFloor = floor;
			float startWorldX = worldXStart;
			float startWorldY = worldYStart;
			while (true)
			{
				GroupProperties groupProperties = TimingGroupInstance.GroupProperties;
				float segmentLength = ArcFormula.CalculateArcSegmentLength(arcEnd - arcStart, groupProperties.ArcResolution * arcRes);
				int next = current + (int)Math.Round((double)segmentLength);
				int segmentEnd = Math.Min(next, termination);
				float startRelativeX = startWorldX - worldXStart;
				float startRelativeY = startWorldY - worldYStart;
				double endFloor = TimingGroupInstance.GetFloorPosition(segmentEnd);
				float endWorldX;
				float endWorldY;
				if (segmentEnd == termination)
				{
					endWorldX = worldXEnd;
					endWorldY = worldYEnd;
				}
				else
				{
					endWorldX = WorldXAt(segmentEnd);
					endWorldY = WorldYAt(segmentEnd);
				}
				ArcSegmentData segment = new ArcSegmentData
				{
					Timing = timing,
					EndTiming = segmentEnd,
					TimingGroup = TimingGroup,
					StartPosition = new Vector3(startRelativeX, startRelativeY, 0f),
					EndPosition = new Vector3(endWorldX - worldXStart, endWorldY - worldYStart, 0f),
					FloorPosition = previousFloor,
					EndFloorPosition = endFloor,
					From = 0f
				};
				if (index >= segments.Count)
				{
					segments.Add(segment);
				}
				else
				{
					segments[index] = segment;
				}
				index++;
				if (next >= termination)
				{
					break;
				}
				arcEnd = EndTiming;
				timing = next;
				arcStart = Timing;
				current = next;
				previousFloor = endFloor;
				startWorldX = endWorldX;
				startWorldY = endWorldY;
			}
			for (int i = segments.Count - 1; i >= index; i--)
			{
				segments.RemoveAt(i);
			}
		}
	
		/// <summary>Refreshes each segment's From clip value and returns the arc-cap matrix/alpha for the current timing, or (false, default, zero) when no cap should be drawn.</summary>
		private (bool, Matrix4x4, Vector4) UpdateSegmentsAndArcCap(int currentTiming, double currentFloorPosition, int clipToTiming, double clipToFloorPosition, Vector3 fallDirection, float z, bool noclip)
		{
			for (int i = 0; i < segments.Count; i++)
			{
				ArcSegmentData segment = segments[i];
				float from;
				if (clipToTiming >= segment.EndTiming && currentTiming >= segment.EndTiming && !noclip)
				{
					from = 1f;
				}
				else if (clipToTiming > segment.Timing && !noclip)
				{
					from = (float)((clipToFloorPosition - segment.FloorPosition) / (segment.EndFloorPosition - segment.FloorPosition));
				}
				else
				{
					from = 0f;
				}
				segment.From = from;
				segments[i] = segment;
				if (currentTiming < segment.Timing || currentTiming >= segment.EndTiming)
				{
					continue;
				}
				float t = ((segment.EndFloorPosition == segment.FloorPosition) ? 0f : (float)((currentFloorPosition - segment.FloorPosition) / (segment.EndFloorPosition - segment.FloorPosition)));
				float x = (segment.EndPosition.x - segment.StartPosition.x) * t + segment.StartPosition.x - z * fallDirection.x;
				float y = (segment.EndPosition.y - segment.StartPosition.y) * t + segment.StartPosition.y - z * fallDirection.y;
				float segmentZ = (segment.EndPosition.z - segment.StartPosition.z) * t + segment.StartPosition.z - z * fallDirection.z;
				Quaternion rotation;
				if (isControllerMode)
				{
					float directionX = segment.EndPosition.x - segment.StartPosition.x;
					float directionY = segment.EndPosition.y - segment.StartPosition.y;
					if (IsTrace || (Mathf.Approximately(directionX, 0f) && Mathf.Approximately(directionY, 0f)))
					{
						return (false, default(Matrix4x4), Vector4.zero);
					}
					rotation = Quaternion.FromToRotation(Vector3.up, new Vector3(directionX, directionY, 0f));
				}
				else
				{
					rotation = Quaternion.identity;
				}
				float size = (IsTrace ? 0.21f : 0.35f);
				float alpha = (IsTrace ? 0.5f : 1f);
				Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(x, y, segmentZ), rotation, new Vector3(size, size, 1f));
				return (true, matrix, new Vector4(1f, 1f, 1f, alpha));
			}
			if (currentTiming <= Timing)
			{
				if (PreviousArc == null && !IsTrace && !isControllerMode)
				{
					float alpha = 1f - Mathf.Abs(z) / 100f;
					if (alpha < 0f)
					{
						alpha = 0f;
					}
					else if (alpha > 1f)
					{
						alpha = 1f;
					}
					float size = (1f - alpha) * 0.5f + 0.35f;
					Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(0f - z * fallDirection.x, 0f - z * fallDirection.y, 0f - z * fallDirection.z), Quaternion.identity, new Vector3(size, size, 1f));
					return (true, matrix, new Vector4(1f, 1f, 1f, alpha));
				}
			}
			else if (currentTiming >= EndTiming)
			{
				bool longEnough = EndTiming - Timing > 1;
				if ((Math.Abs(currentFloorPosition) < 100.0 || z != 0f) && NextArc == null && longEnough && !isControllerMode)
				{
					float alpha = 1f - (float)(currentTiming - EndTiming) / 120f;
					if (alpha < 0f)
					{
						alpha = 0f;
					}
					else if (alpha > 1f)
					{
						alpha = 1f;
					}
					float size = (IsTrace ? 0.21f : 0.35f);
					float startX = WorldXAt(Timing);
					float startY = WorldYAt(Timing);
					float endX = WorldXAt(EndTiming);
					float endY = WorldYAt(EndTiming);
					float x = endX - startX - z * fallDirection.x;
					float y = endY - startY - z * fallDirection.y;
					float zPos = 0f - z * fallDirection.z;
					float capAlpha = alpha * (IsTrace ? 0.5f : 1f);
					Matrix4x4 matrix = Matrix4x4.TRS(new Vector3(x, y, zPos), Quaternion.identity, new Vector3(size, size, 1f));
					return (true, matrix, new Vector4(1f, 1f, 1f, capAlpha));
				}
			}
			return (false, default(Matrix4x4), Vector4.zero);
		}
	
		/// <summary>Recursively propagates the highlight state and long-particle cutoff timing to subsequent arcs, guarded against re-entry by recursivelyCalled.</summary>
		private void SetGroupHighlight(bool highlight, int longParticleUntil)
		{
			if (!recursivelyCalled)
			{
				recursivelyCalled = true;
				NextArc?.SetGroupHighlight(highlight, longParticleUntil);
				this.highlight = highlight;
				this.longParticleUntil = longParticleUntil;
				recursivelyCalled = false;
			}
		}
	
		private void SetBranchFirst(Arc arc)
		{
			if (!recursivelyCalled)
			{
				recursivelyCalled = true;
				NextArc?.SetBranchFirst(arc);
				firstArcOfBranch = arc;
				recursivelyCalled = false;
			}
		}
	
		public Arc()
		{
			segments = new List<ArcSegmentData>();
			arcRes = 1f;
			TotalCombo = 1;
			TimingGroup = int.MinValue;
			TimingGroupChangedFrom = int.MinValue;
		}
	}
	
}