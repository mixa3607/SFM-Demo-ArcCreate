namespace ArcCreate.Gameplay.Score
{
	/// <summary>A pending score contribution queued by ScoreService at a chart timing and folded into currentScoreFull once Values.ScoreModifyDelay has elapsed.</summary>
	public struct ScoreEvent
	{
		/// <summary>Chart timing in milliseconds at which this contribution was registered, used to schedule its delayed application.</summary>
		public int Timing;
	
		/// <summary>Score amount to add; zero for a miss event, which exists only to reset the combo display.</summary>
		public double Score;
	}
	
}