using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Stateless scenecontrol channel that returns 1 when the gameplay camera's aspect ratio is 16:9 (within a 0.1 tolerance) and 0 otherwise.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ScreenIs16By9Channel : ValueChannel
	{
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return null;
		}
	
		/// <summary>Compares the live gameplay camera pixel aspect ratio against 16:9 (1.7777778) and returns 1 when within 0.1 of it, else 0.</summary>
		public override float ValueAt(int timing)
		{
			Camera gameplayCamera = Services.Camera.GameplayCamera;
			float aspectRatio = (float)gameplayCamera.pixelWidth / (float)gameplayCamera.pixelHeight;
			float difference = 1.7777778f - aspectRatio;
			if (difference < 0.1f)
			{
				return 1f;
			}
			return 0f;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	
		public ScreenIs16By9Channel()
		{
		}
	}
	
}