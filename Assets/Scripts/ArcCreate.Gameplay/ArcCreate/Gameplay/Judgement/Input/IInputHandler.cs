using ArcCreate.Utility;

namespace ArcCreate.Gameplay.Judgement.Input
{
	/// <summary>Input-mode strategy consumed by JudgementService that samples player input and resolves each queued judgement request type.</summary>
	public interface IInputHandler
	{
		/// <summary>Samples raw device input for the current frame; called before the Handle* methods so newly pressed input can satisfy requests.</summary>
		void PollInput();
	
		/// <summary>Resolves or expires queued lane-tap and arc-tap requests for the current timing and removes resolved ones from the lists.</summary>
		void HandleTapRequests(int currentTiming, UnorderedList<LaneTapJudgementRequest> laneTapRequests, UnorderedList<ArcTapJudgementRequest> arcTapRequests);
	
		/// <summary>Resolves or expires queued lane-hold requests for the current timing and removes resolved ones from the list.</summary>
		void HandleLaneHoldRequests(int currentTiming, UnorderedList<LaneHoldJudgementRequest> requests);
	
		/// <summary>Resolves or expires queued arc requests for the current timing and removes resolved ones from the list.</summary>
		void HandleArcRequests(int currentTiming, UnorderedList<ArcJudgementRequest> requests);
	
		/// <summary>Drops any retained input/judgement state when requests are cleared or the input mode changes.</summary>
		void ResetJudge();
	}
	
}