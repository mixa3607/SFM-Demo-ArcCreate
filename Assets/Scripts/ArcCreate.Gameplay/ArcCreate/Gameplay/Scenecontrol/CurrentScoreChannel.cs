using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Stateless scenecontrol value channel exposed as Context.CurrentScore that reads the live score from the score service.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class CurrentScoreChannel : ValueChannel
	{
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return null;
		}
	
		/// <summary>Ignores the requested timing and returns the current score, since this channel reflects live gameplay state.</summary>
		public override float ValueAt(int timing)
		{
			return Services.Score.CurrentScore;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	
		public CurrentScoreChannel()
		{
		}
	}
	
}