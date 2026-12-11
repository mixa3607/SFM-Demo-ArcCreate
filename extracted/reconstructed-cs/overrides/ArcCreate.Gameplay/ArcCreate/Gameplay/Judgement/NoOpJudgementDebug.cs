using System.Collections.Generic;
using ArcCreate.Gameplay.Judgement.Input;

namespace ArcCreate.Gameplay.Judgement;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 1)]
public class NoOpJudgementDebug : IJudgementDebug
{
	public void SetTouchState(List<TouchInput> currentInputs)
	{
	}

	public void ShowAssignedFinger(int color, int assignedFingerId)
	{
	}

	public void ShowExistsArc(int color, bool exists)
	{
	}

	public void ShowFingerHit(int color, int fingerId)
	{
	}

	public void ShowFingerMiss(int color, int fingerId)
	{
	}

	public void ShowGrace(float v)
	{
	}

	public void ShowInputLock(int color, float v)
	{
	}
}
