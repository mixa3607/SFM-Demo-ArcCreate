using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ArcCreate.Gameplay.Score
{
	/// <summary>Applies the layout preset whose ScoreDisplayMode matches the Settings.ScoreDisplayMode value to the score text, predictive indicator, and title.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class ScoreElementsDisplay : MonoBehaviour
	{
		[Serializable]
		private struct DisplayMode
		{
			public ScoreDisplayMode Mode;
	
			public string TitleText;
	
			public bool ShowPredictive;
	
			public float OffsetMin;
	
			public float OffsetMax;
	
			public float FontSize;
		}
	
		[SerializeField]
		private TMP_Text scoreText;
	
		[SerializeField]
		private RectTransform scoreTextRect;
	
		[SerializeField]
		private TMP_Text scoreTitleText;
	
		[SerializeField]
		private GameObject predictiveDisplay;
	
		[SerializeField]
		private List<DisplayMode> displayModes;
	
		private void Awake()
		{
			Settings.ScoreDisplayMode.OnValueChanged.AddListener(OnScoreDisplayMode);
			OnScoreDisplayMode(Settings.ScoreDisplayMode.Value);
		}
	
		private void OnDestroy()
		{
			Settings.ScoreDisplayMode.OnValueChanged.RemoveListener(OnScoreDisplayMode);
		}
	
		private void OnScoreDisplayMode(int modeIndex)
		{
			foreach (DisplayMode displayMode in displayModes)
			{
				if (modeIndex == (int)displayMode.Mode)
				{
					predictiveDisplay.SetActive(displayMode.ShowPredictive);
					scoreTitleText.text = displayMode.TitleText;
					Vector2 offsetMin = scoreTextRect.offsetMin;
					scoreTextRect.offsetMin = new Vector2(displayMode.OffsetMin, offsetMin.y);
					Vector2 offsetMax = scoreTextRect.offsetMax;
					scoreTextRect.offsetMax = new Vector2(displayMode.OffsetMax, offsetMax.y);
					scoreText.fontSize = displayMode.FontSize;
				}
			}
		}
	}
	
}