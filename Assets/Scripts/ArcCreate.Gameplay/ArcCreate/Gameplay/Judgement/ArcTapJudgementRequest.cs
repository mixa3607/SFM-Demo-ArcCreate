using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Judgement
{
	/// <summary>Queued arc tap judgement request polled by JudgementService and consumed by the input handlers, which collide touches against the arc tap's world position.</summary>
	public struct ArcTapJudgementRequest
	{
		/// <summary>Timing at which the request expires and is pruned as a miss by JudgementService.</summary>
		public int ExpireAtTiming;
	
		/// <summary>Reference arc tap timing; the judged offset is computed as currentTiming minus this value.</summary>
		public int AutoAtTiming;
	
		/// <summary>World X position of the arc tap, offset by the group's judgement offset during collision.</summary>
		public float X;
	
		/// <summary>World Y position of the arc tap, offset by the group's judgement offset during collision.</summary>
		public float Y;
	
		/// <summary>Arc tap width, scaled into the horizontal hitbox by the input handlers.</summary>
		public float Width;
	
		/// <summary>Callback target notified via ProcessArcTapJudgement when the request is hit or expires.</summary>
		public IArcTapJudgementReceiver Receiver;
	
		/// <summary>Timing group properties supplying judgement size, offset, and autoplay routing.</summary>
		public GroupProperties Properties;
	}
	
}