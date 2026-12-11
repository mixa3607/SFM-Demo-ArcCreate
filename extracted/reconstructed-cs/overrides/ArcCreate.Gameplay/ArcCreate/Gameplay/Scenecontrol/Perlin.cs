using System;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
public static class Perlin
{
	private static int[] perm = new int[257]
	{
		151, 160, 137, 91, 90, 15, 131, 13, 201, 95,
		96, 53, 194, 233, 7, 225, 140, 36, 103, 30,
		69, 142, 8, 99, 37, 240, 21, 10, 23, 190,
		6, 148, 247, 120, 234, 75, 0, 26, 197, 62,
		94, 252, 219, 203, 117, 35, 11, 32, 57, 177,
		33, 88, 237, 149, 56, 87, 174, 20, 125, 136,
		171, 168, 68, 175, 74, 165, 71, 134, 139, 48,
		27, 166, 77, 146, 158, 231, 83, 111, 229, 122,
		60, 211, 133, 230, 220, 105, 92, 41, 55, 46,
		245, 40, 244, 102, 143, 54, 65, 25, 63, 161,
		1, 216, 80, 73, 209, 76, 132, 187, 208, 89,
		18, 169, 200, 196, 135, 130, 116, 188, 159, 86,
		164, 100, 109, 198, 173, 186, 3, 64, 52, 217,
		226, 250, 124, 123, 5, 202, 38, 147, 118, 126,
		255, 82, 85, 212, 207, 206, 59, 227, 47, 16,
		58, 17, 182, 189, 28, 42, 223, 183, 170, 213,
		119, 248, 152, 2, 44, 154, 163, 70, 221, 153,
		101, 155, 167, 43, 172, 9, 129, 22, 39, 253,
		19, 98, 108, 110, 79, 113, 224, 232, 178, 185,
		112, 104, 218, 246, 97, 228, 251, 34, 242, 193,
		238, 210, 144, 12, 191, 179, 162, 241, 81, 51,
		145, 235, 249, 14, 239, 107, 49, 192, 214, 31,
		181, 199, 106, 157, 184, 84, 204, 176, 115, 121,
		50, 45, 127, 4, 150, 254, 138, 236, 205, 93,
		222, 114, 67, 29, 24, 72, 243, 141, 128, 195,
		78, 66, 215, 61, 156, 180, 151
	};

	public static float Noise(float x)
	{
		int cellX = (int)Math.Floor(x) & 255;
		float rx0 = x - Mathf.Floor(x);
		float u = Fade(rx0);
		float a = Grad(perm[cellX], rx0);
		float b = Grad(perm[cellX + 1], rx0 - 1f);
		return 2f * Lerp(u, a, b);
	}

	public static float Noise(float x, float y)
	{
		int cellX = (int)Math.Floor(x) & 255;
		int cellY = (int)Math.Floor(y) & 255;
		float rx0 = x - Mathf.Floor(x);
		float ry0 = y - Mathf.Floor(y);
		float u = Fade(rx0);
		float v = Fade(ry0);
		int a = (perm[cellX] + cellY) & 255;
		int b = (perm[cellX + 1] + cellY) & 255;
		float lowerLeft = Grad(perm[a], rx0, ry0);
		float lowerRight = Grad(perm[b], rx0 - 1f, ry0);
		float upperLeft = Grad(perm[a + 1], rx0, ry0 - 1f);
		float upperRight = Grad(perm[b + 1], rx0 - 1f, ry0 - 1f);
		return Lerp(v, Lerp(u, lowerLeft, lowerRight), Lerp(u, upperLeft, upperRight));
	}

	public static float Noise(Vector2 coord)
	{
		return Noise(coord.x, coord.y);
	}

