using System;
using System.Collections.Generic;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Timeline
{
	/// <summary>Drives the timeline timestamp UI: creates, deletes and sorts markers persisted per chart in editor settings, and jumps audio playback between them.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class TimestampDisplay : MonoBehaviour
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private GameObject timestampPrefab;
	
		[SerializeField]
		private RectTransform timestampParent;
	
		[SerializeField]
		private Button showTimestampButton;
	
		[SerializeField]
		private Button hideTimestampButton;
	
		[SerializeField]
		private GameObject timestampDetail;
	
		[SerializeField]
		private Button newTimestamp;
	
		[SerializeField]
		private Button deleteTimestamp;
	
		[SerializeField]
		private Button jumpToNext;
	
		[SerializeField]
		private Button jumpToPrevious;
	
		[SerializeField]
		private CanvasGroup canvasGroup;
	
		/// <summary>Number of reusable TimestampMarker instances allocated in the marker pool.</summary>
		[SerializeField]
		private int timestampCapacity;
	
		private Pool<TimestampMarker> pool;
	
		public void JumpToNext()
		{
			if (!TryGetTimestampList(out List<Timestamp> timestamps) || timestamps.Count <= 0)
			{
				return;
			}
			int audioTiming = Services.Gameplay.Audio.AudioTiming;
			for (int i = 0; i < timestamps.Count - 1; i++)
			{
				Timestamp current = timestamps[i];
				Timestamp next = timestamps[i + 1];
				if (current.Timing <= audioTiming && audioTiming < next.Timing)
				{
					Services.Gameplay.Audio.AudioTiming = next.Timing;
					return;
				}
			}
			Services.Gameplay.Audio.AudioTiming = timestamps[0].Timing;
		}
	
		/// <summary>Moves audio to the previous marker, using a 1000ms look-ahead offset while playing so the currently audible marker is still selected.</summary>
		public void JumpToPrevious()
		{
			if (!TryGetTimestampList(out List<Timestamp> timestamps) || timestamps.Count <= 0)
			{
				return;
			}
			int audioTiming = Services.Gameplay.Audio.AudioTiming;
			int offset = (Services.Gameplay.Audio.IsPlaying ? 1000 : 0);
			for (int i = 0; i < timestamps.Count - 1; i++)
			{
				Timestamp current = timestamps[i];
				Timestamp next = timestamps[i + 1];
				if (current.Timing < audioTiming + offset && audioTiming <= next.Timing + offset)
				{
					Services.Gameplay.Audio.AudioTiming = current.Timing;
					return;
				}
			}
			Services.Gameplay.Audio.AudioTiming = timestamps[timestamps.Count - 1].Timing;
		}
	
		public void AddTimestamp()
		{
			ProjectSettings currentProject = Services.Project.CurrentProject;
			ChartSettings currentChart = Services.Project.CurrentChart;
			if (currentProject == null || currentChart == null)
			{
				return;
			}
			if (currentProject.EditorSettings == null)
			{
				currentProject.EditorSettings = new EditorProjectSettings();
			}
			if (currentProject.EditorSettings.Timestamps == null)
			{
				currentProject.EditorSettings.Timestamps = new Dictionary<string, List<Timestamp>>();
			}
			if (!currentProject.EditorSettings.Timestamps.TryGetValue(currentChart.ChartPath, out List<Timestamp> timestamps))
			{
				timestamps = new List<Timestamp>();
				currentProject.EditorSettings.Timestamps.Add(currentChart.ChartPath, timestamps);
			}
			Timestamp timestamp = new Timestamp
			{
				Timing = Services.Gameplay.Audio.AudioTiming,
				Message = I18n.S("Compose.UI.Timeline.Timestamp.DefaultMessage", timestamps.Count)
			};
			timestamps.Add(timestamp);
			timestamps.Sort((Timestamp left, Timestamp right) => left.Timing.CompareTo(right.Timing));
			pool.Get().SetContent(timestamp);
		}
	
		public void DeleteTimestamp()
		{
			if (!TryGetTimestampList(out List<Timestamp> timestamps))
			{
				return;
			}
			foreach (TimestampMarker marker in pool.CurrentlyOccupied)
			{
				if (marker.IsFocused)
				{
					timestamps.Remove(marker.Timestamp);
					Rebuild();
					return;
				}
			}
			int audioTiming = Services.Gameplay.Audio.AudioTiming;
			Timestamp closest = null;
			int minDistance = int.MaxValue;
			foreach (Timestamp timestamp in timestamps)
			{
				int distance = Math.Abs(timestamp.Timing - audioTiming);
				if (distance < minDistance)
				{
					closest = timestamp;
					minDistance = distance;
				}
			}
			if (closest != null)
			{
				timestamps.Remove(closest);
				Rebuild();
			}
		}
	
		private void Rebuild()
		{
			pool.ReturnAll();
			if (!TryGetTimestampList(out List<Timestamp> timestamps))
			{
				return;
			}
			timestamps.Sort((Timestamp left, Timestamp right) => left.Timing.CompareTo(right.Timing));
			foreach (Timestamp timestamp in timestamps)
			{
				pool.Get().SetContent(timestamp);
			}
		}
	
		private bool TryGetTimestampList(out List<Timestamp> timestamps)
		{
			timestamps = null;
			ProjectSettings currentProject = Services.Project.CurrentProject;
			ChartSettings currentChart = Services.Project.CurrentChart;
			if (currentProject.EditorSettings != null && currentProject.EditorSettings.Timestamps != null)
			{
				return currentProject.EditorSettings.Timestamps.TryGetValue(currentChart.ChartPath, out timestamps);
			}
			return false;
		}
	
		private void Clear()
		{
			pool.ReturnAll();
		}
	
		private void Awake()
		{
			pool = Pools.New<TimestampMarker>("TimestampPool", timestampPrefab, timestampParent, timestampCapacity);
			gameplayData.OnChartFileLoad += OnChartChange;
			jumpToNext.onClick.AddListener(JumpToNext);
			jumpToPrevious.onClick.AddListener(JumpToPrevious);
			newTimestamp.onClick.AddListener(AddTimestamp);
			deleteTimestamp.onClick.AddListener(DeleteTimestamp);
			showTimestampButton.onClick.AddListener(ShowTimestampDetails);
			hideTimestampButton.onClick.AddListener(HideTimestampDetails);
			Values.LockTimestampEditing = true;
			timestampDetail.SetActive(value: false);
			showTimestampButton.gameObject.SetActive(value: true);
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
	
		private void OnDestroy()
		{
			gameplayData.OnChartFileLoad -= OnChartChange;
			jumpToNext.onClick.RemoveListener(JumpToNext);
			jumpToPrevious.onClick.RemoveListener(JumpToPrevious);
			newTimestamp.onClick.RemoveListener(AddTimestamp);
			deleteTimestamp.onClick.RemoveListener(DeleteTimestamp);
			showTimestampButton.onClick.RemoveListener(ShowTimestampDetails);
			hideTimestampButton.onClick.RemoveListener(HideTimestampDetails);
		}
	
		private void ShowTimestampDetails()
		{
			Values.LockTimestampEditing = false;
			timestampDetail.SetActive(value: true);
			showTimestampButton.gameObject.SetActive(value: false);
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
		}
	
		private void HideTimestampDetails()
		{
			Values.LockTimestampEditing = true;
			timestampDetail.SetActive(value: false);
			showTimestampButton.gameObject.SetActive(value: true);
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}
	
		private void OnChartChange()
		{
			Rebuild();
		}
	}
	
}