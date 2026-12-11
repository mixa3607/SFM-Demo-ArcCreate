using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scene controller bound to a single TimingGroup that applies its evaluated position, color, note-group and drop-rate channels to that group's properties each frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Controller for a timing group")]
	[MoonSharpUserData]
	public class NoteGroupController : Controller, IPositionController, IController, INoteGroupController, IColorController
	{
		private ValueChannel translationX;
		private ValueChannel translationY;
		private ValueChannel translationZ;
		private ValueChannel rotationX;
		private ValueChannel rotationY;
		private ValueChannel rotationZ;
		private ValueChannel scaleX;
		private ValueChannel scaleY;
		private ValueChannel scaleZ;
		private ValueChannel colorR;
		private ValueChannel colorG;
		private ValueChannel colorB;
		private ValueChannel colorH;
		private ValueChannel colorV;
		private ValueChannel colorA;
		private ValueChannel colorS;
		private ValueChannel angleX;
		private ValueChannel angleY;
		private ValueChannel judgeSizeX;
		private ValueChannel judgeSizeY;
		private ValueChannel judgeOffsetX;
		private ValueChannel judgeOffsetY;
		private ValueChannel judgeOffsetZ;
		private ValueChannel rotationIndividualX;
		private ValueChannel rotationIndividualY;
		private ValueChannel rotationIndividualZ;
		private ValueChannel scaleIndividualX;
		private ValueChannel scaleIndividualY;
		private ValueChannel scaleIndividualZ;
		private ValueChannel dropRate;
	
		/// <summary>Chart timing group whose GroupProperties receive the evaluated controller values; owned by the scene hierarchy.</summary>
		[MoonSharpHidden]
		public TimingGroup TimingGroup { get; set; }
	
		public ValueChannel TranslationX
		{
			get => translationX;
			set
			{
				translationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationY
		{
			get => translationY;
			set
			{
				translationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationZ
		{
			get => translationZ;
			set
			{
				translationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationX
		{
			get => rotationX;
			set
			{
				rotationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationY
		{
			get => rotationY;
			set
			{
				rotationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationZ
		{
			get => rotationZ;
			set
			{
				rotationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleX
		{
			get => scaleX;
			set
			{
				scaleX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleY
		{
			get => scaleY;
			set
			{
				scaleY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleZ
		{
			get => scaleZ;
			set
			{
				scaleZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel AngleX
		{
			get => angleX;
			set
			{
				angleX = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel AngleY
		{
			get => angleY;
			set
			{
				angleY = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel JudgeSizeX
		{
			get => judgeSizeX;
			set
			{
				judgeSizeX = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel JudgeSizeY
		{
			get => judgeSizeY;
			set
			{
				judgeSizeY = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel JudgeOffsetX
		{
			get => judgeOffsetX;
			set
			{
				judgeOffsetX = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel JudgeOffsetY
		{
			get => judgeOffsetY;
			set
			{
				judgeOffsetY = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel JudgeOffsetZ
		{
			get => judgeOffsetZ;
			set
			{
				judgeOffsetZ = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel RotationIndividualX
		{
			get => rotationIndividualX;
			set
			{
				rotationIndividualX = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel RotationIndividualY
		{
			get => rotationIndividualY;
			set
			{
				rotationIndividualY = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel RotationIndividualZ
		{
			get => rotationIndividualZ;
			set
			{
				rotationIndividualZ = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel ScaleIndividualX
		{
			get => scaleIndividualX;
			set
			{
				scaleIndividualX = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel ScaleIndividualY
		{
			get => scaleIndividualY;
			set
			{
				scaleIndividualY = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel ScaleIndividualZ
		{
			get => scaleIndividualZ;
			set
			{
				scaleIndividualZ = value;
				EnableNoteGroupModule = true;
			}
		}
	
		public ValueChannel DropRate
		{
			get => dropRate;
			set
			{
				dropRate = value;
				EnableDropRateModule = true;
			}
		}
	
		public ValueChannel ColorR
		{
			get => colorR;
			set
			{
				colorR = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorG
		{
			get => colorG;
			set
			{
				colorG = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorB
		{
			get => colorB;
			set
			{
				colorB = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorH
		{
			get => colorH;
			set
			{
				colorH = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorS
		{
			get => colorS;
			set
			{
				colorS = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorV
		{
			get => colorV;
			set
			{
				colorV = value;
				EnableColorModule = true;
			}
		}
	
		public ValueChannel ColorA
		{
			get => colorA;
			set
			{
				colorA = value;
				EnableColorModule = true;
			}
		}
	
		[MoonSharpHidden]
		public Vector3 DefaultTranslation => Vector3.zero;
	
		[MoonSharpHidden]
		public Quaternion DefaultRotation => Quaternion.identity;
	
		[MoonSharpHidden]
		public Vector3 DefaultScale => Vector3.one;
	
		[MoonSharpHidden]
		public Color DefaultColor => Color.white;
	
		public bool EnablePositionModule { get; set; }
	
		public bool EnableNoteGroupModule { get; set; }
	
		public bool EnableColorModule { get; set; }
	
		public bool EnableDropRateModule { get; set; }
	
		/// <summary>Writes the fully resolved color into the timing group's GroupProperties.Color.</summary>
		[MoonSharpHidden]
		public void UpdateColor(Color color)
		{
			TimingGroup.GroupProperties.Color = color;
		}
	
		/// <summary>Stores individual rotation/scale plus scroll angle and judge size/offset channels into GroupProperties for per-note rendering.</summary>
		[MoonSharpHidden]
		public void UpdateNoteGroup(Quaternion rotation, Vector3 scale, Vector2 angle, Vector2 judgesize, Vector3 judgeoffset)
		{
			GroupProperties groupProperties = TimingGroup.GroupProperties;
			groupProperties.SCAngleX = angle.x;
			groupProperties.SCAngleY = angle.y;
			groupProperties.SCJudgementSizeX = judgesize.x;
			groupProperties.SCJudgementSizeY = judgesize.y;
			groupProperties.SCJudgementOffsetX = judgeoffset.x;
			groupProperties.SCJudgementOffsetY = judgeoffset.y;
			groupProperties.SCJudgementOffsetZ = judgeoffset.z;
			groupProperties.RotationIndividual = rotation;
			groupProperties.ScaleIndividual = scale;
		}
	
		/// <summary>Sets GroupProperties.DropRateSC only while the drop-rate module is enabled.</summary>
		[MoonSharpHidden]
		public void UpdateDropRate(float dropRateValue)
		{
			if (EnableDropRateModule)
			{
				TimingGroup.GroupProperties.DropRateSC = dropRateValue;
			}
		}
	
		/// <summary>Applies translation/rotation/scale to this transform and publishes the resulting local-to-world matrix as GroupProperties.GroupMatrix.</summary>
		[MoonSharpHidden]
		public void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			transform.localPosition = translation;
			transform.localRotation = rotation;
			transform.localScale = scale;
			TimingGroup.GroupProperties.GroupMatrix = transform.localToWorldMatrix;
		}
	
		/// <summary>Toggles the controller's GameObject and mirrors its effective active state into GroupProperties.Visible so group notes hide with it.</summary>
		protected override void SetActive(bool active)
		{
			gameObject.SetActive(active);
			TimingGroup.GroupProperties.Visible = gameObject.activeInHierarchy;
		}
	}
	
}