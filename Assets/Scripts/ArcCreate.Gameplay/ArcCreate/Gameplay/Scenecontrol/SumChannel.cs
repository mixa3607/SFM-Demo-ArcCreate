using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel whose value at a timing is the sum of two operand channels; created by the '+' operator overloads on ValueChannel.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class SumChannel : ValueChannel
	{
		private ValueChannel a;
	
		private ValueChannel b;
	
		public SumChannel()
		{
			base.Reset();
		}
	
		public SumChannel(ValueChannel left, ValueChannel right)
		{
			base.Reset();
			this.a = left;
			this.b = right;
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
			return a.ValueAt(timing) + b.ValueAt(timing);
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return a;
			yield return b;
		}
	}
	
}