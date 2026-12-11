using System;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class EnwidenCameraType : IBuiltInScenecontrolType, IScenecontrolType
{
	private bool setup;

	private KeyChannel enwidenCameraFactor;

	public string Typename => "enwidencamera";

	public string[] ArgumentNames => new string[2] { "duration", "toggle" };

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
