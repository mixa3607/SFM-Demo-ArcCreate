using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Per-arc judgement request queued with JudgementService and consumed by input handlers, carrying its timing window, arc, and judgement callback.</summary>
	public struct ArcJudgementRequest
	{
		/// <summary>Earliest timing at which the arc may accept input; may be advanced by 100ms when EarlyJudgement applies to the first judgement.</summary>
		public int StartAtTiming;
	
		/// <summary>Timing at or after which the request is removed and reported as expired.</summary>
		public int ExpireAtTiming;
	
		/// <summary>Timing at which autoplay resolves the request without input.</summary>
		public int AutoAtTiming;
	
		/// <summary>The arc note this request judges; its timing range drives collision checks.</summary>
		public Arc Arc;
	
		/// <summary>True for combo-affecting judgements; false for highlight-only requests that must not affect score.</summary>
		public bool IsJudgement;
	
		/// <summary>Callback target notified via ProcessArcJudgement when the request resolves or expires.</summary>
		public IArcJudgementReceiver Receiver;
	
		/// <summary>Timing group properties supplying judgement size/offset, autoplay routing, and SloppyJudgement behavior.</summary>
		public GroupProperties Properties;
	}
	
}