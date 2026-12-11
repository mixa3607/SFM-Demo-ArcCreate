using System;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Common contract for every hittable chart object (tap, arc tap, hold, arc head), exposing timing, floor position, combo weight, and per-frame judgement/render lifecycle hooks.</summary>
	public interface INote : IComparable<INote>
	{
		int Timing { get; }
	
		double FloorPosition { get; }
	
		int TotalCombo { get; }
	
		/// <summary>Resets judge state as if playback had jumped to the given timing, restoring or clearing hit and judgement-request flags accordingly.</summary>
		void ResetJudgeTo(int timing);
	
		void Rebuild();
	
		void RecalculateFloorPosition();
	
		void ReloadSkin();
	
		/// <summary>Returns the portion of TotalCombo already accrued at the given timing, used when jumping mid-note without replaying judgements.</summary>
		int ComboAt(int timing);
	
		/// <summary>Called each frame before the note's timing to dispatch judgement requests and hitsounds, using the note's timing-group properties.</summary>
		void UpdateJudgement(int currentTiming, GroupProperties groupProperties);
	
		/// <summary>Called each frame to draw the note relative to the current playback timing and camera floor position, honoring visibility flags in the group properties.</summary>
		void UpdateRender(int currentTiming, double currentFloorPosition, GroupProperties groupProperties);
	}
	
}