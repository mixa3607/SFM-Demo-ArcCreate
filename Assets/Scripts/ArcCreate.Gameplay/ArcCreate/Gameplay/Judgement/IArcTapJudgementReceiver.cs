using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Implemented by arc taps so TouchInputHandler can report a matched hit back to the owning note with its timing offset and group properties.</summary>
	public interface IArcTapJudgementReceiver
	{
		/// <summary>Resolves the hit from the signed timing offset in milliseconds (negative = early, positive = late) and applies the resulting judgement, particles, score, and hitsound.</summary>
		void ProcessArcTapJudgement(int offset, GroupProperties properties);
	}
	
}