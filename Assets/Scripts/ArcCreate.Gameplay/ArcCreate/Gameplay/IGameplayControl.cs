using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Aggregate gameplay facade exposed by GameplayManager, giving access to the chart, skin, audio, camera and scenecontrol subsystems.</summary>
	public interface IGameplayControl
	{
		/// <summary>True once the chart, scenecontrol, render and hitsound services have all finished loading.</summary>
		bool IsLoaded { get; }
	
		/// <summary>Whether the pause menu may be opened by player input during gameplay.</summary>
		bool EnablePauseMenu { get; set; }
	
		/// <summary>Whether a completion notification is dispatched when the audio track finishes.</summary>
		bool ShouldNotifyOnAudioEnd { get; set; }
	
		IChartControl Chart { get; }
	
		ISkinControl Skin { get; }
	
		IAudioControl Audio { get; }
	
		ICameraControl Camera { get; }
	
		/// <summary>Access to the scenecontrol script runtime, including the active scene and post-processing.</summary>
		IScenecontrolControl Scenecontrol { get; }
	
		/// <summary>Applies the given viewport rect to both the background and overlay cameras and refreshes the recorded screen size.</summary>
		void SetCameraViewportRect(Rect rect);
	
		void SetCameraEnabled(bool enable);
	
		/// <summary>Toggles the judgement debug display for arc objects.</summary>
		void SetEnableArcDebug(bool enable);
	}
	
}