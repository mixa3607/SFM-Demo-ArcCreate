using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Static math helpers shared across gameplay: arc/lane/world coordinate conversion, floor position and Z conversion, arc line easing, and note/beatline/fade scaling.</summary>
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
			float centeredX = x + 0.75f;
			return centeredX + centeredX;
		}
	
		public static int WorldXToLane(float x)
		{
			float lane = (x - 10.625f) / -4.25f;
			return Mathf.RoundToInt(lane);
		}
	
		/// <summary>Converts arc Z to floor position, using the timing group's drop rate (falling back to the global setting when unset) and BaseBpm.</summary>
		public static double ZToFloorPosition(float z, int timingGroup)
		{
			TimingGroup group = Services.Chart.GetTimingGroup(timingGroup);
			GroupProperties groupProperties = group.GroupProperties;
			float dropRate = groupProperties.DropRateSC;
			if (float.IsNaN(dropRate))
			{
				dropRate = Settings.DropRate.Value;
			}
			float scaledZ = z / dropRate;
			float floorPosition = scaledZ * Values.BaseBpm;
			return floorPosition * -1000f;
		}
	
		public static double ZToFloorPosition(float z, GroupProperties groupProperties)
		{
			float dropRate = groupProperties.DropRateSC;
			if (float.IsNaN(dropRate))
			{
				dropRate = Settings.DropRate.Value;
			}
			float scaledZ = z / dropRate;
			float floorPosition = scaledZ * Values.BaseBpm;
			return floorPosition * -1000f;
		}
	
		public static double ZToFloorPosition(float z, float dropRate)
		{
			float scaledZ = z / dropRate;
			float floorPosition = scaledZ * Values.BaseBpm;
			return floorPosition * -1000f;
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
			double dropRateDouble = dropRate;
			double baseBpm = Values.BaseBpm;
			double beatCount = fp / baseBpm;
			double zMilli = beatCount * dropRateDouble;
			double z = zMilli / -1000.0;
			return (float)z;
		}
	
		public static float FloorPositionToZ(double fp, float dropRate)
		{
			double dropRateDouble = dropRate;
			double baseBpm = Values.BaseBpm;
			double beatCount = fp / baseBpm;
			double zMilli = beatCount * dropRateDouble;
			double z = zMilli / -1000.0;
			return (float)z;
		}
	
		/// <summary>Straight-line interpolation between start and end by t.</summary>
		public static float S(float start, float end, float t)
		{
			float startWeight = 1f - t;
			float endContribution = end * t;
			float startContribution = startWeight * start;
			return startContribution + endContribution;
		}
	
		public static float O(float start, float end, float t)
		{
			float angle = t * 1.5707963f;
			float cosine = Mathf.Cos(angle);
			float delta = end - start;
			float oneMinusCosine = 1f - cosine;
			float offset = oneMinusCosine * delta;
			return offset + start;
		}
	
		public static float I(float start, float end, float t)
		{
			float angle = t * 1.5707963f;
			float sine = Mathf.Sin(angle);
			float delta = end - start;
			float offset = sine * delta;
			return offset + start;
		}
	
		/// <summary>Cubic Bezier easing between start and end, used by ArcLineType.B.</summary>
		public static float B(float start, float end, float t)
		{
			float oneMinusT = 1f - t;
			float oneMinusTSq = Mathf.Pow(oneMinusT, 2f);
			float threeOneMinusTSq = oneMinusTSq * 3f;
			float threeOneMinusTSqT = threeOneMinusTSq * t;
			float startQuadTerm = threeOneMinusTSqT * start;
			float oneMinusTCubed = Mathf.Pow(oneMinusT, 3f);
			float startCubicTerm = oneMinusTCubed * start;
			float startTerms = startQuadTerm + startCubicTerm;
			float tSquared = Mathf.Pow(t, 2f);
			float threeOneMinusT = oneMinusT * 3f;
			float threeOneMinusTT2 = tSquared * threeOneMinusT;
			float endQuadTerm = threeOneMinusTT2 * end;
			float partialSum = startTerms + endQuadTerm;
			float tCubed = Mathf.Pow(t, 3f);
			float endCubicTerm = tCubed * end;
			return partialSum + endCubicTerm;
		}
	
		/// <summary>Horizontal arc easing dispatcher: Si/SiSi/SiSo use sine, So/SoSi/SoSo use cosine quarter-wave easing, and other types fall back to linear.</summary>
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
				float angle = t * 1.5707963f;
				float sine = Mathf.Sin(angle);
				float delta = end - start;
				float offset = sine * delta;
				return offset + start;
			}
			case ArcLineType.So:
			case ArcLineType.SoSi:
			case ArcLineType.SoSo:
			{
				float angle = t * 1.5707963f;
				float cosine = Mathf.Cos(angle);
				float delta = end - start;
				float oneMinusCosine = 1f - cosine;
				float offset = oneMinusCosine * delta;
				return offset + start;
			}
			default:
			{
				float startWeight = 1f - t;
				float endContribution = end * t;
				float startContribution = startWeight * start;
				return startContribution + endContribution;
			}
			}
		}
	
		/// <summary>Vertical arc easing dispatcher: SiSi/SoSi use sine, SiSo/SoSo use cosine, and other types fall back to linear.</summary>
		public static float Y(float start, float end, float t, ArcLineType type)
		{
			switch (type)
			{
			case ArcLineType.B:
				return B(start, end, t);
			case ArcLineType.SiSi:
			case ArcLineType.SoSi:
			{
				float angle = t * 1.5707963f;
				float sine = Mathf.Sin(angle);
				float delta = end - start;
				float offset = sine * delta;
				return offset + start;
			}
			case ArcLineType.SiSo:
			case ArcLineType.SoSo:
			{
				float angle = t * 1.5707963f;
				float cosine = Mathf.Cos(angle);
				float delta = end - start;
				float oneMinusCosine = 1f - cosine;
				float offset = oneMinusCosine * delta;
				return offset + start;
			}
			default:
			{
				float startWeight = 1f - t;
				float endContribution = end * t;
				float startContribution = startWeight * start;
				return startContribution + endContribution;
			}
			}
		}
	
		public static float Qi(float value)
		{
			return value * value * value;
		}
	
		public static float Qo(float value)
		{
			float shiftedValue = value - 1f;
			return shiftedValue * shiftedValue * shiftedValue + 1f;
		}
	
		/// <summary>Splits a long note span into judged timing points at TimingPointDensity, halving the density for extreme BPM; returns a single midpoint when the span is too short.</summary>
		public static List<int> CalculateLongNoteJudgeTimings(int from, int to, float bpm)
		{
			List<int> timings = new List<int>();
			float absBpm = Mathf.Abs(bpm);
			float beatMs = 60000f / absBpm;
			int divisor = ((absBpm >= 255f) ? 0 : 1) + 1;
			float beatMsPerDivisor = beatMs / divisor;
			float step = beatMsPerDivisor / Values.TimingPointDensity;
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
				float absZ = 0f - z;
				float scaledAbsZ = absZ * 6.25f;
				float normalizedAbsZ = scaledAbsZ / 100f;
				float negativeSizeScalar = normalizedAbsZ + 1.5f;
				return Mathf.Abs(negativeSizeScalar);
			}
			float scaledZ = z * 7.25f;
			float normalizedZ = scaledZ / 53.5f;
			float sizeScalar = normalizedZ + 1.5f;
			return Mathf.Abs(sizeScalar);
		}
	
		public static float CalculateBeatlineSizeScalar(float thickness, float z)
		{
			float scaledThickness = thickness * 3f;
			if (z <= 0f)
			{
				float absZ = 0f - z;
				float scaledAbsZ = absZ * scaledThickness;
				float normalizedAbsZ = scaledAbsZ / 100f;
				float negativeSizeScalar = normalizedAbsZ + thickness;
				return Mathf.Abs(negativeSizeScalar);
			}
			float scaledZ = scaledThickness * z;
			float normalizedZ = scaledZ / 53.5f;
			float sizeScalar = normalizedZ + thickness;
			return Mathf.Abs(sizeScalar);
		}
	
		/// <summary>Returns clip alpha based on the distance to the nearest render-range edge, fading over a 20-unit band and clamping to [0, 1].</summary>
		public static float CalculateFadeOutAlpha(float z)
		{
			if (z <= 0f)
			{
				float distanceFromNearPlane = z + 100f;
				float nearAlpha = distanceFromNearPlane / 20f;
				if (nearAlpha >= 0f)
				{
					if (nearAlpha <= 1f)
					{
						return nearAlpha;
					}
					return 1f;
				}
				return 0f;
			}
			float distanceToFarPlane = 53.5f - z;
			float farAlpha = distanceToFarPlane / 20f;
			if (farAlpha >= 0f)
			{
				if (farAlpha <= 1f)
				{
					return farAlpha;
				}
				return 1f;
			}
			return 0f;
		}
	
		/// <summary>Converts an arc judge interval into a lock duration in milliseconds, capped at 1000.</summary>
		public static int CalculateArcLockDuration(float arcJudgeInterval)
		{
			int lockDurationMs = Mathf.RoundToInt(arcJudgeInterval * 4f);
			if (lockDurationMs < 1000)
			{
				return lockDurationMs;
			}
			return 1000;
		}
	
		/// <summary>Returns the arc segment length for a resolution, doubling it for durations of 1000 ms or more; returns the duration itself when resolution is zero.</summary>
		public static float CalculateArcSegmentLength(int duration, float arcResolution)
		{
			if (arcResolution == 0f)
			{
				return duration;
			}
			float baseSegmentLength = 71.42857f / arcResolution;
			if (duration >= 1000)
			{
				return baseSegmentLength + baseSegmentLength;
			}
			return baseSegmentLength;
		}
	}
	
}