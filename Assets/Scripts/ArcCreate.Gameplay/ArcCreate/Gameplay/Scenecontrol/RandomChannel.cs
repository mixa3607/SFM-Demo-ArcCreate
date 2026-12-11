using System;
using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel returning a uniformly random value between the min and max channels per timing, seeded for deterministic serialization.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class RandomChannel : ValueChannel
	{
		private Random randomGenerator;
	
		/// <summary>Seed persisted on serialization and used to rebuild the deterministic random generator on deserialization.</summary>
		private int seed;
	
		/// <summary>Channel providing the inclusive lower bound of the random range at each timing.</summary>
		private ValueChannel min;
	
		/// <summary>Channel providing the upper bound of the random range at each timing.</summary>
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
	
}