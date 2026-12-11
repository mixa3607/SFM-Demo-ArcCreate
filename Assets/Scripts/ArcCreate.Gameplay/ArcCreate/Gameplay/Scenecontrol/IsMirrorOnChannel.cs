using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol value channel exposed as Context.IsMirrorOn, reporting the current mirror-notes setting as 1 when enabled and 0 otherwise.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class IsMirrorOnChannel : ValueChannel
	{
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
		}
	
		/// <summary>Returns null because the channel carries no serializable state; its value is read live from Settings.MirrorNotes.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return null;
		}
	
		public override float ValueAt(int timing)
		{
			return Settings.MirrorNotes.Value ? 1f : 0f;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	
		public IsMirrorOnChannel()
		{
		}
	}
	
}