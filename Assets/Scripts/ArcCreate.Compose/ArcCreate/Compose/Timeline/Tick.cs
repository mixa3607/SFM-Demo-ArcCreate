using ArcCreate.Utility.Extension;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>A pooled timeline tick label that renders a timing value in milliseconds and is horizontally positioned by TicksDisplay.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class Tick : MonoBehaviour
	{
		/// <summary>Last timing value rendered, used to skip redundant digit updates on every layout pass.</summary>
		private int currentTiming = int.MinValue;
	
		/// <summary>Shared 16-char buffer that receives the right-aligned decimal digits of the timing value.</summary>
		private static readonly char[] ArrayChar;
	
		/// <summary>Cached RectTransform used to set the tick's anchored horizontal position.</summary>
		private RectTransform rect;
	
		/// <summary>TMP label that displays the timing value's digits.</summary>
		[SerializeField]
		private TMP_Text text;
	
		/// <summary>Places the tick at the given x position and re-renders its digits only when the timing value changes.</summary>
		public void SetTick(float x, int timing)
		{
			if (currentTiming != timing)
			{
				ArrayChar.SetNumberDigitsToArray(timing, out var length);
				char[] arrayChar = ArrayChar;
				int start = arrayChar.Length - length;
				text.SetCharArray(ArrayChar, start, length);
			}
			RectTransform rectTransform = rect;
			currentTiming = timing;
			rectTransform.anchoredPosition = new Vector2(x, rectTransform.anchoredPosition.y);
		}
	
		private void Awake()
		{
			RectTransform component = GetComponent<RectTransform>();
			rect = component;
		}
	
		static Tick()
		{
			char[] arrayChar = new char[16];
			ArrayChar = arrayChar;
		}
	}
	
}