using System.Collections.Generic;
using ArcCreate.Gameplay.Judgement.Input;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Debug visualization contract consumed by the judgement/input handlers to draw touch, arc, hit and miss state via JudgementDebug, with NoOpJudgementDebug as the disabled implementation.</summary>
	public interface IJudgementDebug
	{
		void SetTouchState(List<TouchInput> currentInputs);
	
		void ShowAssignedFinger(int color, int assignedFingerId);
	
		void ShowExistsArc(int color, bool exists);
	
		void ShowFingerHit(int color, int fingerId);
	
		void ShowFingerMiss(int color, int fingerId);
	
		/// <summary>Sets the grace indicator slider to graceValue and shows the grace object only while graceValue exceeds Mathf.Epsilon.</summary>
		void ShowGrace(float graceValue);
	
		/// <summary>Drives the per-color lock indicator slider and toggles the locked object based on lockValue exceeding Mathf.Epsilon.</summary>
		void ShowInputLock(int color, float lockValue);
	}
	
}