	public static float Noise(float x, float y, float z)
	{
		int cellX = (int)Math.Floor(x) & 255;
		int cellY = (int)Math.Floor(y) & 255;
		int cellZ = (int)Math.Floor(z) & 255;
		float rx0 = x - Mathf.Floor(x);
		float ry0 = y - Mathf.Floor(y);
		float rz0 = z - Mathf.Floor(z);
		float u = Fade(rx0);
		float v = Fade(ry0);
		float w = Fade(rz0);
		int a = (perm[cellX] + cellY) & 255;
		int aa = (perm[a] + cellZ) & 255;
		int ab = (perm[a + 1] + cellZ) & 255;
		int b = (perm[cellX + 1] + cellY) & 255;
		int ba = (perm[b] + cellZ) & 255;
		int bb = (perm[b + 1] + cellZ) & 255;
		float c000 = Grad(perm[aa], rx0, ry0, rz0);
		float c100 = Grad(perm[ba], rx0 - 1f, ry0, rz0);
		float c010 = Grad(perm[ab], rx0, ry0 - 1f, rz0);
		float c110 = Grad(perm[bb], rx0 - 1f, ry0 - 1f, rz0);
		float c001 = Grad(perm[aa + 1], rx0, ry0, rz0 - 1f);
		float c101 = Grad(perm[ba + 1], rx0 - 1f, ry0, rz0 - 1f);
		float c011 = Grad(perm[ab + 1], rx0, ry0 - 1f, rz0 - 1f);
		float c111 = Grad(perm[bb + 1], rx0 - 1f, ry0 - 1f, rz0 - 1f);
		float lower = Lerp(v, Lerp(u, c000, c100), Lerp(u, c010, c110));
		float upper = Lerp(v, Lerp(u, c001, c101), Lerp(u, c011, c111));
		return Lerp(w, lower, upper);
	}

	public static float Noise(Vector3 coord)
	{
		return Noise(coord.x, coord.y, coord.z);
	}

	public static float Fbm(float x, int octave)
	{
		float result = 0f;
		float amplitude = 0.5f;
		for (int i = 0; i < octave; i++)
		{
			result += Noise(x) * amplitude;
			x += x;
			amplitude *= 0.5f;
		}
		return result;
	}

	public static float Fbm(Vector2 coord, int octave)
	{
		float result = 0f;
		float amplitude = 0.5f;
		float x = coord.x;
		float y = coord.y;
		for (int i = 0; i < octave; i++)
		{
			result += Noise(x, y) * amplitude;
			x *= 2f;
			y *= 2f;
			amplitude *= 0.5f;
		}
		return result;
	}

	public static float Fbm(float x, float y, int octave)
	{
		float result = 0f;
		float amplitude = 0.5f;
		for (int i = 0; i < octave; i++)
		{
			result += Noise(x, y) * amplitude;
			x *= 2f;
			y *= 2f;
			amplitude *= 0.5f;
		}
		return result;
	}

	public static float Fbm(Vector3 coord, int octave)
	{
		float result = 0f;
		float amplitude = 0.5f;
		float y = coord.y;
		float z = coord.z;
		for (int i = 0; i < octave; i++)
		{
			result += Noise(coord.x, y, z) * amplitude;
			coord.x *= 2f;
			y *= 2f;
			z *= 2f;
			amplitude *= 0.5f;
		}
		return result;
	}

	public static float Fbm(float x, float y, float z, int octave)
	{
		float result = 0f;
		float amplitude = 0.5f;
		for (int i = 0; i < octave; i++)
		{
			result += Noise(x, y, z) * amplitude;
			x *= 2f;
			y *= 2f;
			z *= 2f;
			amplitude *= 0.5f;
		}
		return result;
	}

	private static float Fade(float t)
	{
		return t * t * t * (t * (t * 6f - 15f) + 10f);
	}

	private static float Lerp(float t, float a, float b)
	{
		return a + t * (b - a);
	}

	private static float Grad(int hash, float x)
	{
		if ((hash & 1) != 0)
		{
			x = 0f - x;
		}
		return x;
	}

	private static float Grad(int hash, float x, float y)
	{
		if ((hash & 1) != 0)
		{
			x = 0f - x;
		}
		if ((hash & 2) != 0)
		{
			y = 0f - y;
		}
		return y + x;
	}

	private static float Grad(int hash, float x, float y, float z)
	{
		int h = hash & 15;
		float u = (h < 8) ? x : y;
		float v = (h < 4) ? y : ((h == 12 || h == 14) ? x : z);
		return ((h & 1) == 0 ? u : 0f - u) + ((h & 2) == 0 ? v : 0f - v);
	}
}
