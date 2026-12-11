using System;
using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Utility
{
	/// <summary>Static easing functions with the (start, end, x) signature used by scenecontrol channels and selected by string alias via FromString.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 1)]
	[EmmySingleton]
	[MoonSharpUserData]
	public class Easing
	{
		/// <summary>Single-precision pi used by the sine-based easing formulas.</summary>
		private const float Pi = 3.1415927f;
	
		/// <summary>Maps easing alias strings (e.g. "linear", "si", "2i") to their delegates; unknown aliases fall back to Linear.</summary>
		private static readonly Dictionary<string, Func<float, float, float, float>> StringMapping;
	
		public static float Linear(float start, float end, float x)
		{
			float delta = end - start;
			float scaledDelta = delta * x;
			return scaledDelta + start;
		}
	
		public static float InConst(float start, float end, float x)
		{
			return start;
		}
	
		public static float OutConst(float start, float end, float x)
		{
			return end;
		}
	
		/// <summary>Step easing that holds start until x reaches 0.5, then snaps to end.</summary>
		public static float InOutConst(float start, float end, float x)
		{
			bool pastMidpoint = x > 0.5f;
			bool atMidpoint = x == 0.5f;
			if (pastMidpoint | atMidpoint)
			{
				start = end;
			}
			return start;
		}
	
		public static float InSine(float start, float end, float x)
		{
			float angle = x * Pi;
			float halfAngle = angle * 0.5f;
			float cosine = Mathf.Cos(halfAngle);
			float delta = end - start;
			float eased = 1f - cosine;
			float offset = eased * delta;
			return offset + start;
		}
	
		public static float OutSine(float start, float end, float x)
		{
			float angle = x * Pi;
			float halfAngle = angle * 0.5f;
			float sine = Mathf.Sin(halfAngle);
			float delta = end - start;
			float offset = sine * delta;
			return offset + start;
		}
	
		public static float InOutSine(float start, float end, float x)
		{
			float angle = x * Pi;
			float cosine = Mathf.Cos(angle);
			float delta = end - start;
			float eased = 1f - cosine;
			float scaled = eased * delta;
			float offset = scaled * 0.5f;
			return offset + start;
		}
	
		public static float InQuad(float start, float end, float x)
		{
			float delta = end - start;
			float deltaX = delta * x;
			float offset = deltaX * x;
			return offset + start;
		}
	
		public static float OutQuad(float start, float end, float x)
		{
			float delta = end - start;
			float invX = 1f - x;
			float invXAgain = 1f - x;
			float invXSquared = invX * invXAgain;
			float eased = 1f - invXSquared;
			float offset = eased * delta;
			return offset + start;
		}
	
		public static float InOutQuad(float start, float end, float x)
		{
			float num = end - start;
			float num2 = x + x;
			if (0.5f > x)
			{
				float num3 = num2 * x;
				float num4 = num * num3;
				return num4 + start;
			}
			float num5 = x + x;
			float num6 = 2f - num2;
			float num7 = 2f - num5;
			float num8 = num7 * num6;
			float num9 = num8 * 0.5f;
			float num10 = 1f - num9;
			float num11 = num * num10;
			return num11 + start;
		}
	
		public static float InCubic(float start, float end, float x)
		{
			float xSquared = x * x;
			float delta = end - start;
			float xCubed = xSquared * x;
			float offset = xCubed * delta;
			return offset + start;
		}
	
		public static float OutCubic(float start, float end, float x)
		{
			float invX = 1f - x;
			float invXCubed = Mathf.Pow(invX, 3f);
			float eased = 1f - invXCubed;
			float delta = end - start;
			float offset = eased * delta;
			return offset + start;
		}
	
		public static float InOutCubic(float start, float end, float x)
		{
			float num = end - start;
			float num4;
			if (0.5f > x)
			{
				float num2 = x * 4f;
				float num3 = num2 * x;
				num4 = num3 * x;
			}
			else
			{
				float num5 = x * -2f;
				float f = num5 + 2f;
				float num6 = Mathf.Pow(f, 3f);
				float num7 = num6 * 0.5f;
				num4 = 1f - num7;
			}
			float num8 = num * num4;
			return num8 + start;
		}
	
		public static float InQuart(float start, float end, float x)
		{
			float xSquared = x * x;
			float delta = end - start;
			float xCubed = xSquared * x;
			float xQuart = xCubed * x;
			float offset = xQuart * delta;
			return offset + start;
		}
	
		public static float OutQuart(float start, float end, float x)
		{
			float invX = 1f - x;
			float invXQuart = Mathf.Pow(invX, 4f);
			float eased = 1f - invXQuart;
			float delta = end - start;
			float offset = eased * delta;
			return offset + start;
		}
	
		public static float InOutQuart(float start, float end, float x)
		{
			float num = end - start;
			float num5;
			if (0.5f > x)
			{
				float num2 = x * 8f;
				float num3 = num2 * x;
				float num4 = num3 * x;
				num5 = num4 * x;
			}
			else
			{
				float num6 = x * -2f;
				float f = num6 + 2f;
				float num7 = Mathf.Pow(f, 4f);
				float num8 = num7 * 0.5f;
				num5 = 1f - num8;
			}
			float num9 = num * num5;
			return num9 + start;
		}
	
		public static float InQuint(float start, float end, float x)
		{
			float xSquared = x * x;
			float delta = end - start;
			float xCubed = xSquared * x;
			float xQuart = xCubed * x;
			float xQuint = xQuart * x;
			float offset = xQuint * delta;
			return offset + start;
		}
	
		public static float OutQuint(float start, float end, float x)
		{
			float invX = 1f - x;
			float invXQuint = Mathf.Pow(invX, 5f);
			float eased = 1f - invXQuint;
			float delta = end - start;
			float offset = eased * delta;
			return offset + start;
		}
	
		public static float InOutQuint(float start, float end, float x)
		{
			float num = end - start;
			float num6;
			if (0.5f > x)
			{
				float num2 = x * 16f;
				float num3 = num2 * x;
				float num4 = num3 * x;
				float num5 = num4 * x;
				num6 = num5 * x;
			}
			else
			{
				float num7 = x * -2f;
				float f = num7 + 2f;
				float num8 = Mathf.Pow(f, 5f);
				float num9 = num8 * 0.5f;
				num6 = 1f - num9;
			}
			float num10 = num * num6;
			return num10 + start;
		}
	
		public static float InExpo(float start, float end, float x)
		{
			float delta = end - start;
			float eased;
			if (x != 0f)
			{
				float scaledX = x * 10f;
				float exponent = scaledX - 10f;
				eased = Mathf.Pow(2f, exponent);
			}
			else
			{
				eased = 0f;
			}
			float offset = delta * eased;
			return offset + start;
		}
	
		public static float OutExpo(float start, float end, float x)
		{
			float delta = end - start;
			float eased;
			if (x != 1f)
			{
				float exponent = x * -10f;
				float power = Mathf.Pow(2f, exponent);
				eased = 1f - power;
			}
			else
			{
				eased = 1f;
			}
			float offset = delta * eased;
			return offset + start;
		}
	
		public static float InOutExpo(float start, float end, float x)
		{
			float num = end - start;
			float num7;
			if (x != 0f)
			{
				if (x != 1f)
				{
					float num4;
					if (0.5f > x)
					{
						float num2 = x * 20f;
						float p = num2 - 10f;
						float num3 = Mathf.Pow(2f, p);
						num4 = num3;
					}
					else
					{
						float num5 = x * -20f;
						float p2 = num5 + 10f;
						float num6 = Mathf.Pow(2f, p2);
						num4 = 2f - num6;
					}
					num7 = num4 * 0.5f;
				}
				else
				{
					num7 = 1f;
				}
			}
			else
			{
				num7 = 0f;
			}
			float num8 = num * num7;
			return num8 + start;
		}
	
		public static float InCirc(float start, float end, float x)
		{
			float xSquared = Mathf.Pow(x, 2f);
			float circleTerm = 1f - xSquared;
			float root = ((0f > circleTerm) ? Mathf.Sqrt(circleTerm) : Mathf.Sqrt(circleTerm));
			float eased = 1f - root;
			float delta = end - start;
			float offset = eased * delta;
			return offset + start;
		}
	
		public static float OutCirc(float start, float end, float x)
		{
			float shiftedX = x - 1f;
			float shiftedXSquared = Mathf.Pow(shiftedX, 2f);
			float circleTerm = 1f - shiftedXSquared;
			float root = ((0f > circleTerm) ? Mathf.Sqrt(circleTerm) : Mathf.Sqrt(circleTerm));
			float delta = end - start;
			float offset = root * delta;
			return offset + start;
		}
	
		public static float InOutCirc(float start, float end, float x)
		{
			float num = end - start;
			float num5;
			if (0.5f > x)
			{
				float f = x + x;
				float num2 = Mathf.Pow(f, 2f);
				float num3 = 1f - num2;
				if (!(0f > num3))
				{
					float num4 = Mathf.Sqrt(num3);
					num5 = 1f - num4;
				}
				else
				{
					float num6 = Mathf.Sqrt(num3);
					num5 = 1f - num6;
				}
			}
			else
			{
				float num7 = x * -2f;
				float f2 = num7 + 2f;
				float num8 = Mathf.Pow(f2, 2f);
				float num9 = 1f - num8;
				float num10;
				if (!(0f > num9))
				{
					num10 = Mathf.Sqrt(num9);
				}
				else
				{
					float num11 = Mathf.Sqrt(num9);
					num10 = num11;
				}
				num5 = num10 + 1f;
			}
			float num12 = num5 * 0.5f;
			float num13 = num * num12;
			return num13 + start;
		}
	
		public static float InBack(float start, float end, float x)
		{
			float num = x * 1.70158f;
			float num2 = end - start;
			float num3 = x * 2.70158f;
			float num4 = num * x;
			float num5 = num3 * x;
			float num6 = num5 * x;
			float num7 = num6 - num4;
			float num8 = num7 * num2;
			return num8 + start;
		}
	
		public static float OutBack(float start, float end, float x)
		{
			float f = x - 1f;
			float num = Mathf.Pow(f, 3f);
			float f2 = x - 1f;
			float num2 = num * 2.70158f;
			float num3 = num2 + 1f;
			float num4 = Mathf.Pow(f2, 2f);
			float num5 = num4 * 1.70158f;
			float num6 = end - start;
			float num7 = num3 + num5;
			float num8 = num7 * num6;
			return num8 + start;
		}
	
		public static float InOutBack(float start, float end, float x)
		{
			float num = end - start;
			float num5;
			if (0.5f > x)
			{
				float f = x + x;
				float num2 = Mathf.Pow(f, 2f);
				float num3 = x * 7.189819f;
				float num4 = num3 - 2.5949094f;
				num5 = num2 * num4;
			}
			else
			{
				float num6 = x + x;
				float f2 = num6 - 2f;
				float num7 = Mathf.Pow(f2, 2f);
				float num8 = x + x;
				float num9 = num8 - 2f;
				float num10 = num9 * 3.5949094f;
				float num11 = num10 + 2.5949094f;
				float num12 = num7 * num11;
				num5 = num12 + 2f;
			}
			float num13 = num5 * 0.5f;
			float num14 = num * num13;
			return num14 + start;
		}
	
		public static float InElastic(float start, float end, float x)
		{
			float num = end - start;
			float num8;
			if (x != 0f)
			{
				if (x != 1f)
				{
					float num2 = x * 10f;
					float p = num2 - 10f;
					float num3 = Mathf.Pow(2f, p);
					float num4 = x * 10f;
					float num5 = 0f - num3;
					float num6 = num4 - 10.75f;
					float f = num6 * 2.0943952f;
					float num7 = Mathf.Sin(f);
					num8 = num5 * num7;
				}
				else
				{
					num8 = 1f;
				}
			}
			else
			{
				num8 = 0f;
			}
			float num9 = num * num8;
			return num9 + start;
		}
	
		public static float OutElastic(float start, float end, float x)
		{
			float num = end - start;
			float num8;
			if (x != 0f)
			{
				if (x != 1f)
				{
					float num2 = x * 10f;
					float num3 = num2 - 0.75f;
					float f = num3 * 2.0943952f;
					float num4 = Mathf.Sin(f);
					float p = x * -10f;
					float num5 = Mathf.Pow(2f, p);
					float num6 = num4 * num5;
					float num7 = num6 + 1f;
					num8 = num7;
				}
				else
				{
					num8 = 1f;
				}
			}
			else
			{
				num8 = 0f;
			}
			float num9 = num * num8;
			return num9 + start;
		}
	
		public static float InOutElastic(float start, float end, float x)
		{
			float num = end - start;
			float num9;
			if (x != 0f)
			{
				if (x != 1f)
				{
					if (0.5f > x)
					{
						float num2 = x * 20f;
						float num3 = num2 - 11.125f;
						float f = num3 * 1.3962635f;
						float num4 = Mathf.Sin(f);
						float num5 = x * 20f;
						float p = num5 - 10f;
						float num6 = Mathf.Pow(2f, p);
						float num7 = num4 * num6;
						float num8 = 0f - num7;
						num9 = num8 * 0.5f;
					}
					else
					{
						float num10 = x * 20f;
						float num11 = num10 - 11.125f;
						float f2 = num11 * 1.3962635f;
						float num12 = Mathf.Sin(f2);
						float num13 = x * -20f;
						float p2 = num13 + 10f;
						float num14 = Mathf.Pow(2f, p2);
						float num15 = num12 * num14;
						float num16 = num15 * 0.5f;
						float num17 = num16 + 1f;
						num9 = num17;
					}
				}
				else
				{
					num9 = 1f;
				}
			}
			else
			{
				num9 = 0f;
			}
			float num18 = num * num9;
			return num18 + start;
		}
	
		public static float InBounce(float start, float end, float x)
		{
			float invX = 1f - x;
			float bounced = OutBounce(start, end, invX);
			return end - bounced;
		}
	
		public static float OutBounce(float start, float end, float x)
		{
			float num = end - start;
			if (372f / 1023f > x)
			{
				float num2 = x * x;
				float num3 = num * num2;
				return num3 + start;
			}
			if (744f / 1023f > x)
			{
				float num4 = x - 558f / 1023f;
				float num5 = num4 * num4;
				float num6 = num5 + 0.75f;
				float num7 = num * num6;
				return num7 + start;
			}
			double num8 = x;
			if (930.0 / 1023.0 > num8)
			{
				float num9 = x - 837f / 1023f;
				float num10 = num9 * num9;
				float num11 = num10 + 0.9375f;
				float num12 = num * num11;
				return num12 + start;
			}
			float num13 = x - 21f / 22f;
			float num14 = num13 * 7.5625f;
			float num15 = num14 * num13;
			float num16 = num15 + 63f / 64f;
			float num17 = num * num16;
			return num17 + start;
		}
	
		public static float InOutBounce(float start, float end, float x)
		{
			float num = end - start;
			float num5;
			if (0.5f > x)
			{
				float num2 = x + x;
				float num3 = 1f - num2;
				if (372f / 1023f > num3)
				{
					float num4 = num3 * num3;
					num5 = 1f - num4;
				}
				else if (744f / 1023f > num3)
				{
					float num6 = num3 - 558f / 1023f;
					float num7 = num6 * num6;
					float num8 = num7 + 0.75f;
					num5 = 1f - num8;
				}
				else
				{
					double num9 = num3;
					if (930.0 / 1023.0 > num9)
					{
						float num10 = num3 - 837f / 1023f;
						float num11 = num10 * num10;
						float num12 = num11 + 0.9375f;
						num5 = 1f - num12;
					}
					else
					{
						float num13 = num3 - 21f / 22f;
						float num14 = num13 * 7.5625f;
						float num15 = num14 * num13;
						float num16 = num15 + 63f / 64f;
						num5 = 1f - num16;
					}
				}
			}
			else
			{
				float num17 = x + x;
				float num18 = num17 - 1f;
				float num19;
				if (372f / 1023f > num18)
				{
					num19 = num18 * num18;
				}
				else if (744f / 1023f > num18)
				{
					float num20 = num18 - 558f / 1023f;
					float num21 = num20 * num20;
					num19 = num21 + 0.75f;
				}
				else
				{
					double num22 = num18;
					if (930.0 / 1023.0 > num22)
					{
						float num23 = num18 - 837f / 1023f;
						float num24 = num23 * num23;
						num19 = num24 + 0.9375f;
					}
					else
					{
						float num25 = num18 - 21f / 22f;
						float num26 = num25 * 7.5625f;
						float num27 = num26 * num25;
						num19 = num27 + 63f / 64f;
					}
				}
				num5 = num19 + 1f;
			}
			float num28 = num5 * 0.5f;
			float num29 = num * num28;
			return num29 + start;
		}
	
		/// <summary>Resolves an easing alias to its delegate, returning Linear when the alias is null, empty, or unrecognized.</summary>
		[MoonSharpHidden]
		public static Func<float, float, float, float> FromString(string easingName)
		{
			if (!string.IsNullOrEmpty(easingName) && StringMapping.ContainsKey(easingName))
			{
				return StringMapping[easingName];
			}
			return Linear;
		}
	
		private static float Cos(float x)
		{
			return Mathf.Cos(x);
		}
	
		private static float Sin(float x)
		{
			return Mathf.Sin(x);
		}
	
		private static float Pow(float x, float y)
		{
			return Mathf.Pow(x, y);
		}
	
		private static float Sqrt(float x)
		{
			if (!(0f > x))
			{
				return Mathf.Sqrt(x);
			}
			return Mathf.Sqrt(x);
		}
	
		static Easing()
		{
			Dictionary<string, Func<float, float, float, float>> mapping = new Dictionary<string, Func<float, float, float, float>>();
			Func<float, float, float, float> value = Linear;
			mapping.Add("linear", value);
			Func<float, float, float, float> value2 = Linear;
			mapping.Add("l", value2);
			Func<float, float, float, float> value3 = InConst;
			mapping.Add("inconstant", value3);
			Func<float, float, float, float> value4 = InConst;
			mapping.Add("inconst", value4);
			Func<float, float, float, float> value5 = InConst;
			mapping.Add("cnsti", value5);
			Func<float, float, float, float> value6 = OutConst;
			mapping.Add("outconstant", value6);
			Func<float, float, float, float> value7 = OutConst;
			mapping.Add("outconst", value7);
			Func<float, float, float, float> value8 = OutConst;
			mapping.Add("cnsto", value8);
			Func<float, float, float, float> value9 = InOutConst;
			mapping.Add("inoutconstant", value9);
			Func<float, float, float, float> value10 = InOutConst;
			mapping.Add("inoutconst", value10);
			Func<float, float, float, float> value11 = InOutConst;
			mapping.Add("cnstb", value11);
			Func<float, float, float, float> value12 = InSine;
			mapping.Add("insine", value12);
			Func<float, float, float, float> value13 = InSine;
			mapping.Add("si", value13);
			Func<float, float, float, float> value14 = OutSine;
			mapping.Add("outsine", value14);
			Func<float, float, float, float> value15 = OutSine;
			mapping.Add("so", value15);
			Func<float, float, float, float> value16 = InOutSine;
			mapping.Add("inoutsine", value16);
			Func<float, float, float, float> value17 = InOutSine;
			mapping.Add("b", value17);
			Func<float, float, float, float> value18 = InQuad;
			mapping.Add("inquadratic", value18);
			Func<float, float, float, float> value19 = InQuad;
			mapping.Add("inquad", value19);
			Func<float, float, float, float> value20 = InQuad;
			mapping.Add("2i", value20);
			Func<float, float, float, float> value21 = OutQuad;
			mapping.Add("outquadratic", value21);
			Func<float, float, float, float> value22 = OutQuad;
			mapping.Add("outquad", value22);
			Func<float, float, float, float> value23 = OutQuad;
			mapping.Add("2o", value23);
			Func<float, float, float, float> value24 = InOutQuad;
			mapping.Add("inoutquadratic", value24);
			Func<float, float, float, float> value25 = InOutQuad;
			mapping.Add("inoutquad", value25);
			Func<float, float, float, float> value26 = InOutQuad;
			mapping.Add("2b", value26);
			Func<float, float, float, float> value27 = InCubic;
			mapping.Add("incubic", value27);
			Func<float, float, float, float> value28 = InCubic;
			mapping.Add("3i", value28);
			Func<float, float, float, float> value29 = OutCubic;
			mapping.Add("outcubic", value29);
			Func<float, float, float, float> value30 = OutCubic;
			mapping.Add("outcube", value30);
			Func<float, float, float, float> value31 = OutCubic;
			mapping.Add("3o", value31);
			Func<float, float, float, float> value32 = InOutCubic;
			mapping.Add("inoutcubic", value32);
			Func<float, float, float, float> value33 = InOutCubic;
			mapping.Add("inoutcube", value33);
			Func<float, float, float, float> value34 = InOutCubic;
			mapping.Add("3b", value34);
			Func<float, float, float, float> value35 = InQuart;
			mapping.Add("inquartic", value35);
			Func<float, float, float, float> value36 = InQuart;
			mapping.Add("inquart", value36);
			Func<float, float, float, float> value37 = InQuart;
			mapping.Add("4i", value37);
			Func<float, float, float, float> value38 = OutQuart;
			mapping.Add("outquartic", value38);
			Func<float, float, float, float> value39 = OutQuart;
			mapping.Add("outquart", value39);
			Func<float, float, float, float> value40 = OutQuart;
			mapping.Add("4o", value40);
			Func<float, float, float, float> value41 = InOutQuart;
			mapping.Add("inoutquartic", value41);
			Func<float, float, float, float> value42 = InOutQuart;
			mapping.Add("inoutquart", value42);
			Func<float, float, float, float> value43 = InOutQuart;
			mapping.Add("4b", value43);
			Func<float, float, float, float> value44 = InQuint;
			mapping.Add("inquintic", value44);
			Func<float, float, float, float> value45 = InQuint;
			mapping.Add("inquint", value45);
			Func<float, float, float, float> value46 = InQuint;
			mapping.Add("5i", value46);
			Func<float, float, float, float> value47 = OutQuint;
			mapping.Add("outquintic", value47);
			Func<float, float, float, float> value48 = OutQuint;
			mapping.Add("outquint", value48);
			Func<float, float, float, float> value49 = OutQuint;
			mapping.Add("5o", value49);
			Func<float, float, float, float> value50 = InOutQuint;
			mapping.Add("inoutquintic", value50);
			Func<float, float, float, float> value51 = InOutQuint;
			mapping.Add("inoutquint", value51);
			Func<float, float, float, float> value52 = InOutQuint;
			mapping.Add("5b", value52);
			Func<float, float, float, float> value53 = InExpo;
			mapping.Add("inexponential", value53);
			Func<float, float, float, float> value54 = InExpo;
			mapping.Add("inexpo", value54);
			Func<float, float, float, float> value55 = InExpo;
			mapping.Add("exi", value55);
			Func<float, float, float, float> value56 = OutExpo;
			mapping.Add("outexponential", value56);
			Func<float, float, float, float> value57 = OutExpo;
			mapping.Add("outexpo", value57);
			Func<float, float, float, float> value58 = OutExpo;
			mapping.Add("exo", value58);
			Func<float, float, float, float> value59 = InOutExpo;
			mapping.Add("inoutexponential", value59);
			Func<float, float, float, float> value60 = InOutExpo;
			mapping.Add("inoutexpo", value60);
			Func<float, float, float, float> value61 = InOutExpo;
			mapping.Add("exb", value61);
			Func<float, float, float, float> value62 = InCirc;
			mapping.Add("incircle", value62);
			Func<float, float, float, float> value63 = InCirc;
			mapping.Add("incirc", value63);
			Func<float, float, float, float> value64 = InCirc;
			mapping.Add("ci", value64);
			Func<float, float, float, float> value65 = OutCirc;
			mapping.Add("outcircle", value65);
			Func<float, float, float, float> value66 = OutCirc;
			mapping.Add("outcirc", value66);
			Func<float, float, float, float> value67 = OutCirc;
			mapping.Add("co", value67);
			Func<float, float, float, float> value68 = InOutCirc;
			mapping.Add("inoutcircle", value68);
			Func<float, float, float, float> value69 = InOutCirc;
			mapping.Add("inoutcirc", value69);
			Func<float, float, float, float> value70 = InOutCirc;
			mapping.Add("cb", value70);
			Func<float, float, float, float> value71 = InBack;
			mapping.Add("inback", value71);
			Func<float, float, float, float> value72 = InBack;
			mapping.Add("bki", value72);
			Func<float, float, float, float> value73 = OutBack;
			mapping.Add("outback", value73);
			Func<float, float, float, float> value74 = OutBack;
			mapping.Add("bko", value74);
			Func<float, float, float, float> value75 = InOutBack;
			mapping.Add("inoutback", value75);
			Func<float, float, float, float> value76 = InOutBack;
			mapping.Add("bkb", value76);
			Func<float, float, float, float> value77 = InElastic;
			mapping.Add("inelastic", value77);
			Func<float, float, float, float> value78 = InElastic;
			mapping.Add("eli", value78);
			Func<float, float, float, float> value79 = OutElastic;
			mapping.Add("outelastic", value79);
			Func<float, float, float, float> value80 = OutElastic;
			mapping.Add("elo", value80);
			Func<float, float, float, float> value81 = InOutElastic;
			mapping.Add("inoutelastic", value81);
			Func<float, float, float, float> value82 = InOutElastic;
			mapping.Add("elb", value82);
			Func<float, float, float, float> value83 = InBounce;
			mapping.Add("inbounce", value83);
			Func<float, float, float, float> value84 = InBounce;
			mapping.Add("bni", value84);
			Func<float, float, float, float> value85 = OutBounce;
			mapping.Add("outbounce", value85);
			Func<float, float, float, float> value86 = OutBounce;
			mapping.Add("bno", value86);
			Func<float, float, float, float> value87 = InOutBounce;
			mapping.Add("inoutbounce", value87);
			Func<float, float, float, float> value88 = OutBounce;
			mapping.Add("bnb", value88);
			StringMapping = mapping;
		}
	}
	
}