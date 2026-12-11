using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol channel evaluating the modulo of two child channels (dividend % divisor); produced by the ValueChannel % operator.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ModuloChannel : ValueChannel
	{
		private ValueChannel a;
	
		private ValueChannel b;
	
		public ModuloChannel()
		{
			base.Reset();
		}
	
		public ModuloChannel(ValueChannel dividend, ValueChannel divisor)
		{
			base.Reset();
			this.a = dividend;
			this.b = divisor;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			object firstId = properties[0];
			a = deserialization.GetUnitFromId<ValueChannel>(firstId);
			object secondId = properties[1];
			b = deserialization.GetUnitFromId<ValueChannel>(secondId);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(serialization.AddUnitAndGetId(a));
			properties.Add(serialization.AddUnitAndGetId(b));
			return properties;
		}
	
		public override float ValueAt(int timing)
		{
			float numerator = a.ValueAt(timing);
			float denominator = b.ValueAt(timing);
			return numerator % denominator;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return a;
			yield return b;
		}
	}
	
}