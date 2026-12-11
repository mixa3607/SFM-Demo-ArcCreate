using System;
using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>Builds a point-filtered RGBA32 waveform texture by packing per-channel sample maxima into pixels, and converts seconds to sample indices for AudioClips.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-38-05-550Z-bbd69f54", Notes = 0)]
	public static class WaveformGenerator
	{
		/// <summary>Upper bound on waveform texture width; the width is clamped here and extra samples wrap into additional rows.</summary>
		private const int MaxTextureSize = 16384;
	
		/// <summary>Lower bound used to validate the max texture size before allocating; failure to satisfy it throws instead of producing a texture.</summary>
		private const int MinTextureSize = 1024;
	
		/// <summary>Bins the clip samples into groups of averageSampleCount, writes four bins per pixel into the R/G/B/A channels (remapped from [-1,1] to [0,1]), and returns a non-readable point-sampled texture.</summary>
		public static Texture2D EncodeTexture(AudioClip clip, int averageSampleCount = 32)
		{
			int samples = clip.samples;
			int channels = clip.channels;
			int totalSamples = channels * samples;
			Texture2D texture;
			int width;
			int height;
			if (MaxTextureSize > MinTextureSize)
			{
				int blockCount = totalSamples / averageSampleCount;
				int rawWidth = (int)Math.Ceiling((float)blockCount * 0.25f);
				width = rawWidth;
				if (width >= MaxTextureSize)
				{
					width = MaxTextureSize;
				}
				height = (rawWidth - 1 + width) / width;
				texture = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false, linear: true);
				texture.filterMode = FilterMode.Point;
				texture.wrapMode = TextureWrapMode.Clamp;
			}
			else
			{
				width = 0;
				height = 0;
				texture = null;
			}
			if (texture == null)
			{
				throw new Exception("Could not create waveform texture, no suitable texture size found");
			}
			float[] data = new float[totalSamples];
			clip.GetData(data, 0);
			int offset = 0;
			for (int y = 0; y < height; y++)
			{
				for (int x = 0; x < width; x++)
				{
					float r = -1f;
					for (int i = 0; i < averageSampleCount; i++)
					{
						int index = offset + i;
						r = Mathf.Max(r, (index >= data.Length) ? 0f : data[index]);
					}
					float g = -1f;
					for (int j = 0; j < averageSampleCount; j++)
					{
						int index = offset + averageSampleCount + j;
						g = Mathf.Max(g, (index >= data.Length) ? 0f : data[index]);
					}
					float b = -1f;
					for (int k = 0; k < averageSampleCount; k++)
					{
						int index = offset + averageSampleCount * 2 + k;
						b = Mathf.Max(b, (index >= data.Length) ? 0f : data[index]);
					}
					float a = -1f;
					for (int l = 0; l < averageSampleCount; l++)
					{
						int index = offset + averageSampleCount * 3 + l;
						a = Mathf.Max(a, (index >= data.Length) ? 0f : data[index]);
					}
					offset += averageSampleCount * 4;
					Color color = new Color((r + 1f) * 0.5f, (g + 1f) * 0.5f, (b + 1f) * 0.5f, (a + 1f) * 0.5f);
					texture.SetPixel(x, y, color);
				}
			}
			texture.Apply(updateMipmaps: false, makeNoLongerReadable: true);
			return texture;
		}
	
		/// <summary>Converts a time in seconds to a sample index using the clip's channel count and sample rate, returning 0 for null or zero-length clips.</summary>
		public static int SecondToSample(float seconds, AudioClip clip)
		{
			if (clip == null)
			{
				return 0;
			}
			if (Mathf.Approximately(clip.length, 0f))
			{
				return 0;
			}
			return (int)((float)clip.channels * ((float)clip.samples / clip.length) * seconds);
		}
	}
	
}