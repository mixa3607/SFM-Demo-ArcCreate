using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel that picks one of three branch channels by comparing a control value against a threshold at the requested timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ConditionalChannel : ValueChannel
	{
		/// <summary>Channel whose value at the timing is compared against the threshold channel.</summary>
		private ValueChannel control;
	
		/// <summary>Channel supplying the comparison value for the control channel.</summary>
		private ValueChannel threshold;
	
		/// <summary>Branch evaluated when the control value is strictly greater than the threshold.</summary>
		private ValueChannel ifAbove;
	
		/// <summary>Branch evaluated when the control value equals the threshold.</summary>
		private ValueChannel ifEqual;
	
		/// <summary>Branch evaluated when the control value is strictly less than the threshold.</summary>
		private ValueChannel ifBelow;
	
		public ConditionalChannel()
		{
		}
	
		public ConditionalChannel(ValueChannel control, ValueChannel threshold, ValueChannel ifAbove, ValueChannel ifEqual, ValueChannel ifBelow)
		{
			this.ifEqual = ifEqual;
			this.ifBelow = ifBelow;
			this.control = control;
			this.threshold = threshold;
			this.ifAbove = ifAbove;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			control = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			threshold = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
			ifAbove = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
			ifEqual = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
			ifBelow = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(serialization.AddUnitAndGetId(control));
			properties.Add(serialization.AddUnitAndGetId(threshold));
			properties.Add(serialization.AddUnitAndGetId(ifAbove));
			properties.Add(serialization.AddUnitAndGetId(ifEqual));
			properties.Add(serialization.AddUnitAndGetId(ifBelow));
			return properties;
		}
	
		public override float ValueAt(int timing)
		{
			float controlValue = control.ValueAt(timing);
			float thresholdValue = threshold.ValueAt(timing);
			int comparison = controlValue.CompareTo(thresholdValue);
			ValueChannel result;
			if (comparison > 0)
			{
				result = ifAbove;
			}
			else if (comparison < 0)
			{
				result = ifBelow;
			}
			else
			{
				result = ifEqual;
			}
			return result.ValueAt(timing);
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return control;
			yield return threshold;
			yield return ifAbove;
			yield return ifEqual;
			yield return ifBelow;
		}
	}
	
}