using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol value channel that always evaluates to the gameplay camera's width in pixels (exposed as Context.ScreenWidth).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ScreenWidthChannel : ValueChannel
	{
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
		}
	
		/// <summary>Returns null because this channel is stateless and has no configurable properties to persist.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return null;
		}
	
		/// <summary>Ignores timing and returns the camera's current pixel width; pairs with ScreenHeightChannel to derive the screen aspect ratio.</summary>
		public override float ValueAt(int timing)
		{
			return Services.Camera.GameplayCamera.pixelWidth;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	
		public ScreenWidthChannel()
		{
		}
	}
	
}