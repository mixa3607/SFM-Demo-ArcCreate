using System.Collections.Generic;
using ArcCreate.ChartFormat;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Hitsound
{
	/// <summary>Provides tap/arc hitsound playback, custom SFX loading, and per-timing playback deduplication for a chart.</summary>
	public interface IHitsoundService
	{
		/// <summary>True once both the built-in hitsound clips and any loaded custom SFX are ready to play.</summary>
		bool IsLoaded { get; }
	
		AudioClip TapHitsoundClip { get; }
	
		AudioClip ArcHitsoundClip { get; }
	
		/// <summary>Loaded custom SFX clips keyed by the SFX name referenced from chart arc data.</summary>
		Dictionary<string, AudioClip> SfxAudioClips { get; }
	
		void PlayTapHitsound(int noteTiming);
	
		void PlayArcHitsound(int noteTiming);
	
		/// <summary>Plays the custom SFX for the arc tap, or falls back to the arc hitsound when triggered by judgement rather than scrolling into view.</summary>
		void PlayArcTapHitsound(int noteTiming, string sfx, bool isFromJudgement);
	
		UniTask LoadCustomSfxs(string parentFolder, IFileAccessWrapper fileAccess);
	
		/// <summary>Prunes recorded playback timings older than the deduplication window relative to the current chart timing.</summary>
		void UpdateHitsoundHistory(int currentTiming);
	
		/// <summary>Clears recorded playback timings, allowing hitsounds to sound again (e.g. after a seek or restart).</summary>
		void ResetHitsoundHistory();
	}
	
}