using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Value channel that clamps channel a into the range bounded below by b and above by c, with the lower bound taking priority.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ClampChannel : ValueChannel
	{
		private ValueChannel a;
	
		private ValueChannel b;
	
		private ValueChannel c;
	
		public ClampChannel()
		{
			base.Reset();
		}
	
		public ClampChannel(ValueChannel value, ValueChannel lowerBound, ValueChannel upperBound)
		{
			base.Reset();
			this.a = value;
			this.b = lowerBound;
			this.c = upperBound;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			a = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			b = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
			c = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(serialization.AddUnitAndGetId(a));
			properties.Add(serialization.AddUnitAndGetId(b));
			properties.Add(serialization.AddUnitAndGetId(c));
			return properties;
		}
	
		public override float ValueAt(int timing)
		{
			float value = a.ValueAt(timing);
			float lowerBound = b.ValueAt(timing);
			float upperBound = c.ValueAt(timing);
			if (lowerBound > value)
			{
				return lowerBound;
			}
			return (value > upperBound) ? upperBound : value;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield return a;
			yield return b;
			yield return c;
		}
	}
	
}