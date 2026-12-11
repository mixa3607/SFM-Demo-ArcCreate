using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.SceneTransition;
using NAudio.Wave;
using UnityEngine;

namespace ArcCreate.Compose.Rendering
{
	/// <summary>Bakes the song, note hit sounds and transition cues into per-note WAV files under .rendering, which FrameRenderer hands to ffmpeg for the final video mix.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	public class AudioRenderer
	{
		private const string V = "Writing to ";
	
		private readonly AudioClip songAudio;
	
		private readonly AudioClip tapAudio;
	
		private readonly AudioClip arcAudio;
	
		private readonly AudioClip renderStartAudio;
	
		private readonly AudioClip gameplayLoadCompleteAudio;
	
		private readonly Dictionary<string, AudioClip> sfxAudio;
	
		private readonly int startTiming;
	
		private readonly int endTiming;
	
		private readonly int audioOffset;
	
		private readonly bool showTransition;
	
		private readonly RenderSetting settings;
	
		private readonly TransitionSequence transitionSequence;
	
		public List<string> SfxAudioList => sfxAudio.Keys.ToList();
	
		public AudioRenderer(int startTiming, int endTiming, int audioOffset, AudioClip songAudio, AudioClip tapAudio, AudioClip arcAudio, AudioClip renderStartAudio, AudioClip gameplayLoadCompleteAudio, Dictionary<string, AudioClip> sfxAudio, bool showTransition, RenderSetting settings, TransitionSequence transitionSequence)
		{
			this.songAudio = songAudio;
			this.tapAudio = tapAudio;
			this.arcAudio = arcAudio;
			this.renderStartAudio = renderStartAudio;
			this.gameplayLoadCompleteAudio = gameplayLoadCompleteAudio;
			this.sfxAudio = sfxAudio;
			this.showTransition = showTransition;
			this.transitionSequence = transitionSequence;
			this.settings = settings;
			this.startTiming = startTiming;
			this.endTiming = endTiming;
			this.audioOffset = audioOffset;
		}
	
		public void CreateAudio()
		{
			Dictionary<string, List<Note>> notesBySfx = new Dictionary<string, List<Note>>();
	
			int startRange = startTiming - audioOffset;
			int endRange = endTiming - audioOffset;
	
			IChartControl chart = Services.Gameplay.Chart;
	
			IEnumerable<Tap> taps = chart.GetAll<Tap>().Where(note => note.Timing >= startRange && note.Timing <= endRange && !note.NoInput);
			IEnumerable<Hold> holds = chart.GetAll<Hold>().Where(note => note.Timing >= startRange && note.Timing <= endRange && !note.NoInput);
			IEnumerable<Arc> arcs = chart.GetAll<Arc>().Where(note => note.Timing >= startRange && note.Timing <= endRange && note.Timing < note.EndTiming && !note.IsTrace && !note.NoInput);
			IEnumerable<ArcTap> arcTaps = chart.GetAll<ArcTap>().Where(note => note.Timing >= startRange && note.Timing <= endRange && !note.NoInput);
	
			HashSet<int> tapTimings = new HashSet<int>(taps.Select(n => n.Timing).Union(holds.Select(n => n.Timing)));
			HashSet<int> arcTimings = new HashSet<int>(arcs.Select(note => note.Timing));
	
			foreach (ArcTap arcTap in arcTaps)
			{
				if (!sfxAudio.ContainsKey(arcTap.Sfx))
				{
					arcTimings.Add(arcTap.Timing);
				}
				else if (notesBySfx.ContainsKey(arcTap.Sfx))
				{
					notesBySfx[arcTap.Sfx].Add(arcTap);
				}
				else if (!string.IsNullOrEmpty(arcTap.Sfx) && arcTap.Sfx != "none")
				{
					notesBySfx.Add(arcTap.Sfx, new List<Note> { arcTap });
				}
			}
	
			int noteCount = tapTimings.Count + arcTimings.Count + notesBySfx.Count;
			Debug.Log("Creating tapsound audio for " + noteCount + " notes.");
	
			int channels = tapAudio.channels;
			int frequency = tapAudio.frequency;
			if (arcAudio.channels != channels || renderStartAudio.channels != channels || gameplayLoadCompleteAudio.channels != channels || arcAudio.frequency != frequency || renderStartAudio.frequency != frequency || gameplayLoadCompleteAudio.frequency != frequency)
			{
				throw new Exception("Internal audio error: Internal sfx wav have differing frequency and channels count");
			}
	
			float[] tapSamples = GetSamples(tapAudio);
			float[] arcSamples = GetSamples(arcAudio);
	
			Dictionary<string, float[]> sfxSamples = new Dictionary<string, float[]>();
			foreach (KeyValuePair<string, AudioClip> pair in sfxAudio)
			{
				AudioClip clip = pair.Value;
				float[] samples = new float[clip.samples * clip.channels];
				clip.GetData(samples, 0);
				sfxSamples.Add(pair.Key, samples);
			}
	
			float[] renderStartSamples = new float[renderStartAudio.samples * renderStartAudio.channels];
			renderStartAudio.GetData(renderStartSamples, 0);
	
			float[] gameplayLoadCompleteSamples = new float[gameplayLoadCompleteAudio.samples * gameplayLoadCompleteAudio.channels];
			gameplayLoadCompleteAudio.GetData(gameplayLoadCompleteSamples, 0);
	
			float effectVolume = settings.EffectVolume;
			if (Settings.InputMode.Value != 0 && Settings.InputMode.Value != 1)
			{
				effectVolume = 0f;
			}
	
			float durationSeconds = (endTiming - startTiming) / 1000f;
			if (showTransition)
			{
				durationSeconds += transitionSequence.FullSequenceSeconds;
			}
	
			float[] mixedSamples = new float[channels * (int)(frequency * durationSeconds)];
			Debug.Log("Prepared samples array of size " + mixedSamples.Length);
	
			Dictionary<string, float[]> sfxMixedSamples = new Dictionary<string, float[]>();
			foreach (KeyValuePair<string, AudioClip> pair in sfxAudio)
			{
				AudioClip clip = pair.Value;
				if (clip.channels != channels || clip.frequency != frequency)
				{
					throw new Exception(I18n.S("Compose.Exception.Render.Audio.IncompatibleSfx", new Dictionary<string, object>
					{
						{ "Sfx", pair.Key },
						{ "ExpectedChannels", channels },
						{ "ExpectedFrequency", frequency },
						{ "Channels", clip.channels },
						{ "Frequency", clip.frequency }
					}));
				}
	
				float[] samples = new float[clip.channels * (int)(clip.frequency * durationSeconds)];
				sfxMixedSamples.Add(pair.Key, samples);
				Debug.Log(string.Format("Prepared {0} sfx samples array of size: {1}", pair.Key, samples.Length));
			}
	
			if (showTransition)
			{
				for (int i = 0; i < renderStartSamples.Length; i++)
				{
					mixedSamples[i] += renderStartSamples[i];
				}
	
				int gameplayLoadCompleteOffset = channels * (int)(frequency * (transitionSequence.WaitDurationSeconds + transitionSequence.ShowDurationSeconds));
				for (int i = 0; i < gameplayLoadCompleteSamples.Length; i++)
				{
					mixedSamples[i + gameplayLoadCompleteOffset] += gameplayLoadCompleteSamples[i];
				}
			}
	
			foreach (int timing in tapTimings)
			{
				int offset = audioOffset;
				if (showTransition)
				{
					offset += transitionSequence.FullSequenceMs;
				}
	
				int sampleIndex = channels * (int)(frequency * ((timing + offset - startTiming) / 1000f));
				for (int i = 0; i < tapSamples.Length; i++)
				{
					int index = i + sampleIndex;
					if (index < mixedSamples.Length)
					{
						mixedSamples[index] += effectVolume * tapSamples[i];
					}
				}
			}
	
			foreach (int timing in arcTimings)
			{
				int offset = audioOffset;
				if (showTransition)
				{
					offset += transitionSequence.FullSequenceMs;
				}
	
				int sampleIndex = channels * (int)(frequency * ((timing + offset - startTiming) / 1000f));
				for (int i = 0; i < arcSamples.Length; i++)
				{
					int index = i + sampleIndex;
					if (index < mixedSamples.Length)
					{
						mixedSamples[index] += effectVolume * arcSamples[i];
					}
				}
			}
	
			foreach (KeyValuePair<string, List<Note>> pair in notesBySfx)
			{
				AudioClip clip = sfxAudio.TryGetValue(pair.Key, out AudioClip sfxClip) ? sfxClip : arcAudio;
				float[] rawSamples = sfxSamples[pair.Key];
				float[] targetSamples = sfxMixedSamples[pair.Key];
				foreach (Note note in pair.Value)
				{
					int sampleIndex = TimingToSampleIndex(note.Timing, clip.channels, clip.frequency);
					for (int i = 0; i < rawSamples.Length; i++)
					{
						int index = i + sampleIndex;
						if (index < targetSamples.Length)
						{
							targetSamples[index] += rawSamples[i];
						}
					}
				}
			}
	
			byte[] mixedBytes = new byte[mixedSamples.Length * 2];
			Debug.Log("Converting to raw bytes");
			for (int i = 0; i < mixedSamples.Length; i++)
			{
				byte[] sampleBytes = BitConverter.GetBytes((short)(int)(mixedSamples[i] * 32767f));
				mixedBytes[i * 2] = sampleBytes[0];
				mixedBytes[i * 2 + 1] = sampleBytes[1];
			}
	
			string sfxPath = GetPath("sfx.wav");
			Debug.Log(V + sfxPath);
			MemoryStream sfxStream = new MemoryStream(mixedBytes);
			WaveFormat sfxFormat = new WaveFormat(frequency, 16, channels);
			RawSourceWaveStream sfxProvider = new RawSourceWaveStream(sfxStream, sfxFormat);
			WaveFileWriter.CreateWaveFile(GetPath("sfx.wav"), sfxProvider);
	
			foreach (KeyValuePair<string, float[]> pair in sfxMixedSamples)
			{
				float[] samples = pair.Value;
				byte[] bytes = new byte[samples.Length * 2];
				Debug.Log("Converting to raw bytes (sfx: " + pair.Key + ")");
				for (int i = 0; i < samples.Length; i++)
				{
					byte[] sampleBytes = BitConverter.GetBytes((short)(int)(samples[i] * 32767f));
					bytes[i * 2] = sampleBytes[0];
					bytes[i * 2 + 1] = sampleBytes[1];
				}
	
				string fileName = "sfx_" + pair.Key + ".wav";
				string path = GetPath(fileName);
				Debug.Log(V + path);
				MemoryStream stream = new MemoryStream(bytes);
				AudioClip clip = sfxAudio[pair.Key];
				WaveFormat format = new WaveFormat(clip.frequency, 16, clip.channels);
				RawSourceWaveStream provider = new RawSourceWaveStream(stream, format);
				WaveFileWriter.CreateWaveFile(GetPath("sfx_" + pair.Key + ".wav"), provider);
			}
	
			Debug.Log("Cutting track from " + startTiming + " to " + endTiming);
			float[] songSamples = GetSongSamples(songAudio);
			byte[] songBytes = new byte[songSamples.Length * 2];
			float musicVolume = settings.MusicVolume;
			Debug.Log("Converting to raw bytes");
			for (int i = 0; i < songSamples.Length; i++)
			{
				byte[] sampleBytes = BitConverter.GetBytes((short)(int)(musicVolume * songSamples[i] * 32767f));
				songBytes[i * 2] = sampleBytes[0];
				songBytes[i * 2 + 1] = sampleBytes[1];
			}
	
			string songPath = GetPath("song.wav");
			Debug.Log(V + songPath);
			MemoryStream songStream = new MemoryStream(songBytes);
			WaveFormat songFormat = new WaveFormat(songAudio.frequency, 16, songAudio.channels);
			RawSourceWaveStream songProvider = new RawSourceWaveStream(songStream, songFormat);
			WaveFileWriter.CreateWaveFile(GetPath("song.wav"), songProvider);
		}
	
		private int TimingToSampleIndex(int timing, int channels, int frequency)
		{
			int offset = audioOffset;
			if (showTransition)
			{
				offset += transitionSequence.FullSequenceMs;
			}
	
			return channels * (int)((timing + offset - startTiming) / 1000f * frequency);
		}
	
		private float[] GetSamples(AudioClip clip)
		{
			float[] samples = new float[clip.samples * clip.channels];
			clip.GetData(samples, 0);
			return samples;
		}
	
		/// <summary>Extracts the [startTiming, endTiming] slice of the song and left-shifts it by the transition's full sequence duration so audio aligns with the rendered frames.</summary>
		private float[] GetSongSamples(AudioClip clip)
		{
			int fullSequenceMs = showTransition ? transitionSequence.FullSequenceMs : 0;
			int startOffset = 0;
			int leadingSilenceMs = fullSequenceMs - startTiming;
			if (startTiming >= 0)
			{
				leadingSilenceMs = fullSequenceMs;
				startOffset = startTiming;
			}
	
			int frequency = clip.frequency;
			int channels = clip.channels;
			float seconds = (endTiming - startOffset) / 1000f + leadingSilenceMs / 1000f;
			float[] samples = new float[channels * (int)(seconds * frequency)];
			clip.GetData(samples, (int)(frequency * (startOffset / 1000f)));
	
			if (leadingSilenceMs > 0)
			{
				int shift = channels * (int)(leadingSilenceMs / 1000f * frequency);
				for (int i = samples.Length - 1; i >= shift; i--)
				{
					samples[i] = samples[i - shift];
				}
	
				for (int i = 0; i < shift; i++)
				{
					samples[i] = 0f;
				}
			}
	
			return samples;
		}
	
		private string GetPath(string fileName = "")
		{
			ProjectSettings currentProject = Services.Project.CurrentProject;
			string directory = Path.GetDirectoryName(currentProject.Path);
			string path = Path.Combine(directory, ".rendering", fileName);
			string parentDirectory = Path.GetDirectoryName(path);
			if (!Directory.Exists(parentDirectory))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
			}
	
			return path;
		}
	}
	
}