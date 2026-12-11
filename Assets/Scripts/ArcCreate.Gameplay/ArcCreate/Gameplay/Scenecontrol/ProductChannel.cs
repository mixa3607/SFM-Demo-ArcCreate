using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>ValueChannel whose ValueAt timing result is the product of two child channel values; constructed by the ValueChannel multiplication operators.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ProductChannel : ValueChannel
	{
		private ValueChannel a;
	
		private ValueChannel b;
	
		public ProductChannel()
		{
		}
	
		public ProductChannel(ValueChannel factorA, ValueChannel factorB)
		{
			this.a = factorA;
			this.b = factorB;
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
			float valueA = a.ValueAt(timing);
			float valueB = b.ValueAt(timing);
			return valueB * valueA;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return a;
			yield return b;
		}
	}
	
}