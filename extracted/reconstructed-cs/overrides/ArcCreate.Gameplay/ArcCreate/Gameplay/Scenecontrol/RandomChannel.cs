using System;
using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class RandomChannel : ValueChannel
{
	private Random randomGenerator;

	private int seed;

	private ValueChannel min;

	private ValueChannel max;

	public RandomChannel()
	{
	}

	public RandomChannel(int seed, ValueChannel min, ValueChannel max)
	{
		randomGenerator = new Random(seed);
		this.seed = seed;
		this.min = min;
		this.max = max;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		seed = (int)(long)properties[0];
		randomGenerator = new Random(seed);
		min = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
		max = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		return new List<object>
		{
			seed,
			serialization.AddUnitAndGetId(min),
			serialization.AddUnitAndGetId(max)
		};
	}

	public override float ValueAt(int timing)
	{
		float minValue = min.ValueAt(timing);
		float maxValue = max.ValueAt(timing);
		return minValue + (float)randomGenerator.NextDouble() * (maxValue - minValue);
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield return min;
		yield return max;
	}
}
