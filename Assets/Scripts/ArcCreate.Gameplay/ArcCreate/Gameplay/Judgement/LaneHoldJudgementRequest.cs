using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Queued with JudgementService for a single lane-hold tick or hold highlight flash, resolved by an input handler or by expiry pruning.</summary>
	public struct LaneHoldJudgementRequest
	{
		/// <summary>Earliest chart timing at which an input handler will accept this request.</summary>
		public int StartAtTiming;
	
		/// <summary>Chart timing at which the request counts as expired, producing a late/miss judgement if still pending.</summary>
		public int ExpireAtTiming;
	
		/// <summary>Reference timing used to compute the offset passed to the receiver when autoplay resolves the request.</summary>
		public int AutoAtTiming;
	
		public float Lane;
	
		/// <summary>True when resolving this request should score a hold tick; false when it only triggers the hold highlight flash.</summary>
		public bool IsJudgement;
	
		/// <summary>Hold that owns the request and processes the resulting judgement.</summary>
		public Hold Receiver;
	
		/// <summary>Timing group properties supplying hitbox sizing, autoplay routing, and judgement result mapping.</summary>
		public GroupProperties Properties;
	}
	
}