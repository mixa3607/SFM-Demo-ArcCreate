using System;
using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol value channel that oscillates sinusoidally between its min and max channels, completing one cycle every period timings with the given phase offset.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 1)]
	[MoonSharpUserData]
	public class SineChannel : ValueChannel
	{
		/// <summary>Channel giving the length in timings of one full sine cycle.</summary>
		private ValueChannel period;
	
		/// <summary>Channel added to the current timing before evaluating the sine phase.</summary>
		private ValueChannel offset;
	
		/// <summary>Channel giving the lower bound that the sine output is mapped to.</summary>
		private ValueChannel min;
	
		/// <summary>Channel giving the upper bound that the sine output is mapped to.</summary>
		private ValueChannel max;
	
		public SineChannel()
		{
		}
	
		public SineChannel(ValueChannel period, ValueChannel min, ValueChannel max, ValueChannel offset)
		{
			this.period = period;
			this.min = min;
			this.max = max;
			this.offset = offset;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			period = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			offset = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
			min = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
			max = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				serialization.AddUnitAndGetId(period),
				serialization.AddUnitAndGetId(offset),
				serialization.AddUnitAndGetId(min),
				serialization.AddUnitAndGetId(max)
			};
		}
	
		/// <summary>Evaluates sin((timing + offset) * 2π / period) and linearly remaps the [-1, 1] range onto [min, max].</summary>
		public override float ValueAt(int timing)
		{
			float periodValue = period.ValueAt(timing);
			float angularFactor = 6.2831855f / periodValue;
			float minValue = min.ValueAt(timing);
			float maxValue = max.ValueAt(timing);
			float offsetValue = offset.ValueAt(timing);
			float sine = Mathf.Sin((offsetValue + timing) * angularFactor);
			return sine * (maxValue - minValue) + minValue;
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