using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class BPMChannel : ValueChannel
{
	private TimingGroup group;

	public BPMChannel()
	{
	}

	public BPMChannel(int tg)
	{
		group = Services.Chart.GetTimingGroup(tg);
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		group = Services.Chart.GetTimingGroup((int)(long)properties[0]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		return new List<object> { group.GroupNumber };
	}

	public override float ValueAt(int timing)
	{
		return group.GetBpm(timing);
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}
}
