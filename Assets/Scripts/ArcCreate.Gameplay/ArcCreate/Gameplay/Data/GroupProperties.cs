using System.Collections.Generic;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Gameplay.Skin;
using UnityEngine;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Per-timing-group gameplay and render configuration, built from a RawTimingGroup and consumed by note rendering and judgement for every note in that group.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class GroupProperties
	{
		public string Name { get; set; }
	
		public string FileName { get; set; }
	
		public bool Editable { get; set; }
	
		public NoteSkinOverride SkinOverride { get; set; }
	
		public Color Color { get; set; }
	
		public Vector3 ScaleIndividual { get; set; }
	
		public Quaternion RotationIndividual { get; set; }
	
		public bool NoInput { get; set; }
	
		public bool NoClip { get; set; }
	
		public bool NoHeightIndicator { get; set; }
	
		public bool NoHead { get; set; }
	
		public bool NoShadow { get; set; }
	
		/// <summary>Suppresses the cap geometry that terminates the ends of arc notes.</summary>
		public bool NoArcCap { get; set; }
	
		/// <summary>Suppresses the connector geometry joining consecutive segments of an arc.</summary>
		public bool NoConnection { get; set; }
	
		public bool FadingHolds { get; set; }
	
		public bool IgnoreMirror { get; set; }
	
		public bool Autoplay { get; set; }
	
		public float AngleX { get; set; }
	
		public float AngleY { get; set; }
	
		public float JudgementSizeX { get; set; }
	
		public float JudgementSizeY { get; set; }
	
		public float JudgementOffsetX { get; set; }
	
		public float JudgementOffsetY { get; set; }
	
		public float JudgementOffsetZ { get; set; }
	
		public bool SloppyJudgement { get; set; }
	
		public bool EarlyJudgement { get; set; }
	
		public float ArcResolution { get; set; }
	
		public float DropRate { get; set; }
	
		private float dropRateSC;
	
		/// <summary>Fallback drop rate used when DropRate is NaN; the setter only updates this fallback while the getter prefers a non-NaN DropRate.</summary>
		public float DropRateSC
		{
			get
			{
				return float.IsNaN(DropRate) ? dropRateSC : DropRate;
			}
			set
			{
				dropRateSC = value;
			}
		}
	
		public float SCAngleX { get; set; }
	
		public float SCAngleY { get; set; }
	
		public float SCJudgementSizeX { get; set; }
	
		public float SCJudgementSizeY { get; set; }
	
		public float SCJudgementOffsetX { get; set; }
	
		public float SCJudgementOffsetY { get; set; }
	
		public float SCJudgementOffsetZ { get; set; }
	
		public Matrix4x4 GroupMatrix { get; set; }
	
		public bool Visible { get; set; }
	
		/// <summary>Per-group remapping applied to judged results before scoring and particle display.</summary>
		public Dictionary<JudgementResult, JudgementResult> JudgementMaps { get; private set; }
	
		/// <summary>Unit world-space direction that notes in this group fall along, derived from the group angles and the current mirror setting.</summary>
		public Vector3 FallDirection
		{
			get
			{
				float angleX = 90f - AngleX - SCAngleX;
				float angleY = SCAngleY + AngleY;
				float mirror = Settings.MirrorNotes.Value ? -1f : 1f;
				float yaw = mirror * angleY;
				const float Deg2Rad = 0.0174532924f;
				float sinAngleX = Mathf.Sin(angleX * Deg2Rad);
				return new Vector3(
					sinAngleX * Mathf.Sin(yaw * Deg2Rad),
					0f - Mathf.Cos(angleX * Deg2Rad),
					sinAngleX * Mathf.Cos(yaw * Deg2Rad));
			}
		}
	
		public Vector2 CurrentJudgementSize
		{
			get
			{
				return new Vector2(
					SCJudgementSizeX * JudgementSizeX,
					SCJudgementSizeY * JudgementSizeY);
			}
		}
	
		public Vector3 CurrentJudgementOffset
		{
			get
			{
				return new Vector3(
					SCJudgementOffsetX + JudgementOffsetX,
					SCJudgementOffsetY + JudgementOffsetY,
					SCJudgementOffsetZ + JudgementOffsetZ);
			}
		}
	
		public GroupProperties()
		{
			Editable = true;
			Color = Color.white;
			ScaleIndividual = Vector3.one;
			RotationIndividual = Quaternion.identity;
			JudgementSizeX = 1f;
			JudgementSizeY = 1f;
			ArcResolution = 1f;
			DropRate = float.NaN;
			dropRateSC = float.NaN;
			SCJudgementSizeX = 1f;
			SCJudgementSizeY = 1f;
			GroupMatrix = Matrix4x4.identity;
			Visible = true;
			JudgementMaps = new Dictionary<JudgementResult, JudgementResult>();
		}
	
		public GroupProperties(RawTimingGroup raw)
		{
			Editable = true;
			Color = Color.white;
			ScaleIndividual = Vector3.one;
			RotationIndividual = Quaternion.identity;
			JudgementSizeX = 1f;
			JudgementSizeY = 1f;
			ArcResolution = 1f;
			DropRate = float.NaN;
			dropRateSC = float.NaN;
			SCJudgementSizeX = 1f;
			SCJudgementSizeY = 1f;
			GroupMatrix = Matrix4x4.identity;
			Visible = true;
			JudgementMaps = new Dictionary<JudgementResult, JudgementResult>();
	
			Name = raw.Name;
			FileName = raw.File;
			SkinOverride = (NoteSkinOverride)raw.Side;
			FadingHolds = raw.FadingHolds;
			IgnoreMirror = raw.IgnoreMirror;
			NoInput = raw.NoInput;
			NoClip = raw.NoClip;
			NoHeightIndicator = raw.NoHeightIndicator;
			NoHead = raw.NoHead;
			NoShadow = raw.NoShadow;
			NoArcCap = raw.NoArcCap;
			NoConnection = raw.NoConnection;
			AngleX = raw.AngleX;
			AngleY = raw.AngleY;
			JudgementOffsetX = raw.JudgementOffsetX;
			JudgementOffsetY = raw.JudgementOffsetY;
			JudgementOffsetZ = raw.JudgementOffsetZ;
			JudgementSizeX = raw.JudgementSizeX;
			JudgementSizeY = raw.JudgementSizeY;
			SloppyJudgement = raw.SloppyJudgement;
			EarlyJudgement = raw.EarlyJudgement;
			ArcResolution = raw.ArcResolution;
			DropRate = raw.DropRate;
			dropRateSC = raw.DropRate;
			Editable = raw.Editable;
			Autoplay = raw.Autoplay;
	
			foreach (KeyValuePair<JudgementMap, JudgementMap> pair in raw.JudgementMaps)
			{
				JudgementMaps.Add((JudgementResult)pair.Key, (JudgementResult)pair.Value);
			}
		}
	
		public RawTimingGroup ToRaw()
		{
			RawTimingGroup raw = new RawTimingGroup
			{
				Name = Name,
				File = FileName,
				Side = (SideOverride)SkinOverride,
				FadingHolds = FadingHolds,
				NoInput = NoInput,
				NoHeightIndicator = NoHeightIndicator,
				NoHead = NoHead,
				NoShadow = NoShadow,
				NoClip = NoClip,
				NoArcCap = NoArcCap,
				NoConnection = NoConnection,
				DropRate = DropRate,
				AngleX = AngleX,
				AngleY = AngleY,
				JudgementOffsetX = JudgementOffsetX,
				JudgementOffsetY = JudgementOffsetY,
				JudgementOffsetZ = JudgementOffsetZ,
				JudgementSizeX = JudgementSizeX,
				JudgementSizeY = JudgementSizeY,
				SloppyJudgement = SloppyJudgement,
				EarlyJudgement = EarlyJudgement,
				ArcResolution = ArcResolution,
				Autoplay = Autoplay,
				IgnoreMirror = IgnoreMirror,
			};
	
			foreach (KeyValuePair<JudgementResult, JudgementResult> pair in JudgementMaps)
			{
				raw.JudgementMaps.Add((JudgementMap)pair.Key, (JudgementMap)pair.Value);
			}
	
			return raw;
		}
	
		/// <summary>Returns JudgementResult.Max for autoplay or non-manual input modes, otherwise maps the result through JudgementMaps and falls back to the original result.</summary>
		public JudgementResult MapJudgementResult(JudgementResult from)
		{
			if ((uint)Settings.InputMode.Value <= 1u || Autoplay)
			{
				return JudgementResult.Max;
			}
	
			if (!JudgementMaps.TryGetValue(from, out JudgementResult value))
			{
				return from;
			}
	
			return value;
		}
	}
	
}