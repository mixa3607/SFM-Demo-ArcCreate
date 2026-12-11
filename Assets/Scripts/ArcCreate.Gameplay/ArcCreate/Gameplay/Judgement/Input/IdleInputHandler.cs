using ArcCreate.Utility;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>No-op IInputHandler assigned by JudgementService for unrecognized input modes, so no player input is ever judged.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class IdleInputHandler : IInputHandler
	{
		public void PollInput()
		{
		}
	
		public void HandleTapRequests(int currentTiming, UnorderedList<LaneTapJudgementRequest> laneTapRequests, UnorderedList<ArcTapJudgementRequest> arcTapRequests)
		{
		}
	
		public void HandleArcRequests(int currentTiming, UnorderedList<ArcJudgementRequest> requests)
		{
		}
	
		public void HandleLaneHoldRequests(int currentTiming, UnorderedList<LaneHoldJudgementRequest> requests)
		{
		}
	
		public void ResetJudge()
		{
		}
	}
	
}