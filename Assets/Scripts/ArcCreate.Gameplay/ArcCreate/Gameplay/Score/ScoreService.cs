using System;
using System.Collections.Generic;
using ArcCreate.Data;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Utility;
using ArcCreate.Utility.Extension;
using TMPro;
using UnityEngine;

namespace ArcCreate.Gameplay.Score
{
	/// <summary>Tracks combo, per-judgement tallies, delayed score accrual, and score/combo/indicator display for the current play session.</summary>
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
	
		/// <summary>Per-judgement tally indexed by the JudgementResult enum; index 3 (Max) holds the max count used for AP/FC indicators.</summary>
		private readonly int[] judgeCounts;
	
		private int currentCombo;
	
		private int maxCombo;
	
		private int noteCount;
	
		private double currentScoreFull;
	
		/// <summary>Portion of the score still animating in from pending score events, added to currentScoreFull for the displayed total.</summary>
		private double currentScorePartial;
	
		private double currentCountFull;
	
		private double currentCountPartial;
	
		private float comboRedmix;
	
		private readonly StatisticCalculator offsetCalculator;
	
		/// <summary>Judgements awaiting the ScoreModifyDelay window before their score is committed and animated into the display.</summary>
		private readonly UnorderedList<ScoreEvent> pendingScoreEvents;
	
		private readonly List<JudgementResult> resultReceivedThisFrame;
	
		private Grade[] cachedGradeOptions;
	
		public int CurrentScore
		{
			get
			{
				double unroundedScore = currentScorePartial + currentScoreFull;
				double roundedScore = Math.Round(unroundedScore);
				return (int)roundedScore;
			}
		}
	
		public int CurrentCombo => currentCombo;
	
		public int NoteCount => noteCount;
	
		private double CurrentScoreTotal => currentScorePartial + currentScoreFull;
	
		private double CurrentCountTotal => currentCountPartial + currentCountFull;
	
		public int GetJudgementCount(JudgementResult type)
		{
			int[] counts = judgeCounts;
			return counts[(int)type];
		}
	
		public void SetJudgementCount(JudgementResult type, int count)
		{
			int[] counts = judgeCounts;
			counts[(int)type] = count;
		}
	
