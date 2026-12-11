using System;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;
using UnityEngine;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class TrackDisplayType : IBuiltInScenecontrolType, IScenecontrolType
{
	private bool setup;

	private KeyChannel trackAlphaFactor;

	private KeyChannel darkenAlphaFactor;

	public string Typename => "trackdisplay";

	public string[] ArgumentNames => new string[2] { "duration", "alpha" };

	public void ExecuteCommand(ScenecontrolEvent ev)
	{
		if (!setup)
		{
			SetupData();
			setup = true;
		}

		int timing = ev.Timing;
		int duration = (int)Math.Round((float)ev.Arguments[0]);
		float alpha = (float)ev.Arguments[1];
		int darkenAlpha = (Mathf.Approximately(alpha, 255f) ? 0 : 255);

		trackAlphaFactor.AddKey(timing, trackAlphaFactor.ValueAt(timing));
		trackAlphaFactor.AddKey(timing + duration, alpha / 255f);
		darkenAlphaFactor.AddKey(timing, darkenAlphaFactor.ValueAt(timing));
		darkenAlphaFactor.AddKey(timing + 250, darkenAlpha / 255f);
	}

	private void SetupData()
	{
		trackAlphaFactor = new KeyChannel().SetDefaultEasing("l").AddKey(-999999, 1f);
		darkenAlphaFactor = new KeyChannel().SetDefaultEasing("l").AddKey(-999999, 0f);

		TrackController track = Services.Gameplay.Scenecontrol.Scene.Track;
		track.ColorA = track.ColorA * trackAlphaFactor;

		SpriteController extraL = track.ExtraL;
		extraL.ColorA = extraL.ColorA * trackAlphaFactor;

		SpriteController extraR = track.ExtraR;
		extraR.ColorA = extraR.ColorA * trackAlphaFactor;

		SpriteController edgeExtraL = track.EdgeExtraL;
		edgeExtraL.ColorA = edgeExtraL.ColorA * trackAlphaFactor;

		SpriteController edgeExtraR = track.EdgeExtraR;
		edgeExtraR.ColorA = edgeExtraR.ColorA * trackAlphaFactor;

		foreach (SpriteController sprite in track.GetComponentsInChildren<SpriteController>())
		{
			sprite.ColorA = sprite.ColorA * trackAlphaFactor;
		}

		SpriteController darken = Services.Gameplay.Scenecontrol.Scene.Darken;
		darken.Active = new ConstantChannel(1f);
		darken.ColorA = darken.ColorA * darkenAlphaFactor;
	}
}
