using System.Collections.Generic;
using ArcCreate.Data;
using ArcCreate.Gameplay.Judgement;

namespace ArcCreate.Gameplay.Score
{
	/// <summary>Scoring contract implemented by ScoreService, exposing the live score/combo state, judgement intake, and the play result snapshot.</summary>
	public interface IScoreService
	{
		int CurrentScore { get; }
	
		int CurrentCombo { get; }
	
		int NoteCount { get; }
	
		/// <summary>Returns the judgements recorded since the last clear, which consumers drain each frame.</summary>
		List<JudgementResult> GetJudgementsThisFrame();
	
		/// <summary>Clears the per-frame judgement buffer after consumers have processed it.</summary>
		void ClearJudgementsThisFrame();
	
		/// <summary>Records a judgement, updates combo/judge counters, and queues its score contribution for delayed interpolation.</summary>
		void ProcessJudgement(JudgementResult result, Option<int> offset);
	
		/// <summary>Rebuilds score state for a resume at the given hit count and note total, seeding the max judgement count accordingly.</summary>
		void ResetScoreTo(int hitCount, int totalCombo);
	
		void UpdateDisplay();
	
		/// <summary>Advances pending score events toward their final values based on the current chart timing.</summary>
		void UpdateScore(int currentTiming);
	
		/// <summary>Builds the end-of-play result payload from the accumulated judge counts, max combo, and offset statistics.</summary>
		PlayResult GetPlayResult();
	}
	
}