using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public abstract class TriggerChannel : ValueChannel
{
	private Trigger[] triggers;

	protected ValueChannel BaseValue { get; private set; }

	public TriggerChannel(Trigger[] triggers)
	{
		BaseValue = ValueChannel.ConstantZeroChannel;
		this.triggers = triggers;
		foreach (Trigger trigger in triggers)
		{
			trigger.BindToChannel(this);
		}
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		triggers = new Trigger[properties.Count];
		for (int i = 0; i < triggers.Length; i++)
		{
			Trigger trigger = deserialization.GetUnitFromId<Trigger>(properties[i]);
			triggers[i] = trigger;
			trigger.BindToChannel(this);
		}
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		foreach (Trigger trigger in triggers)
		{
			list.Add(serialization.AddUnitAndGetId(trigger));
		}
		return list;
	}

	[EmmyDoc("Sets the base value of this channel.")]
	public TriggerChannel SetBaseValue(ValueChannel value)
	{
		BaseValue = value;
		return this;
	}

	public override float ValueAt(int timing)
	{
		foreach (Trigger trigger in triggers)
		{
			trigger.Poll(timing);
		}
		return CalculateAfterPoll(timing);
	}

	[MoonSharpHidden]
	public abstract void Dispatch(TriggerValueDispatchEvent value);

	protected abstract float CalculateAfterPoll(int timing);
}
