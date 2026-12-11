using UnityEngine;

namespace ArcCreate.Utility.Extension
{
	/// <summary>Math helpers; EvaluateEllipse returns the polar radius of an axis-aligned ellipse at a given angle.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-38-10-813Z-b2ee5440", Notes = 1)]
	public static class MathfExtension
	{
		/// <summary>Evaluates the ellipse radius r = ab / sqrt(b^2 cos^2(t) + a^2 sin^2(t)) at the given angle in degrees.</summary>
		public static float EvaluateEllipse(float degree, float semiMajorAxis, float semiMinorAxis)
		{
			float radians = degree * 0.017453292f;
			float cos = Mathf.Cos(radians);
			float sin = Mathf.Sin(radians);
			float ab = semiMajorAxis * semiMinorAxis;
			float sinSquaredTerm = semiMajorAxis * semiMajorAxis * sin * sin;
			float cosSquaredTerm = semiMinorAxis * semiMinorAxis * cos * cos;
			return Mathf.Abs(ab / Mathf.Sqrt(sinSquaredTerm + cosSquaredTerm));
		}
	}
	
}