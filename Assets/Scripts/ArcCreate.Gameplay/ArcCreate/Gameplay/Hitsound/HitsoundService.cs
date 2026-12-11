using System;
using System.Collections.Generic;
using System.IO;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility;
using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace ArcCreate.Gameplay.Hitsound
{
	/// <summary>Owns the hitsound player and custom SFX clips, deduplicating tap/arc hitsounds per timing and purging stale history as playback advances.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 1)]
	public class HitsoundService : MonoBehaviour, IHitsoundService
	{
		[SerializeField]
		private AudioSource audioSource;
	
		[SerializeField]
		private AudioSource musicAudioSource;
	
		[SerializeField]
		private AudioClip tapClip;
	
		[SerializeField]
		private AudioClip arcClip;
	
		private ExternalAudioClip tapClipLoader;
	
		private ExternalAudioClip arcClipLoader;
	
		private IHitsoundPlayer hitsoundPlayer;
	
		private readonly Dictionary<string, AudioClip> sfxClips;
	
		/// <summary>Timings that already triggered a tap hitsound, used to avoid replaying the same note.</summary>
		private readonly UnorderedList<int> playedTapHitsoundTimings;
	
		/// <summary>Timings that already triggered an arc hitsound, used to avoid replaying the same note.</summary>
		private readonly UnorderedList<int> playedArcHitsoundTimings;
	
		public bool IsLoaded { get; private set; }
	
		public AudioClip TapHitsoundClip => tapClipLoader.Value;
	
		public AudioClip ArcHitsoundClip => arcClipLoader.Value;
	
		public Dictionary<string, AudioClip> SfxAudioClips => sfxClips;
	
		private bool IsMuted => hitsoundPlayer == null || hitsoundPlayer.Volume < 0.1f;
	
		public void PlayTapHitsound(int timing)
		{
			if (!Services.Audio.IsPlaying || IsMuted)
			{
				return;
			}
	
			if (!playedTapHitsoundTimings.Contains(timing))
			{
				playedTapHitsoundTimings.Add(timing);
				if (hitsoundPlayer != null)
				{
					hitsoundPlayer.PlayTap();
				}
			}
		}
	
		public void PlayArcHitsound(int timing)
		{
			if (!Services.Audio.IsPlaying || IsMuted)
			{
				return;
			}
	
			if (!playedArcHitsoundTimings.Contains(timing))
			{
				playedArcHitsoundTimings.Add(timing);
				if (hitsoundPlayer != null)
				{
					hitsoundPlayer.PlayArc();
				}
			}
		}
	
		public void PlayArcTapHitsound(int timing, string sfx, bool isFromJudgement)
		{
			if (!Services.Audio.IsPlaying)
			{
				return;
			}
	
			if (IsMuted != isFromJudgement && !string.IsNullOrEmpty(sfx) && sfxClips.TryGetValue(sfx, out AudioClip clip))
			{
				musicAudioSource.PlayOneShot(clip);
				return;
			}
	
			if (isFromJudgement && !IsMuted)
			{
				PlayArcHitsound(timing);
			}
		}
	
		public async UniTask LoadCustomSfxs(string parentFolder, IFileAccessWrapper fileAccess)
		{
			IsLoaded = false;
	
			foreach (AudioClip clip in sfxClips.Values)
			{
				UnityEngine.Object.Destroy(clip);
			}
	
			sfxClips.Clear();
	
			List<UniTask> tasks = new List<UniTask>();
			HashSet<string> sfxSet = new HashSet<string>();
	
			foreach (ArcTap arcTap in Services.Chart.GetAll<ArcTap>())
			{
				if (!string.IsNullOrEmpty(arcTap.Arc.Sfx) && arcTap.Arc.Sfx != "none")
				{
					sfxSet.Add(arcTap.Arc.Sfx);
				}
			}
	
			foreach (string sfx in sfxSet)
			{
				string fileName;
				if (sfx.EndsWith("_wav"))
				{
					fileName = sfx.Substring(0, sfx.Length - "_wav".Length) + ".wav";
				}
				else
				{
					fileName = sfx;
				}
	
				if (!fileName.EndsWith(".wav"))
				{
					fileName += ".wav";
				}
	
				Uri uri = fileAccess != null
					? fileAccess.GetFileUri(fileName)
					: new Uri(Path.Combine(parentFolder, fileName));
	
				if (uri != null)
				{
					tasks.Add(LoadCustomSfx(sfx, uri));
				}
			}
	
			await UniTask.WhenAll(tasks);
			IsLoaded = true;
		}
	
		/// <summary>Prunes both tap and arc played-timing histories using a 240 ms retention window behind the current timing.</summary>
		public void UpdateHitsoundHistory(int currentTiming)
		{
			PurgeOldSoundPlayedTimings(currentTiming, playedArcHitsoundTimings, 240);
			PurgeOldSoundPlayedTimings(currentTiming, playedTapHitsoundTimings, 240);
		}
	
		public void ResetHitsoundHistory()
		{
			playedTapHitsoundTimings.Clear();
			playedArcHitsoundTimings.Clear();
		}
	
		private async UniTask LoadCustomSfx(string sfx, Uri uri)
		{
			using UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, AudioType.WAV);
			UnityWebRequestAsyncOperation operation = req.SendWebRequest();
			UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter = operation.GetAwaiter();
			if (awaiter.IsCompleted)
			{
				awaiter.GetResult();
			}
			else
			{
				UniTaskCompletionSource completion = new UniTaskCompletionSource();
				awaiter.UnsafeOnCompleted(() => completion.TrySetResult());
				await completion.Task;
				awaiter.GetResult();
			}
	
			if (string.IsNullOrWhiteSpace(req.error))
			{
				AudioClip clip = DownloadHandlerAudioClip.GetContent(req);
				sfxClips.Add(sfx, clip);
			}
		}
	
		private void Awake()
		{
			hitsoundPlayer = new UnityHitsoundPlayer(audioSource);
			Settings.EffectAudio.OnValueChanged.AddListener(OnEffectAudioSettings);
			hitsoundPlayer.Volume = Mathf.Clamp01(Settings.EffectAudio.Value);
			LoadExternalClips().Forget();
		}
	
		/// <summary>Removes played timings older than currentTiming - delay so the history lists stay bounded during playback.</summary>
		private void PurgeOldSoundPlayedTimings(int currentTiming, UnorderedList<int> playedTimings, int delay)
		{
			int threshold = currentTiming - delay;
			for (int i = playedTimings.Count - 1; i >= 0; i--)
			{
				if (playedTimings[i] < threshold)
				{
					playedTimings.RemoveAt(i);
				}
			}
		}
	
		private async UniTask LoadExternalClips()
		{
			tapClipLoader = new ExternalAudioClip(tapClip, "AudioClips");
			arcClipLoader = new ExternalAudioClip(arcClip, "AudioClips");
			await UniTask.WhenAll(tapClipLoader.Load(), arcClipLoader.Load());
			hitsoundPlayer.LoadTap(tapClipLoader.Value);
			hitsoundPlayer.LoadArc(arcClipLoader.Value);
			IsLoaded = true;
		}
	
		private void OnDestroy()
		{
			tapClipLoader.Unload();
			arcClipLoader.Unload();
			hitsoundPlayer.Dispose();
			Settings.EffectAudio.OnValueChanged.RemoveListener(OnEffectAudioSettings);
		}
	
		private void OnEffectAudioSettings(float volume)
		{
			hitsoundPlayer.Volume = Mathf.Clamp01(volume);
		}
	
		public HitsoundService()
		{
			sfxClips = new Dictionary<string, AudioClip>();
			playedTapHitsoundTimings = new UnorderedList<int>(30);
			playedArcHitsoundTimings = new UnorderedList<int>(30);
		}
	}
	
}