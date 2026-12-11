using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class FloorPositionChannel : ValueChannel
{
	private TimingGroup group;

	public FloorPositionChannel()
	{
		base.Reset();
	}

	public FloorPositionChannel(int tg)
	{
		base.Reset();
		group = Services.Chart.GetTimingGroup(tg);
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		group = Services.Chart.GetTimingGroup((int)properties[0]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		return new List<object> { group.GroupNumber };
	}

	public override float ValueAt(int timing)
	{
		return (float)group.GetFloorPosition(timing);
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}
}
