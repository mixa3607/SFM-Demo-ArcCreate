using System;
using UnityEngine;

namespace ArcCreate.Gameplay.Hitsound
{
	/// <summary>IHitsoundPlayer implementation that fires arc/tap hitsound clips as one-shots on a shared AudioSource owned by HitsoundService.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class UnityHitsoundPlayer : IHitsoundPlayer, IDisposable
	{
		/// <summary>Shared effect audio source supplied by HitsoundService; this player never creates or destroys it.</summary>
		private readonly AudioSource audioSource;
	
		/// <summary>Arc hitsound clip pushed in via LoadArc from HitsoundService's external arc clip loader.</summary>
		private AudioClip arcClip;
	
		/// <summary>Tap hitsound clip pushed in via LoadTap from HitsoundService's external tap clip loader.</summary>
		private AudioClip tapClip;
	
		public float Volume
		{
			get
			{
				return audioSource.volume;
			}
			set
			{
				audioSource.volume = value;
			}
		}
	
		public UnityHitsoundPlayer(AudioSource audioSource)
		{
			Dispose();
			this.audioSource = audioSource;
		}
	
		/// <summary>Intentionally empty: the AudioSource lifetime belongs to HitsoundService, so nothing is released here.</summary>
		public void Dispose()
		{
		}
	
		public void LoadArc(AudioClip clip)
		{
			arcClip = clip;
		}
	
		public void LoadTap(AudioClip clip)
		{
			tapClip = clip;
		}
	
		public void PlayArc()
		{
			audioSource.PlayOneShot(arcClip);
		}
	
		public void PlayTap()
		{
			audioSource.PlayOneShot(tapClip);
		}
	}
	
}