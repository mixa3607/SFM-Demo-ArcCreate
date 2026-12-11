using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel that evaluates to the smaller of two child channels at a given timing, exposed through the Channel.Min builder.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class MinChannel : ValueChannel
	{
		private ValueChannel a;
	
		private ValueChannel b;
	
		public MinChannel()
		{
			Reset();
		}
	
		public MinChannel(ValueChannel firstChannel, ValueChannel secondChannel)
		{
			Reset();
			this.a = firstChannel;
			this.b = secondChannel;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			a = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			b = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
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
			float aValue = a.ValueAt(timing);
			float bValue = b.ValueAt(timing);
			if (!(aValue < bValue))
			{
				return bValue;
			}
			return aValue;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return a;
			yield return b;
		}
	}
	
}