using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class MinChannel : ValueChannel
{
	private ValueChannel a;

	private ValueChannel b;

	public MinChannel()
	{
		Reset();
	}

	public MinChannel(ValueChannel a, ValueChannel b)
	{
		Reset();
		this.a = a;
		this.b = b;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		a = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
		b = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		list.Add(serialization.AddUnitAndGetId(a));
		list.Add(serialization.AddUnitAndGetId(b));
		return list;
	}

	public override float ValueAt(int timing)
	{
		float aValue = a.ValueAt(timing);
		float bValue = b.ValueAt(timing);
		if (!(aValue < bValue))
		{
			return bValue;
		}
		return aValue;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield return a;
		yield return b;
	}
}
