using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Trigger channel that restarts its eased transition from zero each time a trigger event is dispatched, latching the final value once the event duration elapses.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class LoopingTriggerChannel : TriggerChannel
	{
		/// <summary>Trigger event currently being eased toward; replaced whenever a new event is dispatched.</summary>
		private TriggerValueDispatchEvent dispatching;
	
		/// <summary>Latched final value of the last completed dispatch, added on top of the base value.</summary>
		private float currentValue;
	
		/// <summary>True when no easing transition is in progress, either before any dispatch or after the last one finished.</summary>
		private bool isDispatchComplete = true;
	
		public LoopingTriggerChannel()
			: base(new Trigger[0])
		{
		}
	
		public LoopingTriggerChannel(Trigger[] triggers)
			: base(triggers)
		{
		}
	
		/// <summary>Discards any in-progress transition and starts easing from zero toward the new event's value.</summary>
		public override void Dispatch(TriggerValueDispatchEvent value)
		{
			isDispatchComplete = false;
			dispatching = value;
		}
	
		/// <summary>Cancels any in-progress transition and clears the latched value.</summary>
		public override void Reset()
		{
			isDispatchComplete = true;
			currentValue = 0f;
		}
	
		/// <summary>Returns the base value plus either the in-progress eased offset or the latched final value.</summary>
		protected override float CalculateAfterPoll(int timing)
		{
			if (!isDispatchComplete && timing >= dispatching.StartTiming + dispatching.Duration)
			{
				isDispatchComplete = true;
				currentValue = dispatching.Value;
			}
	
			if (!isDispatchComplete)
			{
				float percent = (timing - dispatching.StartTiming) / (float)dispatching.Duration;
				return BaseValue.ValueAt(timing) + dispatching.Easing(0f, dispatching.Value, percent);
			}
	
			return BaseValue.ValueAt(timing) + currentValue;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}