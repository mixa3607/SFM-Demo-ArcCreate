using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Pending lane-tap judgement submitted to IJudgementService, which routes it to the autoplay or manual request queue based on Properties.Autoplay.</summary>
	public struct LaneTapJudgementRequest
	{
		/// <summary>Timing at which an unanswered request is pruned and forced through the receiver as a late miss (typically note timing + 120ms).</summary>
		public int ExpireAtTiming;
	
		/// <summary>Reference note timing; the input handler reports the hit offset as currentTiming - AutoAtTiming.</summary>
		public int AutoAtTiming;
	
		public float Lane;
	
		/// <summary>Note that receives ProcessLaneTapJudgement once the request is resolved or expires.</summary>
		public ILaneTapJudgementReceiver Receiver;
	
		/// <summary>Timing group properties of the originating note, supplying autoplay routing and judgement mapping.</summary>
		public GroupProperties Properties;
	}
	
}