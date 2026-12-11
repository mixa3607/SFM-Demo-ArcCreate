using System;
using System.Collections.Generic;
using ArcCreate.Utility;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Periodic channel that ramps from min to max over each period (plus offset) using the chosen easing curve; created via ValueChannelBuilder.Saw.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class SawChannel : ValueChannel
	{
		private ValueChannel period;
	
		private ValueChannel offset;
	
		private ValueChannel min;
	
		private ValueChannel max;
	
		private Func<float, float, float, float> easingFunc;
	
		/// <summary>Easing name resolved through Easing.FromString and persisted during serialization.</summary>
		private string easing;
	
		public SawChannel()
		{
		}
	
		public SawChannel(string easing, ValueChannel period, ValueChannel min, ValueChannel max, ValueChannel offset)
		{
			this.easing = easing;
			easingFunc = Easing.FromString(easing);
			this.max = max;
			this.offset = offset;
			this.period = period;
			this.min = min;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			period = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			offset = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
			min = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
			max = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
			easing = (string)properties[4];
			easingFunc = Easing.FromString(easing);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> result = new List<object>();
			result.Add(serialization.AddUnitAndGetId(period));
			result.Add(serialization.AddUnitAndGetId(offset));
			result.Add(serialization.AddUnitAndGetId(min));
			result.Add(serialization.AddUnitAndGetId(max));
			result.Add(easing);
			return result;
		}
	
		/// <summary>Computes the wrapped phase (timing + offset) mod period and maps its normalized position into [min, max] via the easing function.</summary>
		public override float ValueAt(int timing)
		{
			float phase = (timing + offset.ValueAt(timing)) % period.ValueAt(timing);
			return easingFunc(min.ValueAt(timing), max.ValueAt(timing), phase / period.ValueAt(timing));
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return period;
			yield return offset;
			yield return min;
			yield return max;
		}
	}
	
}