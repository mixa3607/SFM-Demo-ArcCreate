using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel that evaluates to the greater of its two child channels at a given timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class MaxChannel : ValueChannel
	{
		private ValueChannel a;
	
		private ValueChannel b;
	
		public MaxChannel()
		{
			base.Reset();
		}
	
		public MaxChannel(ValueChannel channelA, ValueChannel channelB)
		{
			base.Reset();
			this.a = channelA;
			this.b = channelB;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			a = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			b = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				serialization.AddUnitAndGetId(a),
				serialization.AddUnitAndGetId(b)
			};
		}
	
		public override float ValueAt(int timing)
		{
			float aValue = a.ValueAt(timing);
			float bValue = b.ValueAt(timing);
			return (aValue > bValue) ? aValue : bValue;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return a;
			yield return b;
		}
	}
	
}