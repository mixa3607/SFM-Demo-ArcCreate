using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel that yields the reciprocal (1 / target) of its single child channel's value.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class InverseChannel : ValueChannel
	{
		/// <summary>The denominator channel; its value at a timing is inverted to produce this channel's value.</summary>
		private ValueChannel target;
	
		public InverseChannel()
		{
		}
	
		public InverseChannel(ValueChannel channel)
		{
			target = channel;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			target = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(serialization.AddUnitAndGetId(target));
			return properties;
		}
	
		public override float ValueAt(int timing)
		{
			return 1f / target.ValueAt(timing);
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return target;
		}
	}
	
}