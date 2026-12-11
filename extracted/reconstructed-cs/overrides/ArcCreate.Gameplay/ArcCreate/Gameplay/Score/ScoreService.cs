using System;
using System.Collections.Generic;
using ArcCreate.Data;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Utility;
using ArcCreate.Utility.Extension;
using TMPro;
using UnityEngine;

namespace ArcCreate.Gameplay.Score;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
public class ScoreService : MonoBehaviour, IScoreService
{
	[SerializeField]
	private TMP_Text comboText;

	[SerializeField]
	private TMP_Text predictedGradeText;

	[SerializeField]
	private TMP_Text scoreText;

	[SerializeField]
	private Color comboLostColor;

	[SerializeField]
	private GameObject predictedGradeParent;

	[Header("Indicator")]
	[SerializeField]
	private GameObject frIndicator;

	[SerializeField]
	private GameObject pmIndicator;

	[SerializeField]
	private GameObject maxIndicator;

	[SerializeField]
	private Transform indicatorsContainer;

	[SerializeField]
	private Transform[] indicatorParents;

	private readonly char[] scoreCharArray;

	private readonly char[] comboCharArray;

	private readonly int[] judgeCounts;

	private int currentCombo;

	private int maxCombo;

	private int noteCount;

	private double currentScoreFull;

	private double currentScorePartial;

	private double currentCountFull;

	private double currentCountPartial;

	private float comboRedmix;

	private readonly StatisticCalculator offsetCalculator;

	private readonly UnorderedList<ScoreEvent> pendingScoreEvents;

	private readonly List<JudgementResult> resultReceivedThisFrame;

	private Grade[] cachedGradeOptions;

	public int CurrentScore
	{
		get
		{
			double a = currentScorePartial + currentScoreFull;
			double num = Math.Round(a);
			return (int)num;
		}
	}

	public int CurrentCombo => currentCombo;

	public int NoteCount => noteCount;

	private double CurrentScoreTotal => currentScorePartial + currentScoreFull;

	private double CurrentCountTotal => currentCountPartial + currentCountFull;

	public int GetJudgementCount(JudgementResult type)
	{
		int[] array = judgeCounts;
		return array[(int)type];
	}

	public void SetJudgementCount(JudgementResult type, int count)
	{
		int[] array = judgeCounts;
		array[(int)type] = count;
	}

	public void ProcessJudgement(JudgementResult result, Option<int> offset)
	{
		resultReceivedThisFrame.Add(result);
		int[] array = judgeCounts;
		int num = array[(int)result] + 1;
		array[(int)result] = num;

		if (result.IsMiss())
		{
			currentCombo = 0;
			if (Mathf.Approximately(comboRedmix, 0f))
			{
				comboRedmix = 1f;
			}

			pendingScoreEvents.Add(new ScoreEvent
			{
				Timing = Services.Audio.ChartTiming,
			});
			frIndicator.SetActive(value: false);
			pmIndicator.SetActive(value: false);
			maxIndicator.SetActive(value: false);
			return;
		}

		int num2 = maxCombo;
		int num3 = ++currentCombo;
		comboRedmix = 0f;
		if (num3 <= num2)
		{
			num3 = num2;
		}

		maxCombo = num3;

		double score;
		if (noteCount != 0)
		{
			score = 10000000.0 / noteCount;
		}
		else
		{
			score = 0.0;
		}

		if (result.IsGood())
		{
			pmIndicator.SetActive(value: false);
			score *= 0.5;
			maxIndicator.SetActive(value: false);
		}
		else if (!result.IsMax())
		{
			maxIndicator.SetActive(value: false);
		}
		else
		{
			score += 1.0;
		}

		pendingScoreEvents.Add(new ScoreEvent
		{
			Timing = Services.Audio.ChartTiming,
			Score = score,
		});

		if (offset.HasValue)
		{
			offsetCalculator.UpdateStatistics(offset.Value);
		}
	}

