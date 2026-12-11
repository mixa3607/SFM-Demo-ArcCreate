using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scene controller module contract exposing note-group transform/judgement channels and drop-rate overrides, driven by Controller.UpdateController when the corresponding enable flag is set.</summary>
	public interface INoteGroupController : IController
	{
		bool EnableNoteGroupModule { get; set; }
	
		bool EnableDropRateModule { get; set; }
	
		ValueChannel AngleX { get; set; }
	
		ValueChannel AngleY { get; set; }
	
		ValueChannel JudgeSizeX { get; set; }
	
		ValueChannel JudgeSizeY { get; set; }
	
		ValueChannel JudgeOffsetX { get; set; }
	
		ValueChannel JudgeOffsetY { get; set; }
	
		ValueChannel JudgeOffsetZ { get; set; }
	
		ValueChannel RotationIndividualX { get; set; }
	
		ValueChannel RotationIndividualY { get; set; }
	
		ValueChannel RotationIndividualZ { get; set; }
	
		ValueChannel ScaleIndividualX { get; set; }
	
		ValueChannel ScaleIndividualY { get; set; }
	
		ValueChannel ScaleIndividualZ { get; set; }
	
		ValueChannel DropRate { get; set; }
	
		/// <summary>Applies the per-note group rotation/scale plus judge angle, size, and offset to the target timing group's GroupProperties.</summary>
		void UpdateNoteGroup(Quaternion rotation, Vector3 scale, Vector2 angle, Vector2 judgesize, Vector3 judgeoffset);
	
		/// <summary>Overrides the timing group's scenecontrol drop rate; implementations ignore the value unless EnableDropRateModule is true.</summary>
		void UpdateDropRate(float dropRate);
	}
	
}