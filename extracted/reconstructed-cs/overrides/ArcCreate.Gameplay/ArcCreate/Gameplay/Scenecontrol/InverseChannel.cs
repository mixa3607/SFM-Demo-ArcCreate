using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class InverseChannel : ValueChannel
{
	private ValueChannel target;

	public InverseChannel()
	{
	}

	public InverseChannel(ValueChannel channel)
	{
		target = channel;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		target = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		list.Add(serialization.AddUnitAndGetId(target));
		return list;
	}

	public override float ValueAt(int timing)
	{
		return 1f / target.ValueAt(timing);
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield return target;
	}
}