	public void UpdateScore(int currentTiming)
	{
		float num = comboRedmix;
		float deltaTime = Time.deltaTime;
		float num2 = deltaTime / Values.ComboLostFlashDuration;
		float num3 = num - num2;
		int combo = currentCombo;
		if (!(num3 > 0f))
		{
			num3 = 0f;
		}

		comboRedmix = num3;
		SetCombo(combo);
		currentScorePartial = 0.0;
		currentCountPartial = 0.0;
		int count = pendingScoreEvents.Count;
		for (int i = count - 1; i >= 0; i--)
		{
			ScoreEvent scoreEvent = pendingScoreEvents[i];
			if (currentTiming > scoreEvent.Timing + Values.ScoreModifyDelay)
			{
				pendingScoreEvents.RemoveAt(i);
				double num4 = scoreEvent.Score + currentScoreFull;
				double num5 = currentCountFull + 1.0;
				currentScoreFull = num4;
				currentCountFull = num5;
			}
			else
			{
				double num6 = (double)(currentTiming - scoreEvent.Timing) / Values.ScoreModifyDelay;
				double num7 = ((0.0 > num6) ? 0.0 : num6);
				double num8 = scoreEvent.Score * num7;
				double num9 = num7 + currentCountPartial;
				double num10 = num8 + currentScorePartial;
				currentCountPartial = num9;
				currentScorePartial = num10;
			}
		}
	}

	public void UpdateDisplay()
	{
		double count = currentCountPartial + currentCountFull;
		double score = currentScorePartial + currentScoreFull;
		SetScore(score, count);
	}

	public void ResetScoreTo(int currentCombo, int noteCount)
	{
		this.currentCombo = currentCombo;
		maxCombo = currentCombo;
		this.noteCount = noteCount;
		SetCombo(currentCombo);
		pendingScoreEvents.Clear();
		currentScorePartial = 0.0;
		currentCountPartial = 0.0;
		for (int i = 0; i < judgeCounts.Length; i++)
		{
			judgeCounts[i] = 0;
		}

		if (noteCount != 0)
		{
			int[] array = judgeCounts;
			double num = noteCount;
			double num2 = 10000000.0 / num;
			double num3 = num2 + 1.0;
			double num4 = currentCombo;
			currentScoreFull = num3 * num4;
			currentCountFull = currentCombo;
			array[3] = currentCombo;
		}
		else
		{
			currentScoreFull = 0.0;
			currentCountFull = 0.0;
		}

		frIndicator.SetActive(value: true);
		pmIndicator.SetActive(value: true);
		maxIndicator.SetActive(Settings.EnableMaxIndicator.Value);
		double count = currentCountPartial + currentCountFull;
		double score = currentScorePartial + currentScoreFull;
		SetScore(score, count);
		offsetCalculator.Reset();
	}

	public List<JudgementResult> GetJudgementsThisFrame()
	{
		return resultReceivedThisFrame;
	}

	public void ClearJudgementsThisFrame()
	{
		resultReceivedThisFrame.Clear();
	}

	public PlayResult GetPlayResult()
	{
		PlayResult playResult = new PlayResult();
		DateTime utcNow = DateTime.UtcNow;
		playResult.DateTime = utcNow;
		int[] array = judgeCounts;
		playResult.LateMissCount = array[6];
		int[] array2 = judgeCounts;
		playResult.LateGoodCount = array2[5];
		int[] array3 = judgeCounts;
		playResult.LatePerfectCount = array3[4];
		int[] array4 = judgeCounts;
		playResult.MaxCount = array4[3];
		int[] array5 = judgeCounts;
		playResult.EarlyPerfectCount = array5[2];
		int[] array6 = judgeCounts;
		playResult.EarlyGoodCount = array6[1];
		int[] array7 = judgeCounts;
		playResult.EarlyMissCount = array7[0];
		int[] array8 = judgeCounts;
		playResult.MappedPerfectCount = array8[7];
		int[] array9 = judgeCounts;
		playResult.MappedGoodCount = array9[8];
		int[] array10 = judgeCounts;
		playResult.MappedMissCount = array10[9];
		playResult.MaxCombo = maxCombo;
		playResult.OffsetMean = offsetCalculator.Mean;
		playResult.OffsetStd = offsetCalculator.StandardDeviation;
		playResult.RetryCount = Values.RetryCount;
		playResult.GaugeValue = 100f;
		playResult.GaugeClearRequirement = 70f;
		playResult.GaugeMax = 100f;
		playResult.NoteCount = noteCount;
		return playResult;
	}

