using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Callback implemented by chart objects (e.g. Arc) that receive the outcome of a scheduled ArcJudgementRequest.</summary>
	public interface IArcJudgementReceiver
	{
		/// <summary>Invoked when a requested judgement fires: isExpired marks a miss/late window, isJudgement grants hit effects and score, and properties supplies the timing group's judgement mapping and offsets.</summary>
		void ProcessArcJudgement(bool isExpired, bool isJudgement, GroupProperties properties);
	}
	
}