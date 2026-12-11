using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Stateless value channel that exposes the current timing itself, surfaced to scenecontrol scripts as Context.CurrentTiming.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class CurrentTimingChannel : ValueChannel
	{
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return null;
		}
	
		/// <summary>Returns the input timing unchanged so the channel always evaluates to the current timing value.</summary>
		public override float ValueAt(int timing)
		{
			return timing;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}