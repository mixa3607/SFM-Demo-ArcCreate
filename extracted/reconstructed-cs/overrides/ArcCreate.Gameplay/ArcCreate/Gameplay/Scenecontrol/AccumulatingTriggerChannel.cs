using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class AccumulatingTriggerChannel : TriggerChannel
{
	private TriggerValueDispatchEvent dispatching;

	private float currentValue;

	private bool isDispatchComplete = true;

	public AccumulatingTriggerChannel()
		: base(new Trigger[0])
	{
	}

	public AccumulatingTriggerChannel(Trigger[] triggers)
		: base(triggers)
	{
	}

	public override void Dispatch(TriggerValueDispatchEvent value)
	{
		if (!isDispatchComplete)
		{
			float percent = (value.StartTiming - dispatching.StartTiming) / (float)value.Duration;
			currentValue = dispatching.Easing(0f, dispatching.Value, percent) + currentValue;
		}
		isDispatchComplete = false;
		dispatching = value;
	}

	public override void Reset()
	{
		isDispatchComplete = true;
		currentValue = 0f;
	}

	protected override float CalculateAfterPoll(int timing)
	{
		if (!isDispatchComplete)
		{
			int endTiming = dispatching.StartTiming + dispatching.Duration;
			if (timing >= endTiming)
			{
				isDispatchComplete = true;
				currentValue = currentValue + dispatching.Value;
			}
		}
		if (!isDispatchComplete)
		{
			float percent = (timing - dispatching.StartTiming) / (float)dispatching.Duration;
			float easedValue = dispatching.Easing(0f, dispatching.Value, percent);
			return BaseValue.ValueAt(timing) + currentValue + easedValue;
		}
		return BaseValue.ValueAt(timing) + currentValue;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}
}