		public void ProcessJudgement(JudgementResult result, Option<int> offset)
		{
			resultReceivedThisFrame.Add(result);
			int[] counts = judgeCounts;
			int newCount = counts[(int)result] + 1;
			counts[(int)result] = newCount;
	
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
	
			int previousMaxCombo = maxCombo;
			int newCombo = ++currentCombo;
			comboRedmix = 0f;
			if (newCombo <= previousMaxCombo)
			{
				newCombo = previousMaxCombo;
			}
	
			maxCombo = newCombo;
	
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
	
		/// <summary>Advances the combo-lost flash and migrates score events older than ScoreModifyDelay from partial to full score.</summary>
		public void UpdateScore(int currentTiming)
		{
			float previousRedmix = comboRedmix;
			float deltaTime = Time.deltaTime;
			float redmixDecay = deltaTime / Values.ComboLostFlashDuration;
			float newRedmix = previousRedmix - redmixDecay;
			int combo = currentCombo;
			if (!(newRedmix > 0f))
			{
				newRedmix = 0f;
			}
	
			comboRedmix = newRedmix;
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
					double newFullScore = scoreEvent.Score + currentScoreFull;
					double newFullCount = currentCountFull + 1.0;
					currentScoreFull = newFullScore;
					currentCountFull = newFullCount;
				}
				else
				{
					double progress = (double)(currentTiming - scoreEvent.Timing) / Values.ScoreModifyDelay;
					double clampedProgress = ((0.0 > progress) ? 0.0 : progress);
					double partialScore = scoreEvent.Score * clampedProgress;
					double newPartialCount = clampedProgress + currentCountPartial;
					double newPartialScore = partialScore + currentScorePartial;
					currentCountPartial = newPartialCount;
					currentScorePartial = newPartialScore;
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
				int[] counts = judgeCounts;
				double noteCountDouble = noteCount;
				double scorePerNote = 10000000.0 / noteCountDouble;
				double maxScorePerNote = scorePerNote + 1.0;
				double comboAsDouble = currentCombo;
				currentScoreFull = maxScorePerNote * comboAsDouble;
				currentCountFull = currentCombo;
				counts[3] = currentCombo;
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
			int[] lateMissCounts = judgeCounts;
			playResult.LateMissCount = lateMissCounts[6];
			int[] lateGoodCounts = judgeCounts;
			playResult.LateGoodCount = lateGoodCounts[5];
			int[] latePerfectCounts = judgeCounts;
			playResult.LatePerfectCount = latePerfectCounts[4];
			int[] maxCounts = judgeCounts;
			playResult.MaxCount = maxCounts[3];
			int[] earlyPerfectCounts = judgeCounts;
			playResult.EarlyPerfectCount = earlyPerfectCounts[2];
			int[] earlyGoodCounts = judgeCounts;
			playResult.EarlyGoodCount = earlyGoodCounts[1];
			int[] earlyMissCounts = judgeCounts;
			playResult.EarlyMissCount = earlyMissCounts[0];
			int[] mappedPerfectCounts = judgeCounts;
			playResult.MappedPerfectCount = mappedPerfectCounts[7];
			int[] mappedGoodCounts = judgeCounts;
			playResult.MappedGoodCount = mappedGoodCounts[8];
			int[] mappedMissCounts = judgeCounts;
			playResult.MappedMissCount = mappedMissCounts[9];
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
	
		/// <summary>Formats the score text for the configured score display mode, including predicted-grade delta and AP/AP+ labels.</summary>
		private void SetScore(double score, double count)
		{
			double scorePerNote;
			if (noteCount != 0)
			{
				double noteCountDouble = noteCount;
				scorePerNote = 10000000.0 / noteCountDouble;
			}
			else
			{
				scorePerNote = 0.0;
			}
	
			double maxScorePerNote = scorePerNote + 1.0;
			double baseScore = maxScorePerNote * count;
			IntSetting scoreDisplayMode = Settings.ScoreDisplayMode;
			double scoreOffset = score - baseScore;
			int length;
			switch (scoreDisplayMode.Value)
			{
			case 1:
			{
				int scoreDelta;
				int[] counts = judgeCounts;
				int goodOrMissCount = counts[5] + counts[1] + counts[6] + counts[0];
				if (goodOrMissCount == 0)
				{
					string apLabel = ((counts[4] + counts[2] == 0) ? "AP+" : "AP");
					scoreDelta = counts[3];
					predictedGradeText.text = apLabel;
				}
				else
				{
					int estimatedScore;
					if (count == 0.0)
					{
						estimatedScore = 0;
					}
					else
					{
						double averageScorePerNote = score / count;
						double noteCountDouble = noteCount;
						double scaledScore = noteCountDouble * averageScorePerNote;
						double roundedEstimate = Math.Round(scaledScore);
						estimatedScore = (int)roundedEstimate;
					}
	
					Grade[] grades = cachedGradeOptions;
					Grade grade = (Grade)int.MaxValue;
					Grade grade2 = Grade.Unknown;
					for (int j = 0; j < grades.Length; j++)
					{
						Grade[] gradeValues = cachedGradeOptions;
						Grade grade3 = gradeValues[j];
						int gradeLookup = (int)(gradeValues[j] + 1);
						if ((uint)gradeLookup > 1u)
						{
							int distanceToCandidate = Math.Abs((int)gradeValues[j] - estimatedScore);
							int distanceToBest = Math.Abs((int)grade - estimatedScore);
							if (distanceToCandidate < distanceToBest)
							{
								grade = grade3;
								grade2 = grade3;
							}
						}
					}
	
					predictedGradeText.text = ClearResultUtility.GetText(grade2);
					scoreDelta = estimatedScore - (int)grade2;
				}
	
				if (scoreDelta >= 1000000)
				{
					scoreDelta = 999999;
				}
				else if (scoreDelta < -999999)
				{
					scoreDelta = -999999;
				}
	
				int absoluteDelta = -scoreDelta;
				if (scoreDelta > 0)
				{
					absoluteDelta = scoreDelta;
				}
	
				scoreCharArray.SetNumberDigitsToArray(absoluteDelta, out length);
				for (int k = scoreCharArray.Length - 7; k < scoreCharArray.Length - length; k++)
				{
					scoreCharArray[k] = '0';
				}
	
				for (int srcIndex = scoreCharArray.Length - length - 1; srcIndex < scoreCharArray.Length - 3; srcIndex++)
				{
					scoreCharArray[srcIndex - 1] = scoreCharArray[srcIndex];
				}
	
				scoreCharArray[scoreCharArray.Length - 4] = '\'';
				length = 8;
				scoreCharArray[scoreCharArray.Length - 8] = (char)(((scoreDelta >> 31) & 2) + '+');
				break;
			}
			case 2:
			{
				double roundedOffset = Math.Round(scoreOffset);
				int absOffset = (int)Math.Abs(roundedOffset);
				if (absOffset >= 100000000)
				{
					absOffset = 99999999;
				}
				else if (absOffset < -99999999)
				{
					absOffset = -99999999;
				}
	
				scoreCharArray.SetNumberDigitsToArray(absOffset, out length);
				for (int padIndex = scoreCharArray.Length - 8; padIndex < scoreCharArray.Length - length; padIndex++)
				{
					scoreCharArray[padIndex] = '0';
				}
	
				length = 9;
				scoreCharArray[scoreCharArray.Length - 9] = '-';
				break;
			}
			case 3:
			{
				int baseDisplayScore = noteCount + 10000000;
				double displayScoreValue = baseDisplayScore + scoreOffset;
				double roundedDisplayScore = Math.Round(displayScoreValue);
				int number = (int)roundedDisplayScore;
				scoreCharArray.SetNumberDigitsToArray(number, out length);
				for (int padIndex = scoreCharArray.Length - 8; padIndex < scoreCharArray.Length - length; padIndex++)
				{
					scoreCharArray[padIndex] = '0';
				}
	
				if (length <= 8)
				{
					length = 8;
				}
	
				break;
			}
			default:
			{
				double roundedScore = Math.Round(score);
				int number2 = (int)roundedScore;
				scoreCharArray.SetNumberDigitsToArray(number2, out length);
				for (int padIndex = scoreCharArray.Length - 8; padIndex < scoreCharArray.Length - length; padIndex++)
				{
					scoreCharArray[padIndex] = '0';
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
			int[] counts = judgeCounts;
			for (int i = 0; i < counts.Length; i++)
			{
				if (i != 3 && counts[i] > 0)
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
			int[] counts = judgeCounts;
			for (int i = 0; i < counts.Length; i++)
			{
				if (i != 3 && counts[i] > 0)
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
			char[] scoreBuffer = new char[64];
			scoreCharArray = scoreBuffer;
			char[] comboBuffer = new char[64];
			comboCharArray = comboBuffer;
			int[] judgeCountBuffer = new int[10];
			judgeCounts = judgeCountBuffer;
			noteCount = 1;
			offsetCalculator = new StatisticCalculator();
			pendingScoreEvents = new UnorderedList<ScoreEvent>(20);
			resultReceivedThisFrame = new List<JudgementResult>(20);
		}
	}
	
}