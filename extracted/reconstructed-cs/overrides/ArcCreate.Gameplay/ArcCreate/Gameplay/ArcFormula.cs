using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public static class ArcFormula
{
	public static float ArcXToWorld(float x)
	{
		return x * -8.5f + 4.25f;
	}

	public static float ArcYToWorld(float y)
	{
		return y * 4.5f + 1f;
	}

	public static float WorldXToArc(float x)
	{
		return (x - 4.25f) / -4.25f * 0.5f;
	}

	public static float WorldYToArc(float y)
	{
		return (y - 1f) / 4.5f;
	}

	public static float LaneToWorldX(int lane)
	{
		return (float)lane * -4.25f + 10.625f;
	}

	public static float LaneToWorldX(float lane)
	{
		return lane * -4.25f + 10.625f;
	}

	public static float LaneToArcX(int lane)
	{
		return (float)lane * 0.5f - 0.75f;
	}

	public static bool WithinRenderRange(float z)
	{
		bool atOrAfterStart = z > -100f || z == -100f;
		if (!atOrAfterStart)
		{
			return false;
		}
		bool atOrBeforeEnd = 53.5f > z;
		bool atEnd = 53.5f == z;
		return atOrBeforeEnd | atEnd;
	}

	public static float ArcXToLane(float x)
	{
		float num = x + 0.75f;
		return num + num;
	}

	public static int WorldXToLane(float x)
	{
		float lane = (x - 10.625f) / -4.25f;
		return Mathf.RoundToInt(lane);
	}

	public static double ZToFloorPosition(float z, int timingGroup)
	{
		TimingGroup group = Services.Chart.GetTimingGroup(timingGroup);
		GroupProperties groupProperties = group.GroupProperties;
		float dropRate = groupProperties.DropRateSC;
		if (float.IsNaN(dropRate))
		{
			dropRate = Settings.DropRate.Value;
		}
		float num = z / dropRate;
		float num2 = num * Values.BaseBpm;
		return num2 * -1000f;
	}

	public static double ZToFloorPosition(float z, GroupProperties groupProperties)
	{
		float dropRate = groupProperties.DropRateSC;
		if (float.IsNaN(dropRate))
		{
			dropRate = Settings.DropRate.Value;
		}
		float num = z / dropRate;
		float num2 = num * Values.BaseBpm;
		return num2 * -1000f;
	}

	public static double ZToFloorPosition(float z, float dropRate)
	{
		float num = z / dropRate;
		float num2 = num * Values.BaseBpm;
		return num2 * -1000f;
	}

	public static float FloorPositionToZ(double fp, int timingGroup)
	{
		TimingGroup group = Services.Chart.GetTimingGroup(timingGroup);
		return FloorPositionToZ(fp, group.GroupProperties);
	}

	public static float FloorPositionToZ(double fp, TimingGroup timingGroup)
	{
		return FloorPositionToZ(fp, timingGroup.GroupProperties);
	}

	public static float FloorPositionToZ(double fp, GroupProperties groupProperties)
	{
		float dropRate = groupProperties.DropRateSC;
		if (float.IsNaN(dropRate))
		{
			dropRate = Settings.DropRate.Value;
		}
		double num = dropRate;
		double num2 = Values.BaseBpm;
		double num3 = fp / num2;
		double num4 = num3 * num;
		double num5 = num4 / -1000.0;
		return (float)num5;
	}

	public static float FloorPositionToZ(double fp, float dropRate)
	{
		double num = dropRate;
		double num2 = Values.BaseBpm;
		double num3 = fp / num2;
		double num4 = num3 * num;
		double num5 = num4 / -1000.0;
		return (float)num5;
	}

	public static float S(float start, float end, float t)
	{
		float num = 1f - t;
		float num2 = end * t;
		float num3 = num * start;
		return num3 + num2;
	}

	public static float O(float start, float end, float t)
	{
		float f = t * 1.5707963f;
		float num = Mathf.Cos(f);
		float num2 = end - start;
		float num3 = 1f - num;
		float num4 = num3 * num2;
		return num4 + start;
	}

	public static float I(float start, float end, float t)
	{
		float f = t * 1.5707963f;
		float num = Mathf.Sin(f);
		float num2 = end - start;
		float num3 = num * num2;
		return num3 + start;
	}

	public static float B(float start, float end, float t)
	{
		float num = 1f - t;
		float num2 = Mathf.Pow(num, 2f);
		float num3 = num2 * 3f;
		float num4 = num3 * t;
		float num5 = num4 * start;
		float num6 = Mathf.Pow(num, 3f);
		float num7 = num6 * start;
		float num8 = num5 + num7;
		float num9 = Mathf.Pow(t, 2f);
		float num10 = num * 3f;
		float num11 = num9 * num10;
		float num12 = num11 * end;
		float num13 = num8 + num12;
		float num14 = Mathf.Pow(t, 3f);
		float num15 = num14 * end;
		return num13 + num15;
	}

	public static float X(float start, float end, float t, ArcLineType type)
	{
		switch (type)
		{
		case ArcLineType.B:
			return B(start, end, t);
		case ArcLineType.Si:
		case ArcLineType.SiSi:
		case ArcLineType.SiSo:
		{
			float f2 = t * 1.5707963f;
			float num8 = Mathf.Sin(f2);
			float num9 = end - start;
			float num10 = num8 * num9;
			return num10 + start;
		}
		case ArcLineType.So:
		case ArcLineType.SoSi:
		case ArcLineType.SoSo:
		{
			float f = t * 1.5707963f;
			float num4 = Mathf.Cos(f);
			float num5 = end - start;
			float num6 = 1f - num4;
			float num7 = num6 * num5;
			return num7 + start;
		}
		default:
		{
			float num = 1f - t;
			float num2 = end * t;
			float num3 = num * start;
			return num3 + num2;
		}
		}
	}

	public static float Y(float start, float end, float t, ArcLineType type)
	{
		switch (type)
		{
		case ArcLineType.B:
			return B(start, end, t);
		case ArcLineType.SiSi:
		case ArcLineType.SoSi:
		{
			float f2 = t * 1.5707963f;
			float num8 = Mathf.Sin(f2);
			float num9 = end - start;
			float num10 = num8 * num9;
			return num10 + start;
		}
		case ArcLineType.SiSo:
		case ArcLineType.SoSo:
		{
			float f = t * 1.5707963f;
			float num4 = Mathf.Cos(f);
			float num5 = end - start;
			float num6 = 1f - num4;
			float num7 = num6 * num5;
			return num7 + start;
		}
		default:
		{
			float num = 1f - t;
			float num2 = end * t;
			float num3 = num * start;
			return num3 + num2;
		}
		}
	}

	public static float Qi(float value)
	{
		return value * value * value;
	}

	public static float Qo(float value)
	{
		float num = value - 1f;
		return num * num * num + 1f;
	}

	public static List<int> CalculateLongNoteJudgeTimings(int from, int to, float bpm)
	{
		List<int> timings = new List<int>();
		float absBpm = Mathf.Abs(bpm);
		float beatMs = 60000f / absBpm;
		int divisor = ((absBpm >= 255f) ? 0 : 1) + 1;
		float num = beatMs / divisor;
		float step = num / Values.TimingPointDensity;
		int count = (int)((to - from) / step);
		if (count > 1)
		{
			for (int i = 1; i < count; i++)
			{
				int timing = (int)(i * step + from);
				if (timing < to)
				{
					timings.Add(timing);
				}
			}
		}
		else
		{
			timings.Add((int)((to - from) * 0.5f + from));
		}
		return timings;
	}

	public static float CalculateTapSizeScalar(float z)
	{
		if (z <= 0f)
		{
			float num3 = 0f - z;
			float num4 = num3 * 6.25f;
			float num5 = num4 / 100f;
			float f2 = num5 + 1.5f;
			return Mathf.Abs(f2);
		}
		float num = z * 7.25f;
		float num2 = num / 53.5f;
		float f = num2 + 1.5f;
		return Mathf.Abs(f);
	}

	public static float CalculateBeatlineSizeScalar(float thickness, float z)
	{
		float num = thickness * 3f;
		if (z <= 0f)
		{
			float num4 = 0f - z;
			float num5 = num4 * num;
			float num6 = num5 / 100f;
			float f2 = num6 + thickness;
			return Mathf.Abs(f2);
		}
		float num2 = num * z;
		float num3 = num2 / 53.5f;
		float f = num3 + thickness;
		return Mathf.Abs(f);
	}

	public static float CalculateFadeOutAlpha(float z)
	{
		if (z <= 0f)
		{
			float num3 = z + 100f;
			float num4 = num3 / 20f;
			if (num4 >= 0f)
			{
				if (num4 <= 1f)
				{
					return num4;
				}
				return 1f;
			}
			return 0f;
		}
		float num = 53.5f - z;
		float num2 = num / 20f;
		if (num2 >= 0f)
		{
			if (num2 <= 1f)
			{
				return num2;
			}
			return 1f;
		}
		return 0f;
	}

	public static int CalculateArcLockDuration(float arcJudgeInterval)
	{
		int num = Mathf.RoundToInt(arcJudgeInterval * 4f);
		if (num < 1000)
		{
			return num;
		}
		return 1000;
	}

	public static float CalculateArcSegmentLength(int duration, float arcResolution)
	{
		if (arcResolution == 0f)
		{
			return duration;
		}
		float num = 71.42857f / arcResolution;
		if (duration >= 1000)
		{
			return num + num;
		}
		return num;
	}
}
