using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class SettingTriggerChannel : TriggerChannel
{
	private float currentValue;

	public SettingTriggerChannel()
		: base(new Trigger[0])
	{
	}

	public SettingTriggerChannel(Trigger[] triggers)
		: base(triggers)
	{
	}

	public override void Dispatch(TriggerValueDispatchEvent value)
	{
		currentValue = value.Value;
	}

	public override void Reset()
	{
		currentValue = 0f;
	}

	protected override float CalculateAfterPoll(int timing)
	{
		return currentValue;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}
}