	private void SetScore(double score, double count)
	{
		double num2;
		if (noteCount != 0)
		{
			double num = noteCount;
			num2 = 10000000.0 / num;
		}
		else
		{
			num2 = 0.0;
		}

		double num3 = num2 + 1.0;
		double num4 = num3 * count;
		IntSetting scoreDisplayMode = Settings.ScoreDisplayMode;
		double num5 = score - num4;
		int length;
		switch (scoreDisplayMode.Value)
		{
		case 1:
		{
			int num15;
			int[] array = judgeCounts;
			int num16 = array[5] + array[1] + array[6] + array[0];
			if (num16 == 0)
			{
				string text = ((array[4] + array[2] == 0) ? "AP+" : "AP");
				num15 = array[3];
				predictedGradeText.text = text;
			}
			else
			{
				int num17;
				if (count == 0.0)
				{
					num17 = 0;
				}
				else
				{
					double num18 = score / count;
					double num19 = noteCount;
					double a = num19 * num18;
					double num = Math.Round(a);
					num17 = (int)num;
				}

				Grade[] array2 = cachedGradeOptions;
				Grade grade = (Grade)int.MaxValue;
				Grade grade2 = Grade.Unknown;
				for (int j = 0; j < array2.Length; j++)
				{
					Grade[] array3 = cachedGradeOptions;
					Grade grade3 = array3[j];
					int num20 = (int)(array3[j] + 1);
					if ((uint)num20 > 1u)
					{
						int num21 = Math.Abs((int)array3[j] - num17);
						int num22 = Math.Abs((int)grade - num17);
						if (num21 < num22)
						{
							grade = grade3;
							grade2 = grade3;
						}
					}
				}

				predictedGradeText.text = ClearResultUtility.GetText(grade2);
				num15 = num17 - (int)grade2;
			}

			if (num15 >= 1000000)
			{
				num15 = 999999;
			}
			else if (num15 < -999999)
			{
				num15 = -999999;
			}

			int num23 = -num15;
			if (num15 > 0)
			{
				num23 = num15;
			}

			scoreCharArray.SetNumberDigitsToArray(num23, out length);
			for (int k = scoreCharArray.Length - 7; k < scoreCharArray.Length - length; k++)
			{
				scoreCharArray[k] = '0';
			}

			for (int l = scoreCharArray.Length - length - 1; l < scoreCharArray.Length - 3; l++)
			{
				scoreCharArray[l - 1] = scoreCharArray[l];
			}

			scoreCharArray[scoreCharArray.Length - 4] = '\'';
			length = 8;
			scoreCharArray[scoreCharArray.Length - 8] = (char)(((num15 >> 31) & 2) + '+');
			break;
		}
		case 2:
		{
			double num24 = Math.Round(num5);
			int num25 = (int)Math.Abs(num24);
			if (num25 >= 100000000)
			{
				num25 = 99999999;
			}
			else if (num25 < -99999999)
			{
				num25 = -99999999;
			}

			scoreCharArray.SetNumberDigitsToArray(num25, out length);
			for (int m = scoreCharArray.Length - 8; m < scoreCharArray.Length - length; m++)
			{
				scoreCharArray[m] = '0';
			}

			length = 9;
			scoreCharArray[scoreCharArray.Length - 9] = '-';
			break;
		}
		case 3:
		{
			int num26 = noteCount + 10000000;
			double a2 = num26 + num5;
			double num27 = Math.Round(a2);
			int number = (int)num27;
			scoreCharArray.SetNumberDigitsToArray(number, out length);
			for (int n = scoreCharArray.Length - 8; n < scoreCharArray.Length - length; n++)
			{
				scoreCharArray[n] = '0';
			}

			if (length <= 8)
			{
				length = 8;
			}

			break;
		}
		default:
		{
			double num28 = Math.Round(score);
			int number2 = (int)num28;
			scoreCharArray.SetNumberDigitsToArray(number2, out length);
			for (int num29 = scoreCharArray.Length - 8; num29 < scoreCharArray.Length - length; num29++)
			{
				scoreCharArray[num29] = '0';
			}

			if (length <= 8)
			{
				length = 8;
			}

			break;
		}
		}

		int start = scoreCharArray.Length - length;
		scoreText.SetCharArray(scoreCharArray, start, length);
	}

