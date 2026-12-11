using System;
using System.Collections.Generic;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Utility;
using ArcCreate.Utility.Extension;
using UnityEngine;

namespace ArcCreate.Compose.Grid;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
public class TimingGrid : MonoBehaviour
{
	[SerializeField]
	private GameplayData gameplayData;

	[SerializeField]
	private GameObject beatlinePrefab;

	[SerializeField]
	private Transform beatlineParent;

	[SerializeField]
	private List<BeatlineColorSetting> beatlineColorSettings;

	[SerializeField]
	private Color beatlineFallbackColor;

	[SerializeField]
	private Color beatlineBarColor;

	private BeatlineDisplay beatlineDisplay;

	private TimingGroup tg;

	private readonly List<Beatline> beatlineList = new List<Beatline>();

	public int MoveTimingBackward(int sourceTiming)
	{
		int index = beatlineList.BisectLeft(sourceTiming, (Beatline b) => b.Timing) - 1;
		if (index >= 0 && index < beatlineList.Count)
		{
			return beatlineList[index].Timing;
		}
		return sourceTiming;
	}

	public int MoveTimingForward(int sourceTiming)
	{
		int index = beatlineList.BisectRight(sourceTiming, (Beatline b) => b.Timing);
		if (index >= 0 && index < beatlineList.Count)
		{
			return beatlineList[index].Timing;
		}
		return sourceTiming;
	}

	public int MoveTimingBackwardByBeat(int sourceTiming)
	{
		int index = beatlineList.BisectLeft(sourceTiming, (Beatline b) => b.Timing) - 1;
		if (index >= 0 && index < beatlineList.Count)
		{
			Color color = default(Color);
			foreach (BeatlineColorSetting setting in beatlineColorSettings)
			{
				if (setting.Density == 1f)
				{
					color = setting.Color;
				}
			}
			while (index > 0 && beatlineList[index].Color != color)
			{
				index--;
			}
			if (beatlineList[index].Color == color)
			{
				return beatlineList[index].Timing;
			}
		}
		return sourceTiming;
	}

	public int MoveTimingForwardByBeat(int sourceTiming)
	{
		int index = beatlineList.BisectRight(sourceTiming, (Beatline b) => b.Timing);
		if (index >= 0 && index < beatlineList.Count)
		{
			Color color = default(Color);
			foreach (BeatlineColorSetting setting in beatlineColorSettings)
			{
				if (setting.Density == 1f)
				{
					color = setting.Color;
				}
			}
			while (index > 0 && beatlineList[index].Color != color)
			{
				index++;
			}
			if (beatlineList[index].Color == color)
			{
				return beatlineList[index].Timing;
			}
		}
		return sourceTiming;
	}

	public int SnapToTimingGrid(int sourceTiming)
	{
		int bisectLeft = beatlineList.BisectLeft(sourceTiming, (Beatline b) => b.Timing);
		int bisectRight = beatlineList.BisectRight(sourceTiming, (Beatline b) => b.Timing);
		int previousIndex = Mathf.Clamp(bisectLeft - 1, 0, beatlineList.Count);
		int leftIndex = Mathf.Clamp(bisectLeft, 0, beatlineList.Count);
		int rightIndex = Mathf.Clamp(bisectRight, 0, beatlineList.Count);
		int previousTiming = beatlineList[previousIndex].Timing;
		int leftTiming = beatlineList[leftIndex].Timing;
		int rightTiming = beatlineList[rightIndex].Timing;
		int previousDistance = Math.Abs(sourceTiming - previousTiming);
		int leftDistance = Math.Abs(sourceTiming - leftTiming);
		int rightDistance = Math.Abs(sourceTiming - rightTiming);
		if (previousDistance <= leftDistance)
		{
			if (previousDistance <= rightDistance)
			{
				return previousTiming;
			}
			if (leftDistance > previousDistance)
			{
				return rightTiming;
			}
		}
		if (leftDistance > rightDistance)
		{
			leftTiming = rightTiming;
		}
		return leftTiming;
	}

	public void SetGridEnabled(bool value)
	{
		gameObject.SetActive(value);
	}

