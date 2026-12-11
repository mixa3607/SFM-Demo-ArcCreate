using UnityEngine;

namespace ArcCreate.Utility.Extension;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 1)]
public static class MathfExtension
{
	public static float EvaluateEllipse(float degree, float a, float b)
	{
		float radians = degree * 0.017453292f;
		float cos = Mathf.Cos(radians);
		float sin = Mathf.Sin(radians);
		float ab = a * b;
		float sinSquaredTerm = a * a * sin * sin;
		float cosSquaredTerm = b * b * cos * cos;
		return Mathf.Abs(ab / Mathf.Sqrt(sinSquaredTerm + cosSquaredTerm));
	}
}