	private void SetCombo(int combo)
	{
		int length;
		if (Mathf.Approximately(comboRedmix, 0f))
		{
			TMP_Text tMP_Text = comboText;
			Color comboColor = Services.Skin.ComboColor;
			tMP_Text.color = comboColor;
			TMP_Text tMP_Text2 = comboText;
			Color comboColor2 = Services.Skin.ComboColor;
			tMP_Text2.outlineColor = comboColor2;
			comboCharArray.SetNumberDigitsToArray(combo, out length);
			int start = comboCharArray.Length - length;
			comboText.SetCharArray(comboCharArray, start, length);
		}
		else
		{
			float r = comboLostColor.r;
			float g = comboLostColor.g;
			float b = comboLostColor.b;
			float a = comboRedmix;
			Color color = new Color
			{
				a = comboRedmix,
				r = r,
				g = g,
				b = b
			};
			comboText.color = color;
			Color32 outlineColor = new Color
			{
				r = r,
				g = g,
				b = b,
				a = a
			};
			comboText.outlineColor = outlineColor;
		}
	}

	private void Awake()
	{
		BoolSetting enableMaxIndicator = Settings.EnableMaxIndicator;
		enableMaxIndicator.OnValueChanged.AddListener(OnEnableMaxIndicatorSettings);
		IntSetting frPmIndicatorPosition = Settings.FrPmIndicatorPosition;
		frPmIndicatorPosition.OnValueChanged.AddListener(OnFrPmPositionSettings);

		bool allMax = true;
		int[] array = judgeCounts;
		for (int i = 0; i < array.Length; i++)
		{
			if (i != 3 && array[i] > 0)
			{
				allMax = false;
			}
		}

		maxIndicator.SetActive(Settings.EnableMaxIndicator.Value && allMax);
		indicatorsContainer.gameObject.SetActive(Settings.FrPmIndicatorPosition.Value != 2);
		cachedGradeOptions = (Grade[])Enum.GetValues(typeof(Grade));
	}

	private void OnDestroy()
	{
		BoolSetting enableMaxIndicator = Settings.EnableMaxIndicator;
		enableMaxIndicator.OnValueChanged.RemoveListener(OnEnableMaxIndicatorSettings);
		IntSetting frPmIndicatorPosition = Settings.FrPmIndicatorPosition;
		frPmIndicatorPosition.OnValueChanged.RemoveListener(OnFrPmPositionSettings);
	}

	private void OnEnableMaxIndicatorSettings(bool enable)
	{
		bool allMax = true;
		int[] array = judgeCounts;
		for (int i = 0; i < array.Length; i++)
		{
			if (i != 3 && array[i] > 0)
			{
				allMax = false;
			}
		}

		maxIndicator.SetActive(enable && allMax);
	}

	private void OnFrPmPositionSettings(int pos)
	{
		indicatorsContainer.gameObject.SetActive(pos != 2);
	}

	public ScoreService()
	{
		char[] array = new char[64];
		scoreCharArray = array;
		char[] array2 = new char[64];
		comboCharArray = array2;
		int[] array3 = new int[10];
		judgeCounts = array3;
		noteCount = 1;
		offsetCalculator = new StatisticCalculator();
		pendingScoreEvents = new UnorderedList<ScoreEvent>(20);
		resultReceivedThisFrame = new List<JudgementResult>(20);
	}
}
