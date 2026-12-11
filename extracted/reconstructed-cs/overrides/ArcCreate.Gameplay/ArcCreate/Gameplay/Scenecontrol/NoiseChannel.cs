using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class NoiseChannel : ValueChannel
{
	private ValueChannel octave;

	private ValueChannel frequency;

	private ValueChannel min;

	private ValueChannel max;

	private ValueChannel offset;

	public NoiseChannel()
	{
	}

	public NoiseChannel(ValueChannel frequency, ValueChannel min, ValueChannel max, ValueChannel offset, ValueChannel octave)
	{
		this.octave = octave;
		this.offset = offset;
		this.frequency = frequency;
		this.min = min;
		this.max = max;
	}

	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
		octave = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
		frequency = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
		min = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
		max = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
		offset = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		return new List<object>
		{
			serialization.AddUnitAndGetId(octave),
			serialization.AddUnitAndGetId(frequency),
			serialization.AddUnitAndGetId(min),
			serialization.AddUnitAndGetId(max),
			serialization.AddUnitAndGetId(offset)
		};
	}

	public override float ValueAt(int timing)
	{
		float octaveValue = octave.ValueAt(timing);
		float offsetValue = offset.ValueAt(timing);
		float clampedOctave = (octaveValue > 1f) ? octaveValue : 1f;
		float frequencyValue = frequency.ValueAt(timing);
		float x = frequencyValue * (((float)timing + offsetValue) / 1000f);
		float noise = ((int)clampedOctave == 1) ? Perlin.Noise(x) : Perlin.Fbm(x, (int)clampedOctave);
		float minValue = min.ValueAt(timing);
		float maxValue = max.ValueAt(timing);
		float range = maxValue - minValue;
		return range * (noise * 0.5f + 0.5f) + minValue;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield return octave;
		yield return frequency;
		yield return min;
		yield return max;
		yield return offset;
	}
}
