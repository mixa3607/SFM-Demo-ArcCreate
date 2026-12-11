using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class ExpChannel : ValueChannel
{
	private ValueChannel num;

	private ValueChannel exp;

	public ExpChannel()
	{
		Reset();
	}

	public ExpChannel(ValueChannel num, ValueChannel exp)
	{
		Reset();
		this.num = num;
		this.exp = exp;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		num = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
		exp = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		return new List<object>
		{
			serialization.AddUnitAndGetId(num),
			serialization.AddUnitAndGetId(exp)
		};
	}

	public override float ValueAt(int timing)
	{
		float numValue = num.ValueAt(timing);
		float expValue = exp.ValueAt(timing);
		return Mathf.Pow(numValue, expValue);
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield return num;
		yield return exp;
	}
}
