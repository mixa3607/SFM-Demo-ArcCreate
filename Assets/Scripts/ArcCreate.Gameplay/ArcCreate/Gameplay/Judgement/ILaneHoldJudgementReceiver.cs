using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Contract for objects (notably holds) that receive lane hold judgement callbacks from the judgement service, carrying the group properties used to map and render the result.</summary>
	public interface ILaneHoldJudgementReceiver
	{
		/// <summary>Invoked when a lane hold judgement fires; isExpired marks a missed hold, isJudgement requests score/particle processing, and properties supply judgement mapping and particle offsets.</summary>
		void ProcessLaneHoldJudgement(bool isExpired, bool isJudgement, GroupProperties properties);
	}
	
}