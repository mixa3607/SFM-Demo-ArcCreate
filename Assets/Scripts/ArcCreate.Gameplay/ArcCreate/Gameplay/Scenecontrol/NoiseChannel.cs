using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel that samples Perlin/Fbm noise, mapped into a [min, max] range and driven by frequency and offset channels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class NoiseChannel : ValueChannel
	{
		/// <summary>Fbm octave count; values at or below 1 select single-octave Perlin noise instead.</summary>
		private ValueChannel octave;
	
		/// <summary>Scales the noise input coordinate, together with the timing-plus-offset value converted to seconds.</summary>
		private ValueChannel frequency;
	
		/// <summary>Lower bound of the output range the normalized noise is remapped into.</summary>
		private ValueChannel min;
	
		/// <summary>Upper bound of the output range the normalized noise is remapped into.</summary>
		private ValueChannel max;
	
		/// <summary>Timing offset in milliseconds added to the current timing before the /1000 seconds conversion.</summary>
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
	
		/// <summary>Reads child channels in the fixed serialized order: octave, frequency, min, max, offset.</summary>
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			octave = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			frequency = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
			min = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
			max = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
			offset = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
		}
	
		/// <summary>Writes child channels in the fixed order octave, frequency, min, max, offset, matching DeserializeProperties.</summary>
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
	
		/// <summary>Evaluates the noise with octave-clamped Fbm and remaps the result from [-1, 1] into the [min, max] range at the given timing.</summary>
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
	
		/// <summary>Exposes all child channels so name lookup and recursive unit traversal reach them.</summary>
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return octave;
			yield return frequency;
			yield return min;
			yield return max;
			yield return offset;
		}
	}
	
}