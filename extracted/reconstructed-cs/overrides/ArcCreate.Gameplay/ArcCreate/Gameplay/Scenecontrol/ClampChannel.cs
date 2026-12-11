using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class ClampChannel : ValueChannel
{
	private ValueChannel a;

	private ValueChannel b;

	private ValueChannel c;

	public ClampChannel()
	{
		base.Reset();
	}

	public ClampChannel(ValueChannel a, ValueChannel b, ValueChannel c)
	{
		base.Reset();
		this.a = a;
		this.b = b;
		this.c = c;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		a = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
		b = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
		c = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		list.Add(serialization.AddUnitAndGetId(a));
		list.Add(serialization.AddUnitAndGetId(b));
		list.Add(serialization.AddUnitAndGetId(c));
		return list;
	}

	public override float ValueAt(int timing)
	{
		float num = a.ValueAt(timing);
		float num2 = b.ValueAt(timing);
		float num3 = c.ValueAt(timing);
		if (num2 > num)
		{
			return num2;
		}
		return (num > num3) ? num3 : num;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield return a;
		yield return b;
		yield return c;
	}
}
