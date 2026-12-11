using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.InputFeedback;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Gameplay.Particle;
using ArcCreate.Gameplay.Render;
using ArcCreate.Gameplay.Score;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>A lane tap note that enqueues a lane-tap judgement near its timing and renders its skin plus connection lines to nearby arc taps.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class Tap : Note, INote, IComparable<INote>, ILaneTapJudgementReceiver
	{
		/// <summary>Set once a LaneTapJudgementRequest has been enqueued so the note is never judged twice.</summary>
		private bool judgementRequestSent;
	
		/// <summary>Set after the tap has been judged; suppresses rendering unless the timing group has NoClip enabled.</summary>
		private bool isHit;
	
		/// <summary>Cached tap sprite from the skin service, refreshed by ReloadSkin.</summary>
		private Texture texture;
	
		/// <summary>Skin-provided tint multiplied with the group color when drawing lines to connected arc taps.</summary>
		private Color connectionLineColor;
	
		/// <summary>Arc taps within one timing unit of this tap; maintained by TapNoteGroup and drawn as connection lines.</summary>
		public HashSet<ArcTap> ConnectedArcTaps { get; }
	
		/// <summary>Raw lane coordinate, converted to world X through ArcFormula.LaneToWorldX.</summary>
		public float Lane { get; set; }
	
		public override ArcEvent Clone()
		{
			Tap tap = new Tap();
			tap.Timing = Timing;
			tap.TimingGroup = TimingGroup;
			tap.Lane = Lane;
			return tap;
		}
	
		public override void Assign(ArcEvent newValues)
		{
			base.Assign(newValues);
			Lane = ((Tap)newValues).Lane;
		}
	
		/// <summary>Restores the requested/hit flags to reflect whether the given replay timing is already past this note.</summary>
		public void ResetJudgeTo(int timing)
		{
			judgementRequestSent = timing > Timing;
			isHit = timing > Timing;
		}
	
		public void Rebuild()
		{
			RecalculateFloorPosition();
		}
	
		public void ReloadSkin()
		{
			(texture, connectionLineColor) = Services.Skin.GetTapSkin(this);
		}
	
		public int CompareTo(INote other)
		{
			return Timing.CompareTo(other.Timing);
		}
	
		public override void GenerateColliderTriangles(int timing, List<Vector3> vertices, List<int> triangles)
		{
			Mesh tapMesh = Services.Render.TapMesh;
			vertices.Clear();
			triangles.Clear();
			tapMesh.GetVertices(vertices);
			tapMesh.GetTriangles(triangles, 0);
	
			TimingGroup timingGroupInstance = TimingGroupInstance;
			double floorPosition = timingGroupInstance.GetFloorPosition(timing);
			double fp = FloorPosition - floorPosition;
			float z = ArcFormula.FloorPositionToZ(fp, TimingGroup);
			float laneX = ArcFormula.LaneToWorldX(Lane);
	
			GroupProperties groupProperties = TimingGroupInstance.GroupProperties;
			Vector3 fallDirection = groupProperties.FallDirection;
			float x = laneX + z * fallDirection.x;
			float y = z * fallDirection.y;
			float zz = z * fallDirection.z;
	
			GroupProperties scaleProperties = TimingGroupInstance.GroupProperties;
			Vector3 scale = scaleProperties.ScaleIndividual;
			scale.z *= ArcFormula.CalculateTapSizeScalar(z);
	
			for (int i = 0; i < vertices.Count; i++)
			{
				Vector3 vertexOffset = vertices[i].Multiply(scale);
				vertices[i] = new Vector3(x + vertexOffset.x, y + vertexOffset.y, zz + vertexOffset.z);
			}
		}
	
		/// <summary>Enqueues a lane-tap judgement expiring 120ms after the note timing, once per note.</summary>
		public void UpdateJudgement(int currentTiming, GroupProperties groupProperties)
		{
			if (judgementRequestSent || currentTiming > Timing)
			{
				return;
			}
	
			LaneTapJudgementRequest request = new LaneTapJudgementRequest
			{
				ExpireAtTiming = Timing + 120,
				AutoAtTiming = Timing,
				Lane = Lane,
				Receiver = this,
				Properties = groupProperties,
			};
			Services.Judgement.Request(request);
			judgementRequestSent = true;
		}
	
		/// <summary>Draws the tap sprite and its arc-tap connection lines at the current floor position, applying fade-out and group transforms.</summary>
		public void UpdateRender(int currentTiming, double currentFloorPosition, GroupProperties groupProperties)
		{
			if (isHit && !groupProperties.NoClip)
			{
				return;
			}
	
			if (texture == null)
			{
				(texture, connectionLineColor) = Services.Skin.GetTapSkin(this);
			}
	
			double fp = FloorPosition - currentFloorPosition;
			float z = ArcFormula.FloorPositionToZ(fp, TimingGroup);
			float laneX = ArcFormula.LaneToWorldX(Lane);
	
			Vector3 fallDirection = groupProperties.FallDirection;
			float x = laneX + z * fallDirection.x;
			float y = z * fallDirection.y;
			float zz = z * fallDirection.z;
	
			Quaternion rotation = groupProperties.RotationIndividual;
			Vector3 scale = groupProperties.ScaleIndividual;
			scale.z *= ArcFormula.CalculateTapSizeScalar(z);
	
			Matrix4x4 matrix = groupProperties.GroupMatrix * Matrix4x4.TRS(new Vector3(x, y, zz), rotation, scale);
			float fadeOutAlpha = ArcFormula.CalculateFadeOutAlpha(z);
	
			Color color = groupProperties.Color;
			Color tapColor = new Color(color.r, color.g, color.b, color.a * fadeOutAlpha);
			Services.Render.DrawTap(texture, matrix, tapColor, IsSelected);
	
			if (groupProperties.NoConnection)
			{
				return;
			}
	
			Color connectionColor = new Color(
				color.r * connectionLineColor.r,
				color.g * connectionLineColor.g,
				color.b * connectionLineColor.b,
				color.a * connectionLineColor.a * fadeOutAlpha);
	
			foreach (ArcTap connectedArcTap in ConnectedArcTaps)
			{
				GroupProperties arcTapGroupProperties = connectedArcTap.TimingGroupInstance.GroupProperties;
				if (arcTapGroupProperties.NoConnection)
				{
					return;
				}
	
				float arcTapX = connectedArcTap.Arc.WorldXAt(connectedArcTap.Timing);
				float arcTapY = connectedArcTap.Arc.WorldYAt(connectedArcTap.Timing);
				Vector3 connectionOffset = new Vector3(arcTapX - laneX, arcTapY - 0.2f, 0f);
				Quaternion connectionRotation = Quaternion.LookRotation(connectionOffset, Vector3.up);
				Vector3 connectionScale = new Vector3(1f, 1f, connectionOffset.magnitude);
				Matrix4x4 connectionMatrix = Matrix4x4.TRS(Vector3.zero, connectionRotation, connectionScale);
				Services.Render.DrawConnectionLine(matrix * connectionMatrix, connectionColor);
			}
		}
	
		/// <summary>Maps a timing offset to a judgement result, then spawns tap/text particles, updates score, and plays lane feedback and hitsound on non-miss results.</summary>
		public void ProcessLaneTapJudgement(int offset, GroupProperties props)
		{
			Vector3 judgementOffset = props.CurrentJudgementOffset;
	
			JudgementResult judgementResult;
			if (offset < 100)
			{
				if (offset < 50)
				{
					if (offset < 25)
					{
						if (offset < -25)
						{
							if (offset < -50)
							{
								judgementResult = ((offset >= -100) ? JudgementResult.GoodEarly : JudgementResult.MissEarly);
							}
							else
							{
								judgementResult = JudgementResult.PerfectEarly;
							}
						}
						else
						{
							judgementResult = JudgementResult.Max;
						}
					}
					else
					{
						judgementResult = JudgementResult.PerfectLate;
					}
				}
				else
				{
					judgementResult = JudgementResult.GoodLate;
				}
			}
			else
			{
				judgementResult = JudgementResult.MissLate;
			}
	
			JudgementResult result = props.MapJudgementResult(judgementResult);
	
			float worldX = ArcFormula.LaneToWorldX(Lane);
			Services.Particle.PlayTapParticle(
				new Vector3(judgementOffset.x + worldX, judgementOffset.y, judgementOffset.z),
				result,
				isSFX: false);
	
			Services.Particle.PlayTextParticle(
				new Vector3(worldX + judgementOffset.x, judgementOffset.y, judgementOffset.z),
				result,
				Option<int>.Some(offset));
	
			Services.Score.ProcessJudgement(result, Option<int>.Some(offset));
			isHit = true;
	
			if (result != JudgementResult.MissEarly && result != JudgementResult.MissLate && result != JudgementResult.MissMapped)
			{
				int lane = (int)Math.Round((double)Lane);
				Services.InputFeedback.LaneFeedback(lane);
				Services.Hitsound.PlayTapHitsound(Timing);
			}
		}
	
		private void RequestJudgement(GroupProperties props)
		{
			LaneTapJudgementRequest request = new LaneTapJudgementRequest
			{
				ExpireAtTiming = Timing + 120,
				AutoAtTiming = Timing,
				Lane = Lane,
				Receiver = this,
				Properties = props,
			};
			Services.Judgement.Request(request);
		}
	
		public Tap()
		{
			ConnectedArcTaps = new HashSet<ArcTap>();
			TotalCombo = 1;
			TimingGroup = int.MinValue;
			TimingGroupChangedFrom = int.MinValue;
		}
	}
	
}