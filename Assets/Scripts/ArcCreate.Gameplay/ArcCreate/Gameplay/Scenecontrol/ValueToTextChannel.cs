using System;
using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Text channel that renders a ValueChannel's numeric value as text using a fixed precision and a bounded character buffer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ValueToTextChannel : TextChannel
	{
		private ValueChannel source;
	
		/// <summary>Scratch buffer filled right-to-left then reversed in place; its length caps the rendered text size.</summary>
		private char[] charArray;
	
		private int precision;
	
		/// <summary>Last source value used to skip re-formatting when the input is unchanged.</summary>
		private float prevValue = float.NaN;
	
		/// <summary>Rendered length cached alongside prevValue so unchanged frames can return the previous result.</summary>
		private int prevLength;
	
		public override int MaxLength => charArray.Length;
	
		public ValueToTextChannel()
		{
		}
	
		public ValueToTextChannel(ValueChannel source, int maxLength = 10, int precision = 0)
		{
			this.source = source;
			charArray = new char[maxLength];
			this.precision = precision;
		}
	
		[MoonSharpUserDataMetamethod("__concat")]
		public static ConcatTextChannel Concat(ValueToTextChannel valueText, TextChannel textChannel)
		{
			return new ConcatTextChannel(valueText, textChannel);
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			source = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			charArray = new char[(int)properties[1]];
			precision = (int)properties[2];
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				serialization.AddUnitAndGetId(source),
				charArray.Length,
				precision
			};
		}
	
		/// <summary>Formats the source value into the buffer, trimming trailing fraction zeros, and reports the output length and whether it changed.</summary>
		public override char[] ValueAt(int timing, out int length, out bool hasChanged)
		{
			float value = source.ValueAt(timing);
			if (value == prevValue)
			{
				length = prevLength;
				hasChanged = false;
				return charArray;
			}
	
			prevValue = value;
			bool negative = value < 0f;
			float absValue = negative ? 0f - value : value;
			float epsilon = Mathf.Pow(10f, (float)(-precision));
			int writePos = precision;
			int trailingZeroCount = 0;
			if (precision > 0)
			{
				double fraction = absValue - (double)(int)absValue;
				int i = 0;
				do
				{
					double factor = fraction >= 0.0 ? 10.0 : -10.0;
					double scaled = fraction * factor;
					double rounded = Math.Round(scaled);
					int digit = epsilon >= Math.Abs(scaled - rounded) ? (int)Math.Round(scaled) : (int)scaled;
					int outDigit = digit <= 0 ? 0 : (digit <= 9 ? digit : 9);
					int nextTrailingZeroCount = trailingZeroCount + 1;
					trailingZeroCount = digit <= 0 ? nextTrailingZeroCount : 0;
					writePos--;
					charArray[writePos] = (char)(outDigit + 48);
					fraction = scaled - (double)outDigit;
					i++;
				}
				while (i < precision);
			}
	
			int integerPart = (int)absValue;
			if (trailingZeroCount < precision)
			{
				if (trailingZeroCount > 0)
				{
					int from = trailingZeroCount + writePos;
					int to = trailingZeroCount + writePos + precision;
					while (from < to)
					{
						charArray[from - trailingZeroCount] = charArray[from];
						from++;
					}
				}
				int dotIndex = writePos + precision - trailingZeroCount;
				writePos = dotIndex + 1;
				charArray[dotIndex] = '.';
			}
			else if (integerPart == 0)
			{
				negative = false;
			}
	
			if (trailingZeroCount == precision || precision == 0)
			{
				integerPart = (int)Math.Round((double)absValue);
			}
	
			if (integerPart != 0)
			{
				while (integerPart > 0)
				{
					charArray[writePos] = (char)(integerPart % 10 + 48);
					writePos++;
					integerPart /= 10;
				}
			}
			else
			{
				charArray[writePos] = '0';
				writePos++;
			}
	
			if (negative)
			{
				charArray[writePos] = '-';
				writePos++;
			}
	
			if (writePos >= 2)
			{
				for (int i = writePos / 2 - 1; i >= 0; i--)
				{
					char swapChar = charArray[i];
					charArray[i] = charArray[writePos - i - 1];
					charArray[writePos - i - 1] = swapChar;
				}
			}
	
			length = writePos;
			prevLength = writePos;
			hasChanged = true;
			return charArray;
		}
	}
	
}