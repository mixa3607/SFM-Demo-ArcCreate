using System;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;
using UnityEngine;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Built-in "trackdisplay" scenecontrol type registered by ScenecontrolLuaEnvironment that fades the track (and optional darken overlay) to a target alpha over a duration.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TrackDisplayType : IBuiltInScenecontrolType, IScenecontrolType
	{
		/// <summary>Guard ensuring the alpha channels are attached to the scene's track sprites only once.</summary>
		private bool setup;
	
		/// <summary>Channel multiplying the alpha of all track sprites; defaults to 1 so repeated events compose multiplicatively.</summary>
		private KeyChannel trackAlphaFactor;
	
		/// <summary>Channel controlling the scene darken overlay's opacity when the track alpha is not fully opaque.</summary>
		private KeyChannel darkenAlphaFactor;
	
		public string Typename => "trackdisplay";
	
		public string[] ArgumentNames => new string[2] { "duration", "alpha" };
	
		/// <summary>Pauses the current alpha at the event timing, then lerps it to the requested value over the duration (track over duration, darken overlay over 250ms); any alpha below 255 also activates the darken overlay.</summary>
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
	
		/// <summary>Binds the alpha channels to the track's main, extra, and edge sprites plus the scene darken overlay, defaulting the track to opaque and the darken overlay to transparent.</summary>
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
	
}