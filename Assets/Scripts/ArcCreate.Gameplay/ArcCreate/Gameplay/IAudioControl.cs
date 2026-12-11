using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Playback and timing contract for chart audio, implemented by AudioService and consumed by gameplay and UI.</summary>
	public interface IAudioControl
	{
		/// <summary>Current audio position in milliseconds, treated as the live source of truth for chart time.</summary>
		int AudioTiming { get; set; }
	
		/// <summary>Chart time in milliseconds, derived from AudioTiming minus the configured chart and global audio offsets.</summary>
		int ChartTiming { get; set; }
	
		int AudioLength { get; }
	
		bool IsPlaying { get; }
	
		/// <summary>True while audio is actually advancing or rendering; false during a stationary pre-start hold.</summary>
		bool IsPlayingAndNotStationary { get; }
	
		/// <summary>When set, timing is driven by render/practice playback rather than live audio position.</summary>
		bool IsRendering { get; set; }
	
		AudioClip TapHitsoundClip { get; }
	
		AudioClip ArcHitsoundClip { get; }
	
		Dictionary<string, AudioClip> SfxAudioClips { get; }
	
		void PlayImmediately(int timing);
	
		void PlayWithDelay(int timing, int delayMs);
	
		void Pause();
	
		void Stop();
	
		void ResumeImmediately(bool resetJudge = true);
	
		void ResumeWithDelay(int delayMs, bool resetJudge = true);
	
		void ResumeReturnableImmediately();
	
		void ResumeReturnableWithDelay(int delayMs);
	
		/// <summary>Sets the timing that subsequent Resume* calls start playback from.</summary>
		void SetResumeAt(int timing);
	
		/// <summary>Configures whether pausing snaps timing back to the given return timing.</summary>
		void SetReturnOnPause(bool cond, int timing = 0);
	
		/// <summary>Updates timing, video position, and progress slider without starting audio or resetting judges.</summary>
		void SetAudioTimingSilent(int timing);
	
		/// <summary>Prepares the video player and completes once it is ready to play.</summary>
		UniTask PrepareVideoPlayback();
	}
	
}