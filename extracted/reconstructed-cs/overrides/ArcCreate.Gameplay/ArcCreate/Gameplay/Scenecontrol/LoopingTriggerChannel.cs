using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class LoopingTriggerChannel : TriggerChannel
{
	private TriggerValueDispatchEvent dispatching;

	private float currentValue;

	private bool isDispatchComplete = true;

	public LoopingTriggerChannel()
		: base(new Trigger[0])
	{
	}

	public LoopingTriggerChannel(Trigger[] triggers)
		: base(triggers)
	{
	}

	public override void Dispatch(TriggerValueDispatchEvent value)
	{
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
		if (!isDispatchComplete && timing >= dispatching.StartTiming + dispatching.Duration)
		{
			isDispatchComplete = true;
			currentValue = dispatching.Value;
		}

		if (!isDispatchComplete)
		{
			float x = (timing - dispatching.StartTiming) / (float)dispatching.Duration;
			return BaseValue.ValueAt(timing) + dispatching.Easing(0f, dispatching.Value, x);
		}

		return BaseValue.ValueAt(timing) + currentValue;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}
}
