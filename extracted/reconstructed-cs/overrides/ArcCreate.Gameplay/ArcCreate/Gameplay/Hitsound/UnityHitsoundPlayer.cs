using System;
using UnityEngine;

namespace ArcCreate.Gameplay.Hitsound;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
public class UnityHitsoundPlayer : IHitsoundPlayer, IDisposable
{
	private readonly AudioSource audioSource;

	private AudioClip arcClip;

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
