using System;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Built-in `enwidencamera` scenecontrol that animates a 0..1 factor to widen the camera view and spread the sky input and lane guide lines.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class EnwidenCameraType : IBuiltInScenecontrolType, IScenecontrolType
	{
		/// <summary>Guards one-time wiring of the factor channel into the scene objects, since channels persist across event executions.</summary>
		private bool setup;
	
		/// <summary>Keyframed 0..1 factor; 0 is normal view, 1 is fully widened, and it drives all camera and line offsets in SetupData.</summary>
		private KeyChannel enwidenCameraFactor;
	
		public string Typename => "enwidencamera";
	
		public string[] ArgumentNames => new string[2] { "duration", "toggle" };
	
		/// <summary>Holds the factor at its value at the event timing, then eases it to the toggle target (0 or 1) over the given duration in milliseconds.</summary>
		public void ExecuteCommand(ScenecontrolEvent ev)
		{
			if (!setup)
			{
				SetupData();
				setup = true;
			}
	
			int timing = ev.Timing;
			int duration = (int)Math.Round((float)ev.Arguments[0]);
			float toggle = (float)ev.Arguments[1];
			float value = toggle < 0.5f ? 0f : 1f;
	
			float currentValue = enwidenCameraFactor.ValueAt(timing);
			enwidenCameraFactor.AddKey(timing, currentValue);
			enwidenCameraFactor.AddKey(timing + duration, value);
		}
	
		/// <summary>Adds the factor channel onto camera Y/Z translation, sky input line/label Y, and the left/right single lane lines' X offsets, scaling Z by aspect ratio.</summary>
		private void SetupData()
		{
			enwidenCameraFactor = new KeyChannel().SetDefaultEasing("l").AddKey(-999999, 0f);
	
			CameraController gameplayCamera = Services.Gameplay.Scenecontrol.Scene.GameplayCamera;
			GlowingSpriteController skyInputLine = Services.Gameplay.Scenecontrol.Scene.SkyInputLine;
			GlowingSpriteController skyInputLabel = Services.Gameplay.Scenecontrol.Scene.SkyInputLabel;
			SpriteController singleLineL = Services.Gameplay.Scenecontrol.Scene.SingleLineL;
			SpriteController singleLineR = Services.Gameplay.Scenecontrol.Scene.SingleLineR;
	
			SumChannel aspectOffset = Context.Is16By9 * 1.5f + 3f;
	
			gameplayCamera.TranslationY = gameplayCamera.TranslationY + enwidenCameraFactor * 4.5f;
			gameplayCamera.TranslationZ = gameplayCamera.TranslationZ + enwidenCameraFactor * aspectOffset;
			skyInputLine.TranslationY = skyInputLine.TranslationY + enwidenCameraFactor * 2.745f;
			skyInputLabel.TranslationY = skyInputLabel.TranslationY + enwidenCameraFactor * 2.745f;
			singleLineL.TranslationX = singleLineL.TranslationX + enwidenCameraFactor * 5f;
			singleLineR.TranslationX = singleLineR.TranslationX - enwidenCameraFactor * 5f;
		}
	}
	
}