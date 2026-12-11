using System.Collections.Generic;
using ArcCreate.Utility;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class StackingTriggerChannel : TriggerChannel
{
	private readonly UnorderedList<TriggerValueDispatchEvent> dispatchingEvents;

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

	protected override float CalculateAfterPoll(int timing)
	{
		float num = 0f;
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
				float num2 = (float)(timing - triggerValueDispatchEvent.StartTiming) / (float)triggerValueDispatchEvent.Duration;
				num += triggerValueDispatchEvent.Easing(0f, triggerValueDispatchEvent.Value, num2);
			}
		}
		return BaseValue.ValueAt(timing) + currentValue + num;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}
}
