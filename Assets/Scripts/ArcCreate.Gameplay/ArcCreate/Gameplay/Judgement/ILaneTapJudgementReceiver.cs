using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Implementor that resolves a lane tap judgement request when a touch input collides with its lane hitbox.</summary>
	public interface ILaneTapJudgementReceiver
	{
		/// <summary>Applies the judgement using the timing offset from the request's expiry timing and the owning group's properties.</summary>
		void ProcessLaneTapJudgement(int offset, GroupProperties properties);
	}
	
}