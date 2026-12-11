using ArcCreate.Gameplay.Data;
using ArcCreate.Utility;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>Stateless input handler that resolves queued judgement requests automatically, used by JudgementService for autoplay and as the base of AutoControllerInputHandler.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class AutoInputHandler : IInputHandler
	{
		public void PollInput()
		{
		}
	
		/// <summary>Removes every lane and arc tap request whose ExpireAtTiming has passed, judging it as a miss (offset 0).</summary>
		public void HandleTapRequests(int currentTiming, UnorderedList<LaneTapJudgementRequest> laneTapRequests, UnorderedList<ArcTapJudgementRequest> arcTapRequests)
		{
			for (int i = laneTapRequests.Count - 1; i >= 0; i--)
			{
				LaneTapJudgementRequest request = laneTapRequests[i];
				if (currentTiming >= request.ExpireAtTiming)
				{
					request.Receiver.ProcessLaneTapJudgement(0, request.Properties);
					laneTapRequests.RemoveAt(i);
				}
			}
			for (int j = arcTapRequests.Count - 1; j >= 0; j--)
			{
				ArcTapJudgementRequest request = arcTapRequests[j];
				if (currentTiming >= request.ExpireAtTiming)
				{
					request.Receiver.ProcessArcTapJudgement(0, request.Properties);
					arcTapRequests.RemoveAt(j);
				}
			}
		}
	
		/// <summary>Auto-judges each lane hold request once currentTiming reaches its AutoAtTiming, never reporting it as expired.</summary>
		public void HandleLaneHoldRequests(int currentTiming, UnorderedList<LaneHoldJudgementRequest> requests)
		{
			for (int i = requests.Count - 1; i >= 0; i--)
			{
				LaneHoldJudgementRequest request = requests[i];
				if (currentTiming >= request.AutoAtTiming)
				{
					request.Receiver.ProcessLaneHoldJudgement(isExpired: false, request.IsJudgement, request.Properties);
					requests.RemoveAt(i);
				}
			}
		}
	
		/// <summary>Auto-judges each arc request once currentTiming reaches its AutoAtTiming, never reporting it as expired.</summary>
		public void HandleArcRequests(int currentTiming, UnorderedList<ArcJudgementRequest> requests)
		{
			for (int i = requests.Count - 1; i >= 0; i--)
			{
				ArcJudgementRequest request = requests[i];
				if (currentTiming >= request.AutoAtTiming)
				{
					request.Receiver.ProcessArcJudgement(isExpired: false, request.IsJudgement, request.Properties);
					requests.RemoveAt(i);
				}
			}
		}
	
		public void ResetJudge()
		{
		}
	}
	
}