using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol channel exposing the gameplay camera's viewport height in pixels, used by scripts as Context.ScreenHeight.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ScreenHeightChannel : ValueChannel
	{
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return null;
		}
	
		/// <summary>Returns the current gameplay camera pixel height; the value does not depend on the timing argument.</summary>
		public override float ValueAt(int timing)
		{
			return Services.Camera.GameplayCamera.pixelHeight;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	
		public ScreenHeightChannel()
		{
		}
	}
	
}