using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Tap note attached to an Arc, judged early/late by offset thresholds of ±25, ±50 and ±100 ms via IArcTapJudgementReceiver.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ArcTap : Note, INote, IComparable<INote>, IArcTapJudgementReceiver
	{
		/// <summary>Whether a judgement request has already been registered with IJudgementService for this note.</summary>
		private bool judgementRequestSent;
	
		private bool isHit;
	
		/// <summary>Cached check of whether Arc.Sfx names a real sound effect rather than an empty value or "none".</summary>
		private bool isSfx;
	
		/// <summary>Whether the arc tap hitsound has already been played for the current playthrough/seek state.</summary>
		private bool sfxPlayed;
	
		/// <summary>Arc tap sprite fetched from ISkinService, lazily loaded on the first render or on ReloadSkin.</summary>
		private Texture texture;
	
		/// <summary>Taps within ±1 ms of this note, linked by ArcTapNoteGroup so the tap can draw connection lines to this arc tap.</summary>
		public HashSet<Tap> ConnectedTaps { get; } = new HashSet<Tap>();
	
		public Arc Arc { get; set; }
	
		/// <summary>Horizontal hit-width multiplier, defaulting to 1 and applied to the mesh scale during rendering and collider generation.</summary>
		public float Width { get; set; }
	
		public float WorldX => Arc.WorldXAt(Timing);
	
		public float WorldY => Arc.WorldYAt(Timing);
	
		public string Sfx => Arc.Sfx;
	
		public override ArcEvent Clone()
		{
			ArcTap clone = new ArcTap();
			clone.Timing = Timing;
			clone.Arc = Arc;
			clone.Width = Width;
			clone.TimingGroup = TimingGroup;
			return clone;
		}
	
		public override void Assign(ArcEvent newValues)
		{
			Timing = newValues.Timing;
			if (TimingGroupChangedFrom == int.MinValue)
			{
				TimingGroupChangedFrom = TimingGroup;
			}
			TimingGroup = newValues.TimingGroup;
			ArcTap arcTap = (ArcTap)newValues;
			Arc = arcTap.Arc;
			Width = arcTap.Width;
		}
	
		/// <summary>Marks the note as already judged and sfx-played when seeking past it, keeping judge state consistent after a jump.</summary>
		public void ResetJudgeTo(int timing)
		{
			bool passed = timing > Timing;
			judgementRequestSent = passed;
			isHit = passed;
			sfxPlayed = passed;
		}
	
		public void Rebuild()
		{
			RecalculateFloorPosition();
		}
	
		public void ReloadSkin()
		{
			texture = Services.Skin.GetArcTapSkin(this);
			isSfx = !string.IsNullOrEmpty(Arc.Sfx) && Arc.Sfx != "none";
		}
	
		public override void GenerateColliderTriangles(int timing, List<Vector3> vertices, List<int> triangles)
		{
			Mesh arcTapMesh = Services.Render.ArcTapMesh;
			vertices.Clear();
			triangles.Clear();
			arcTapMesh.GetVertices(vertices);
			arcTapMesh.GetTriangles(triangles, 0);
	
			double floorPosition = TimingGroupInstance.GetFloorPosition(timing);
			float z = ArcFormula.FloorPositionToZ(FloorPosition - floorPosition, TimingGroup);
			float worldX = Arc.WorldXAt(Timing);
			float worldY = Arc.WorldYAt(Timing);
	
			GroupProperties groupProperties = TimingGroupInstance.GroupProperties;
			Vector3 fallDirection = groupProperties.FallDirection;
			float x = worldX + z * fallDirection.x;
			float y = worldY + z * fallDirection.y;
			float zPos = z * fallDirection.z;
	
			Vector3 scale = groupProperties.ScaleIndividual;
			float scaleX = scale.x * Width;
	
			if (vertices.Count <= 0)
			{
				return;
			}
	
			for (int i = 0; i < vertices.Count; i++)
			{
				Vector3 vertex = vertices[i];
				Vector3 scaled = vertex.Multiply(new Vector3(scaleX, scale.y, scale.z));
				vertices[i] = new Vector3(x + scaled.x, y + scaled.y, zPos + scaled.z);
			}
		}
	
		public void UpdateJudgement(int currentTiming, GroupProperties groupProperties)
		{
			if (!judgementRequestSent)
			{
				if (currentTiming <= Timing)
				{
					RequestJudgement(groupProperties);
					judgementRequestSent = true;
				}
			}
			if (currentTiming < Timing)
			{
				return;
			}
			if (!sfxPlayed)
			{
				Services.Hitsound.PlayArcTapHitsound(Timing, Arc.Sfx, isFromJudgement: false);
				sfxPlayed = true;
			}
		}
	
		public void UpdateRender(int currentTiming, double currentFloorPosition, GroupProperties groupProperties)
		{
			if (isHit && !groupProperties.NoClip)
			{
				return;
			}
			if (texture == null)
			{
				texture = Services.Skin.GetArcTapSkin(this);
				isSfx = !string.IsNullOrEmpty(Arc.Sfx) && Arc.Sfx != "none";
			}
	
			float z = ArcFormula.FloorPositionToZ(FloorPosition - currentFloorPosition, TimingGroup);
			Vector3 fallDirection = groupProperties.FallDirection;
			float x = Arc.WorldXAt(Timing) + z * fallDirection.x;
			float y = Arc.WorldYAt(Timing) + z * fallDirection.y;
			float zPos = z * fallDirection.z;
	
			Vector3 scale = groupProperties.ScaleIndividual;
			scale.x *= Width;
	
			Matrix4x4 matrix = groupProperties.GroupMatrix * Matrix4x4.TRS(
				new Vector3(x, y, zPos),
				groupProperties.RotationIndividual,
				scale);
	
			float fade = ArcFormula.CalculateFadeOutAlpha(z - 5f);
			Color color = groupProperties.Color;
			color.a *= fade;
	
			Services.Render.DrawArcTap(isSfx, texture, matrix, color, IsSelected);
	
			if (!groupProperties.NoShadow)
			{
				Matrix4x4 shadow = matrix * Matrix4x4.Translate(new Vector3(0f, 0f - y, 0f));
				Services.Render.DrawArcTapShadow(shadow, color);
			}
		}
	
		public int CompareTo(INote other)
		{
			return Timing.CompareTo(other.Timing);
		}
	
		public void ProcessArcTapJudgement(int offset, GroupProperties props)
		{
			JudgementResult judgementResult;
			if (offset >= 100)
			{
				judgementResult = JudgementResult.MissLate;
			}
			else if (offset >= 50)
			{
				judgementResult = JudgementResult.GoodLate;
			}
			else if (offset >= 25)
			{
				judgementResult = JudgementResult.PerfectLate;
			}
			else if (offset >= -25)
			{
				judgementResult = JudgementResult.Max;
			}
			else if (offset >= -50)
			{
				judgementResult = JudgementResult.PerfectEarly;
			}
			else if (offset >= -100)
			{
				judgementResult = JudgementResult.GoodEarly;
			}
			else
			{
				judgementResult = JudgementResult.MissEarly;
			}
	
			JudgementResult mappedResult = props.MapJudgementResult(judgementResult);
			Vector3 judgementOffset = props.CurrentJudgementOffset;
	
			bool isSfxParticle = Arc.Sfx != "none" && Arc.Sfx != "";
			Services.Particle.PlayTapParticle(
				new Vector3(
					judgementOffset.x + Arc.WorldXAt(Timing),
					judgementOffset.y + Arc.WorldYAt(Timing),
					judgementOffset.z),
				mappedResult,
				isSfxParticle);
	
			Services.Particle.PlayTextParticle(
				new Vector3(
					judgementOffset.x + Arc.WorldXAt(Timing),
					judgementOffset.y + Arc.WorldYAt(Timing),
					judgementOffset.z),
				mappedResult,
				Option<int>.Some(offset));
	
			Services.Score.ProcessJudgement(mappedResult, Option<int>.Some(offset));
			isHit = true;
	
			if (mappedResult != JudgementResult.MissEarly && mappedResult != JudgementResult.MissLate && mappedResult != JudgementResult.MissMapped)
			{
				Services.Hitsound.PlayArcTapHitsound(Timing, Arc.Sfx, isFromJudgement: true);
			}
		}
	
		/// <summary>Registers an ArcTapJudgementRequest that auto-judges the note at its own timing and expires 120 ms later.</summary>
		private void RequestJudgement(GroupProperties props)
		{
			ArcTapJudgementRequest request = default;
			request.ExpireAtTiming = Timing + 120;
			request.AutoAtTiming = Timing;
			request.X = Arc.WorldXAt(Timing);
			request.Y = Arc.WorldYAt(Timing);
			request.Width = Width;
			request.Receiver = this;
			request.Properties = props;
			Services.Judgement.Request(request);
		}
	
		public ArcTap()
		{
			Width = 1f;
			TotalCombo = 1;
			TimingGroupChangedFrom = int.MinValue;
			TimingGroup = int.MinValue;
		}
	}
	
}