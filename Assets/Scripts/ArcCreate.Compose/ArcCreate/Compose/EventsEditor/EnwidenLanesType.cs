using System;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Built-in "enwidenlanes" scenecontrol that widens (or restores) the playfield lanes by keyframing a lane-widening factor over time.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class EnwidenLanesType : IBuiltInScenecontrolType, IScenecontrolType
	{
		/// <summary>Whether the one-time SetupData channel wiring has already been applied; guarded so track/beatline bindings happen once per instance.</summary>
		private bool setup;
	
		/// <summary>Keyframed 0..1 factor driving lane widening; 0 keeps normal lanes, 1 fully widens them.</summary>
		private KeyChannel enwidenLaneFactor;
	
		public string Typename => "enwidenlanes";
	
		public string[] ArgumentNames => new string[2] { "duration", "toggle" };
	
		/// <summary>Reads the "duration" and "toggle" arguments and keyframes the lane-widening factor to the toggled value after that duration.</summary>
		public void ExecuteCommand(ScenecontrolEvent ev)
		{
			if (!setup)
			{
				SetupData();
				setup = true;
			}
			int timing = ev.Timing;
			float duration = (float)ev.Arguments[0];
			float toggle = (float)ev.Arguments[1];
			float value = ((toggle < 0.5f) ? 0f : 1f);
			enwidenLaneFactor.AddKey(timing, enwidenLaneFactor.ValueAt(timing));
			enwidenLaneFactor.AddKey(timing + (int)Math.Round(duration), value);
		}
	
		/// <summary>Binds the lane-widening factor into track sprites, lane edge alphas and beatline scale so later factor keyframes drive the widening effect.</summary>
		private void SetupData()
		{
			enwidenLaneFactor = new KeyChannel().SetDefaultEasing("l").AddKey(-999999, 0f);
			BeatlinesController beatlines = Services.Gameplay.Scenecontrol.Scene.Beatlines;
			SumChannel sumChannel = 1f - enwidenLaneFactor;
			ProductChannel productChannel = -100f * sumChannel;
			SumChannel sumChannel2 = 1f - enwidenLaneFactor;
			TrackController track = Services.Gameplay.Scenecontrol.Scene.Track;
			Context context = Services.Gameplay.Scenecontrol.Context;
			track.ExtraL.Active = new ConstantChannel(1f);
			track.ExtraR.Active = new ConstantChannel(1f);
			track.CriticalLine0.Active = new ConstantChannel(1f);
			track.CriticalLine5.Active = new ConstantChannel(1f);
			track.DivideLine01.Active = new ConstantChannel(1f);
			track.DivideLine45.Active = new ConstantChannel(1f);
			track.EdgeExtraL.Active = new ConstantChannel(1f);
			track.EdgeExtraR.Active = new ConstantChannel(1f);
			SpriteController edgeExtraL = track.EdgeExtraL;
			edgeExtraL.ColorA = edgeExtraL.ColorA * enwidenLaneFactor;
			SpriteController extraL = track.ExtraL;
			extraL.ColorA = extraL.ColorA * enwidenLaneFactor;
			extraL.TranslationY = extraL.TranslationY + productChannel;
			SpriteController criticalLine = track.CriticalLine0;
			criticalLine.ColorA = criticalLine.ColorA * enwidenLaneFactor;
			SpriteController divideLine = track.DivideLine01;
			divideLine.ColorA = divideLine.ColorA * enwidenLaneFactor;
			track.EdgeLAlpha = track.EdgeLAlpha * sumChannel2;
			track.EdgeRAlpha = track.EdgeRAlpha * sumChannel2;
			SpriteController divideLine2 = track.DivideLine45;
			divideLine2.ColorA = divideLine2.ColorA * enwidenLaneFactor;
			SpriteController criticalLine2 = track.CriticalLine5;
			criticalLine2.ColorA = criticalLine2.ColorA * enwidenLaneFactor;
			SpriteController extraR = track.ExtraR;
			extraR.TranslationY = extraR.TranslationY + productChannel;
			extraR.ColorA = extraR.ColorA * enwidenLaneFactor;
			SpriteController edgeExtraR = track.EdgeExtraR;
			edgeExtraR.ColorA = edgeExtraR.ColorA * enwidenLaneFactor;
			context.LaneTo = context.LaneTo + enwidenLaneFactor;
			context.LaneFrom = context.LaneFrom - enwidenLaneFactor;
			ValueChannel scaleX = beatlines.ScaleX;
			ProductChannel factor = enwidenLaneFactor * 0.5f;
			SumChannel scale = factor + 1f;
			beatlines.ScaleX = scaleX * scale;
		}
	}
	
}