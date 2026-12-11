using ArcCreate.Utility.Extension;
using TMPro;
using UnityEngine;

namespace ArcCreate.Compose.Timeline;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class Tick : MonoBehaviour
{
	private int currentTiming = int.MinValue;

	private static readonly char[] ArrayChar;

	private RectTransform rect;

	[SerializeField]
	private TMP_Text text;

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
