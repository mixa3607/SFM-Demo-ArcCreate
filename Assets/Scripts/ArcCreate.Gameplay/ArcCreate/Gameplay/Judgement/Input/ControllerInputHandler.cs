using ArcCreate.Utility;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>Placeholder input handler selected for controller input mode (InputMode == 3) that performs no judgement handling, leaving all request queues untouched.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class ControllerInputHandler : IInputHandler
	{
		public void PollInput()
		{
		}
	
		public void HandleTapRequests(int currentTiming, UnorderedList<LaneTapJudgementRequest> laneTapRequests, UnorderedList<ArcTapJudgementRequest> arcTapRequests)
		{
		}
	
		public void HandleLaneHoldRequests(int currentTiming, UnorderedList<LaneHoldJudgementRequest> requests)
		{
		}
	
		public void HandleArcRequests(int currentTiming, UnorderedList<ArcJudgementRequest> requests)
		{
		}
	
		public void ResetJudge()
		{
		}
	}
	
}