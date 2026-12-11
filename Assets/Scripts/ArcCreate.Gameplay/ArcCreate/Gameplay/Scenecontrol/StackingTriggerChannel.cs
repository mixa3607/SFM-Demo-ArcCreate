using System.Collections.Generic;
using ArcCreate.Utility;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Trigger channel that sums the eased values of overlapping dispatching events, folding each event into a running value once it expires.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class StackingTriggerChannel : TriggerChannel
	{
		private readonly UnorderedList<TriggerValueDispatchEvent> dispatchingEvents;
	
		/// <summary>Accumulated value of dispatch events that have already passed their end timing.</summary>
		private float currentValue;
	
		public StackingTriggerChannel()
			: base(new Trigger[0])
		{
			dispatchingEvents = new UnorderedList<TriggerValueDispatchEvent>(5);
		}
	
		public StackingTriggerChannel(Trigger[] triggers)
			: base(triggers)
		{
			dispatchingEvents = new UnorderedList<TriggerValueDispatchEvent>(5);
		}
	
		public override void Dispatch(TriggerValueDispatchEvent value)
		{
			dispatchingEvents.Add(value);
		}
	
		public override void Reset()
		{
			dispatchingEvents.Clear();
			currentValue = 0f;
		}
	
		/// <summary>Returns the base value plus finished-event contributions and the eased progress of still-active events at the given timing.</summary>
		protected override float CalculateAfterPoll(int timing)
		{
			float easedValueSum = 0f;
			for (int i = dispatchingEvents.Count - 1; i >= 0; i--)
			{
				TriggerValueDispatchEvent triggerValueDispatchEvent = dispatchingEvents[i];
				if (timing >= triggerValueDispatchEvent.StartTiming + triggerValueDispatchEvent.Duration)
				{
					currentValue += triggerValueDispatchEvent.Value;
					dispatchingEvents.RemoveAt(i);
				}
				else
				{
					float progress = (float)(timing - triggerValueDispatchEvent.StartTiming) / (float)triggerValueDispatchEvent.Duration;
					easedValueSum += triggerValueDispatchEvent.Easing(0f, triggerValueDispatchEvent.Value, progress);
				}
			}
			return BaseValue.ValueAt(timing) + currentValue + easedValueSum;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}