	public void LoadGridSettings(int laneFrom, int laneTo)
	{
		int minLane = Mathf.Min(laneFrom, laneTo);
		int maxLane = Mathf.Max(laneFrom, laneTo);
		float leftEdge = ArcFormula.LaneToWorldX(minLane) + 2.125f;
		float rightEdge = ArcFormula.LaneToWorldX(maxLane) - 2.125f;
		float laneFromX = Mathf.Min(leftEdge, rightEdge);
		float laneToX = Mathf.Max(leftEdge, rightEdge);
		Values.LaneFromX = laneFromX;
		Values.LaneToX = laneToX;
		beatlineParent.localPosition = new Vector3((laneFromX + laneToX) * 0.5f, 0f, 0f);
		beatlineParent.localScale = new Vector3(Mathf.Abs(laneToX - laneFromX) / 17f, 1f, 1f);
	}

	public void Setup()
	{
		Pool<BeatlineBehaviour> beatlinePool = Pools.New<BeatlineBehaviour>("EditorBeatlinePool", beatlinePrefab, beatlineParent, 30);
		EditorBeatlineGenerator generator = new EditorBeatlineGenerator(beatlineColorSettings, beatlineFallbackColor, beatlineBarColor);
		beatlineDisplay = new BeatlineDisplay(generator, beatlinePool);
		Values.EditingTimingGroup.OnValueChange += OnEditingTimingGroupChanged;
		Values.BeatlineDensity.OnValueChange += OnBeatlineDensityChanged;
		gameplayData.OnChartFileLoad += OnChartChange;
		gameplayData.AudioClip.OnValueChange += OnAudioChange;
		gameplayData.OnChartTimingEdit += OnChartChange;
		gameplayData.OnGameplayUpdate += UpdateBeatlines;
	}

	public (float, float, float, float) GetBounds()
	{
		return (Values.LaneFromX, -100f, Values.LaneToX, 53.5f);
	}

	private void OnDestroy()
	{
		Pools.Destroy<BeatlineBehaviour>("EditorBeatlinePool");
		Values.EditingTimingGroup.OnValueChange -= OnEditingTimingGroupChanged;
		gameplayData.OnChartFileLoad -= OnChartChange;
		gameplayData.AudioClip.OnValueChange += OnAudioChange;
		gameplayData.OnChartTimingEdit -= OnChartChange;
		gameplayData.OnGameplayUpdate -= UpdateBeatlines;
	}

	private void UpdateBeatlines(int currentTiming)
	{
		if (tg != null)
		{
			beatlineDisplay.UpdateBeatlines(tg.GetFloorPosition(currentTiming));
		}
	}

	private void OnAudioChange(AudioClip obj)
	{
		LoadBeatline(Values.EditingTimingGroup.Value, gameplayData.AudioClip.Value);
		tg = Services.Gameplay.Chart.GetTimingGroup(Values.EditingTimingGroup.Value);
	}

	private void OnChartChange()
	{
		LoadBeatline(Values.EditingTimingGroup.Value, gameplayData.AudioClip.Value);
		tg = Services.Gameplay.Chart.GetTimingGroup(Values.EditingTimingGroup.Value);
	}

	private void OnEditingTimingGroupChanged(int tgNum)
	{
		if (Services.Gameplay != null && Services.Gameplay.IsLoaded)
		{
			LoadBeatline(tgNum, gameplayData.AudioClip.Value);
			tg = Services.Gameplay.Chart.GetTimingGroup(tgNum);
		}
	}

	private void OnBeatlineDensityChanged(float density)
	{
		if (Services.Gameplay != null && Services.Gameplay.IsLoaded)
		{
			LoadBeatline(Values.EditingTimingGroup.Value, gameplayData.AudioClip.Value);
			tg = Services.Gameplay.Chart.GetTimingGroup(Values.EditingTimingGroup.Value);
		}
	}

	private void LoadBeatline(int tg, AudioClip clip)
	{
		int audioLength;
		if (clip != null)
		{
			audioLength = (int)Math.Round(clip.length * 1000f);
		}
		else
		{
			audioLength = 0;
		}
		List<Beatline> beatlines = beatlineDisplay.LoadFromTimingGroup(tg, audioLength);
		beatlineList.Clear();
		foreach (Beatline beatline in beatlines)
		{
			beatlineList.Add(beatline);
		}
		beatlineList.Sort((Beatline a, Beatline b) => a.Timing.CompareTo(b.Timing));
	}
}
