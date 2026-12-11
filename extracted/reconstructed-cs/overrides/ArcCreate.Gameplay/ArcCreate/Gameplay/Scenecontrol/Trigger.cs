using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public abstract class Trigger : ISerializableUnit
{
	private TriggerChannel channel;

	[MoonSharpHidden]
	public TriggerValueDispatch TriggerDispatch { get; set; }

	[MoonSharpHidden]
	public void BindToChannel(TriggerChannel channel)
	{
		this.channel = channel;
	}

	[MoonSharpHidden]
	public abstract void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization);

	void ISerializableUnit.DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		DeserializeProperties(properties, deserialization);
	}

	[MoonSharpHidden]
	public abstract void Poll(int timing);

	[MoonSharpHidden]
	public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);

	[MoonSharpHidden]
	protected virtual void Dispatch(int timing)
	{
		TriggerValueDispatch triggerDispatch = TriggerDispatch;
		TriggerValueDispatchEvent value = new TriggerValueDispatchEvent
		{
			Value = triggerDispatch.Value.ValueAt(timing),
			Easing = triggerDispatch.Easing,
			StartTiming = timing,
			Duration = (int)Mathf.Max(1f, triggerDispatch.Duration.ValueAt(timing))
		};
		channel.Dispatch(value);
	}
}
