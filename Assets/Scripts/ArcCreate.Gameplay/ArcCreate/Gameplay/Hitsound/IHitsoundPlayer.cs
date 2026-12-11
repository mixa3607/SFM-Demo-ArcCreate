using System;
using UnityEngine;

namespace ArcCreate.Gameplay.Hitsound
{
	/// <summary>Backend abstraction for hit-sound playback that HitsoundService loads tap/arc clips into, mirrors the effect-audio volume onto, and triggers once per judging event.</summary>
	public interface IHitsoundPlayer : IDisposable
	{
		float Volume { get; set; }
	
		void LoadTap(AudioClip clip);
	
		void LoadArc(AudioClip clip);
	
		void PlayTap();
	
		void PlayArc();
	}
	
}