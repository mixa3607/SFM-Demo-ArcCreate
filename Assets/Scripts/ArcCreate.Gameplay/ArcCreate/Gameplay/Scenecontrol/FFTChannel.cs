using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>MoonSharp-exposed value channel that samples live audio spectrum data and maps the average of a frequency band into a [min, max] output range.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class FFTChannel : ValueChannel
	{
		/// <summary>Inclusive lower FFT bin index, clamped to the spectrum buffer bounds.</summary>
		private int freqBandMin;
	
		/// <summary>Inclusive upper FFT bin index, clamped to the spectrum buffer bounds.</summary>
		private int freqBandMax;
	
		private float min;
	
		private float max;
	
		/// <summary>Temporal smoothing weight in [0, 1]: 0 tracks the raw spectrum, values toward 1 keep the previous smoothed frame.</summary>
		private float smoothness;
	
		private float scalar;
	
		private readonly AudioSource source;
	
		/// <summary>Timing of the last spectrum sample; the spectrum is only re-read when ValueAt receives a different timing.</summary>
		private int cachedTiming = int.MinValue;
	
		/// <summary>Shared raw FFT buffer filled by the audio source on each timing change.</summary>
		public static float[] Spectrum { get; set; } = new float[256];
	
		/// <summary>Low-pass filtered copy of Spectrum, used as the source for band averaging.</summary>
		public static float[] SpectrumSmoothed { get; set; } = new float[256];
	
		/// <summary>FFT windowing function applied when sampling the audio spectrum.</summary>
		public static FFTWindow Window { get; set; } = FFTWindow.Triangle;
	
		public FFTChannel()
		{
			base.Reset();
			source = Services.Audio.AudioSource;
		}
	
		public FFTChannel(int freqBandMin, int freqBandMax, float min, float max, float smoothness, float scalar)
		{
			base.Reset();
			source = Services.Audio.AudioSource;
			int lowerBand = Mathf.Min(freqBandMin, freqBandMax);
			int upperBand = Mathf.Max(freqBandMin, freqBandMax);
			this.freqBandMin = Mathf.Clamp(lowerBand, 0, Spectrum.Length - 1);
			this.freqBandMax = Mathf.Clamp(upperBand, 0, Spectrum.Length - 1);
			this.max = max;
			this.min = min;
			this.smoothness = Mathf.Clamp(smoothness, 0f, 1f);
			this.scalar = Mathf.Pow(Spectrum.Length, 0.58f) * scalar * 4f;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			freqBandMin = (int)(long)properties[0];
			freqBandMax = (int)(long)properties[1];
			min = (float)(double)properties[2];
			max = (float)(double)properties[3];
			smoothness = (float)(double)properties[4];
			scalar = (float)(double)properties[5];
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				freqBandMin,
				freqBandMax,
				min,
				max,
				smoothness,
				scalar
			};
		}
	
		/// <summary>Returns the smoothed average of the selected FFT bins, rescaled from [min, max] using the cached spectrum.</summary>
		public override float ValueAt(int timing)
		{
			if (timing != cachedTiming)
			{
				source.GetSpectrumData(Spectrum, 0, Window);
				for (int i = 0; i < Spectrum.Length; i++)
				{
					SpectrumSmoothed[i] = SpectrumSmoothed[i] * smoothness + (1f - smoothness) * Spectrum[i];
					Spectrum[i] = SpectrumSmoothed[i];
				}
				cachedTiming = timing;
			}
			float sum = 0f;
			if (freqBandMin <= freqBandMax)
			{
				for (int i = freqBandMin; i <= freqBandMax; i++)
				{
					sum += SpectrumSmoothed[i] * scalar / source.volume;
				}
			}
			int bandCount = freqBandMax - freqBandMin + 1;
			return (max - min) * sum / bandCount + min;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}