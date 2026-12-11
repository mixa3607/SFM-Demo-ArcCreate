using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Owns the chart's timing groups, aggregates camera and scenecontrol events from their services, and drives the shared beatline display.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class ChartService : MonoBehaviour, IChartService, IChartControl
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private GameObject beatlinePrefab;
	
		[SerializeField]
		private Transform beatlineParent;
	
		[SerializeField]
		private Color beatlineColor;
	
		/// <summary>Maximum number of pooled beatline behaviours created for the beatline display.</summary>
		[SerializeField]
		private int beatlineCapacity;
	
		private readonly List<TimingGroup> timingGroups = new List<TimingGroup>();
	
		private BeatlineDisplay beatlineDisplay;
	
		public bool IsLoaded { get; private set; }
	
		public bool EnableArcRebuildSegment
		{
			get
			{
				return Values.EnableArcRebuildSegment;
			}
			set
			{
				Values.EnableArcRebuildSegment = value;
			}
		}
	
		public int NoteCount => Services.Score.NoteCount;
	
		public List<TimingGroup> TimingGroups => timingGroups;
	
		public void ReloadSkin()
		{
			for (int i = 0; i < timingGroups.Count; i++)
			{
				timingGroups[i].ReloadSkin();
			}
		}
	
		/// <summary>Rewinds every timing group's judgement to the current audio chart timing, then recomputes score, judgement, scenecontrol, camera, and hitsound state.</summary>
		public void ResetJudge()
		{
			int chartTiming = Services.Audio.ChartTiming;
			bool isKeyboardOrController = Settings.InputMode.Value == 0 || Settings.InputMode.Value == 1;
			int hitCount = 0;
			int totalCombo = 0;
			for (int i = 0; i < timingGroups.Count; i++)
			{
				TimingGroup timingGroup = timingGroups[i];
				timingGroup.ResetJudgeTo(chartTiming);
				if (isKeyboardOrController)
				{
					hitCount += timingGroup.ComboAt(Services.Audio.ChartTiming);
				}
				totalCombo += timingGroup.TotalCombo();
			}
			Services.Score.ResetScoreTo(hitCount, totalCombo);
			Services.Judgement.ResetJudge();
			Services.Scenecontrol.UpdateScenecontrol(chartTiming);
			Services.Camera.UpdateCamera(chartTiming);
			Services.Hitsound.ResetHitsoundHistory();
		}
	
		public IEnumerable<T> FindByTiming<T>(int from, int to) where T : ArcEvent
		{
			if (typeof(T) == typeof(ScenecontrolEvent))
			{
				foreach (ScenecontrolEvent scenecontrol in Services.Scenecontrol.FindByTiming(from, to))
				{
					yield return (T)(object)scenecontrol;
				}
			}
			if (typeof(T) == typeof(CameraEvent))
			{
				foreach (CameraEvent cameraEvent in Services.Camera.FindByTiming(from, to))
				{
					yield return (T)(object)cameraEvent;
				}
			}
			for (int i = 0; i < timingGroups.Count; i++)
			{
				foreach (T arcEvent in timingGroups[i].FindByTiming<T>(from, to))
				{
					yield return arcEvent;
				}
			}
		}
	
		public IEnumerable<T> FindByEndTiming<T>(int from, int to) where T : LongNote
		{
			for (int i = 0; i < timingGroups.Count; i++)
			{
				foreach (T arcEvent in timingGroups[i].FindByEndTiming<T>(from, to))
				{
					yield return arcEvent;
				}
			}
		}
	
		public IEnumerable<T> FindEventsWithinRange<T>(int from, int to, bool overlapCompletely = true) where T : ArcEvent
		{
			if (typeof(T) == typeof(ScenecontrolEvent))
			{
				foreach (ScenecontrolEvent scenecontrol in Services.Scenecontrol.FindWithinRange(from, to))
				{
					yield return (T)(object)scenecontrol;
				}
			}
			if (typeof(T) == typeof(CameraEvent))
			{
				foreach (CameraEvent cameraEvent in Services.Camera.FindWithinRange(from, to, overlapCompletely))
				{
					yield return (T)(object)cameraEvent;
				}
			}
			for (int i = 0; i < timingGroups.Count; i++)
			{
				foreach (T arcEvent in timingGroups[i].FindEventsWithinRange<T>(from, to, overlapCompletely))
				{
					yield return arcEvent;
				}
			}
		}
	
		public IEnumerable<T> GetAll<T>() where T : ArcEvent
		{
			if (typeof(T) == typeof(ScenecontrolEvent))
			{
				foreach (ScenecontrolEvent scenecontrol in Services.Scenecontrol.Events)
				{
					yield return (T)(object)scenecontrol;
				}
			}
			if (typeof(T) == typeof(CameraEvent))
			{
				foreach (CameraEvent cameraEvent in Services.Camera.Events)
				{
					yield return (T)(object)cameraEvent;
				}
			}
			for (int i = 0; i < timingGroups.Count; i++)
			{
				foreach (T arcEvent in timingGroups[i].GetEventType<T>())
				{
					yield return arcEvent;
				}
			}
		}
	
		public IEnumerable<Note> GetRenderingNotes()
		{
			for (int i = 0; i < timingGroups.Count; i++)
			{
				TimingGroup timingGroup = timingGroups[i];
				if (timingGroup.GroupProperties.Visible && timingGroup.IsVisible)
				{
					foreach (Note note in timingGroup.GetRenderingNotes())
					{
						yield return note;
					}
				}
			}
		}
	
		public void Clear()
		{
			for (int i = 0; i < timingGroups.Count; i++)
			{
				timingGroups[i].Clear();
			}
			timingGroups.Clear();
			Services.Camera.Clear();
			Services.Scenecontrol.Clear();
		}
	
		public void LoadChart(ChartReader reader)
		{
			LoadChart(new ArcChart(reader));
			IsLoaded = true;
			Services.Audio.AudioTiming = 0;
		}
	
		public void LoadChart(ArcChart chart)
		{
			Clear();
			foreach (ChartTimingGroup tg in chart.TimingGroups)
			{
				TimingGroup timingGroup = new TimingGroup(timingGroups.Count);
				timingGroups.Add(timingGroup);
				timingGroup.Load(tg);
			}
			Services.Camera.Load(chart.Cameras);
			Services.Scenecontrol.Load(chart.SceneControls);
			gameplayData.AudioOffset.Value = chart.AudioOffset;
			gameplayData.TimingPointDensityFactor.Value = chart.TimingPointDensity;
			ResetJudge();
		}
	
		public void ReloadBeatline(int audioLength)
		{
			beatlineDisplay.LoadFromTimingGroup(0, audioLength);
		}
	
		public void ReloadBeatline()
		{
			int audioLength = 0;
			AudioClip clip = gameplayData.AudioClip.Value;
			if (clip != null)
			{
				audioLength = (int)Math.Round((double)(clip.length * 1000f));
			}
			beatlineDisplay.LoadFromTimingGroup(0, audioLength);
		}
	
		public void AddEvents(IEnumerable<ArcEvent> events)
		{
			foreach (ArcEvent ev in events)
			{
				if (ev.TimingGroup >= timingGroups.Count)
				{
					GetTimingGroup(ev.TimingGroup);
				}
			}
	
			IEnumerable<CameraEvent> cameras = events.Where(arcEvent => arcEvent is CameraEvent).Cast<CameraEvent>();
			IEnumerable<ScenecontrolEvent> scenecontrols = events.Where(arcEvent => arcEvent is ScenecontrolEvent).Cast<ScenecontrolEvent>();
			if (cameras.Any())
			{
				Services.Camera.Add(cameras);
				gameplayData.NotifyChartCameraEdit();
			}
			if (scenecontrols.Any())
			{
				Services.Scenecontrol.Add(scenecontrols);
				gameplayData.NotifyChartScenecontrolEdit();
			}
	
			for (int i = 0; i < timingGroups.Count; i++)
			{
				TimingGroup tg = timingGroups[i];
				tg.AddEvents(events.Where(arcEvent => arcEvent.TimingGroup == tg.GroupNumber));
			}
	
			if (events.Any(arcEvent => arcEvent is TimingEvent))
			{
				gameplayData.NotifyChartTimingEdit();
			}
			gameplayData.NotifyChartEdit();
		}
	
		public void RemoveEvents(IEnumerable<ArcEvent> events)
		{
			IEnumerable<CameraEvent> cameras = events.Where(arcEvent => arcEvent is CameraEvent).Cast<CameraEvent>();
			IEnumerable<ScenecontrolEvent> scenecontrols = events.Where(arcEvent => arcEvent is ScenecontrolEvent).Cast<ScenecontrolEvent>();
			if (cameras.Any())
			{
				Services.Camera.Remove(cameras);
				gameplayData.NotifyChartCameraEdit();
			}
			if (scenecontrols.Any())
			{
				Services.Scenecontrol.Remove(scenecontrols);
				gameplayData.NotifyChartScenecontrolEdit();
			}
	
			for (int i = 0; i < timingGroups.Count; i++)
			{
				TimingGroup tg = timingGroups[i];
				tg.RemoveEvents(events.Where(arcEvent => arcEvent.TimingGroup == tg.GroupNumber));
			}
	
			if (events.Any(arcEvent => arcEvent is TimingEvent))
			{
				gameplayData.NotifyChartTimingEdit();
			}
			gameplayData.NotifyChartEdit();
		}
	
		public void UpdateEvents(IEnumerable<ArcEvent> events)
		{
			IEnumerable<CameraEvent> cameras = events.Where(arcEvent => arcEvent is CameraEvent).Cast<CameraEvent>();
			IEnumerable<ScenecontrolEvent> scenecontrols = events.Where(arcEvent => arcEvent is ScenecontrolEvent).Cast<ScenecontrolEvent>();
			if (cameras.Any())
			{
				Services.Camera.Change(cameras);
				gameplayData.NotifyChartCameraEdit();
			}
			if (scenecontrols.Any())
			{
				Services.Scenecontrol.Change(scenecontrols);
				gameplayData.NotifyChartScenecontrolEdit();
			}
	
			List<ArcEvent> timingGroupChangedEvents = events.Where(arcEvent => arcEvent.TimingGroupChanged).ToList();
			if (timingGroupChangedEvents.Count > 0)
			{
				timingGroupChangedEvents.Sort((ArcEvent left, ArcEvent right) => (left.TimingGroupChangedFrom == right.TimingGroupChangedFrom) ? left.TimingGroup.CompareTo(right.TimingGroup) : left.TimingGroupChangedFrom.CompareTo(right.TimingGroupChangedFrom));
				int currentFrom = timingGroupChangedEvents[0].TimingGroupChangedFrom;
				int currentTo = timingGroupChangedEvents[0].TimingGroup;
				List<ArcEvent> batch = new List<ArcEvent>();
				for (int i = 0; i < timingGroupChangedEvents.Count; i++)
				{
					ArcEvent ev = timingGroupChangedEvents[i];
					ArcEvent pendingEvent;
					if (currentFrom == ev.TimingGroupChangedFrom && currentTo == ev.TimingGroup)
					{
						pendingEvent = ev;
					}
					else
					{
						GetTimingGroup(currentFrom).RemoveEvents(batch);
						TimingGroup destination = GetTimingGroup(currentTo);
						foreach (ArcEvent batched in batch)
						{
							batched.TimingGroup = destination.GroupNumber;
						}
						destination.AddEvents(batch);
						currentFrom = ev.TimingGroupChangedFrom;
						currentTo = ev.TimingGroup;
						batch.Clear();
						pendingEvent = ev;
					}
					batch.Add(pendingEvent);
					ev.ResetTimingGroupChangedFrom();
				}
				GetTimingGroup(currentFrom).RemoveEvents(batch);
				TimingGroup finalDestination = GetTimingGroup(currentTo);
				foreach (ArcEvent batched in batch)
				{
					batched.TimingGroup = finalDestination.GroupNumber;
					batched.ResetTimingGroupChangedFrom();
				}
				finalDestination.AddEvents(batch);
			}
	
			List<ArcEvent> unchangedEvents = events.Where(arcEvent => !arcEvent.TimingGroupChanged).ToList();
			for (int i = 0; i < timingGroups.Count; i++)
			{
				TimingGroup tg = timingGroups[i];
				tg.UpdateEvents(unchangedEvents.Where(arcEvent => arcEvent.TimingGroup == tg.GroupNumber));
			}
	
			if (events.Any(arcEvent => arcEvent is TimingEvent))
			{
				gameplayData.NotifyChartTimingEdit();
			}
			gameplayData.NotifyChartEdit();
		}
	
		/// <summary>Returns the timing group at the given index, lazily appending empty groups and inheriting the first group's file name until the index exists.</summary>
		public TimingGroup GetTimingGroup(int tg)
		{
			if (tg < 0)
			{
				tg = 0;
			}
			else if (tg < timingGroups.Count)
			{
				return timingGroups[tg];
			}
	
			TimingGroup timingGroup = new TimingGroup(timingGroups.Count);
			timingGroup.Load();
			timingGroups.Add(timingGroup);
			if (string.IsNullOrEmpty(timingGroup.GroupProperties.FileName))
			{
				timingGroup.GroupProperties.FileName = timingGroups[0].GroupProperties.FileName;
			}
			return timingGroup;
		}
	
		public void RemoveTimingGroup(TimingGroup group)
		{
			Services.Camera.RemoveTimingGroup(group);
			Services.Scenecontrol.RemoveTimingGroup(group);
			for (int i = 0; i < timingGroups.Count; i++)
			{
				if (timingGroups[i] != group)
				{
					continue;
				}
				timingGroups.Remove(group);
				for (int j = i; j < timingGroups.Count; j++)
				{
					timingGroups[j].SetGroupNumber(j);
				}
				gameplayData.NotifyChartEdit();
				return;
			}
		}
	
		public void InsertTimingGroup(TimingGroup group)
		{
			Services.Camera.InsertTimingGroup(group);
			Services.Scenecontrol.InsertTimingGroup(group);
			if (string.IsNullOrEmpty(group.GroupProperties.FileName))
			{
				group.GroupProperties.FileName = timingGroups[0].GroupProperties.FileName;
			}
			if (group.GroupNumber < 1)
			{
				group.SetGroupNumber(1);
			}
			if (group.GroupNumber > timingGroups.Count)
			{
				group.SetGroupNumber(timingGroups.Count);
			}
			timingGroups.Insert(group.GroupNumber, group);
			for (int i = group.GroupNumber + 1; i < timingGroups.Count; i++)
			{
				timingGroups[i].SetGroupNumber(i);
			}
			gameplayData.NotifyChartEdit();
		}
	
		public void UpdateChartJudgement(int currentTiming)
		{
			for (int i = 0; i < timingGroups.Count; i++)
			{
				timingGroups[i].UpdateGroupJudgement(currentTiming);
			}
		}
	
		public void UpdateChartRender(int currentTiming)
		{
			for (int i = 0; i < timingGroups.Count; i++)
			{
				TimingGroup timingGroup = timingGroups[i];
				timingGroup.UpdateGroupRender(currentTiming);
				if (i == 0)
				{
					beatlineDisplay.UpdateBeatlines(timingGroup.GetFloorPosition(currentTiming));
				}
			}
		}
	
		public void NotifyEdit()
		{
			gameplayData.NotifyChartEdit();
		}
	
		private void Awake()
		{
			Pool<BeatlineBehaviour> beatlinePool = Pools.New<BeatlineBehaviour>("beatline", beatlinePrefab, beatlineParent, beatlineCapacity);
			Settings.GlobalAudioOffset.OnValueChanged.AddListener(OnGlobalOffsetChange);
			gameplayData.BaseBpm.OnValueChange += OnBaseBpm;
			gameplayData.TimingPointDensityFactor.OnValueChange += OnTimingPointDensityFactor;
			gameplayData.AudioOffset.OnValueChange += OnChartAudioOffset;
			gameplayData.AudioClip.OnValueChange += OnAudioClipChange;
			beatlineDisplay = new BeatlineDisplay(new GameplayBeatlineGenerator(beatlineColor), beatlinePool);
		}
	
		private void OnDestroy()
		{
			Pools.Destroy<BeatlineBehaviour>("beatline");
			Settings.GlobalAudioOffset.OnValueChanged.RemoveListener(OnGlobalOffsetChange);
			gameplayData.BaseBpm.OnValueChange -= OnBaseBpm;
			gameplayData.TimingPointDensityFactor.OnValueChange -= OnTimingPointDensityFactor;
			gameplayData.AudioOffset.OnValueChange -= OnChartAudioOffset;
			gameplayData.AudioClip.OnValueChange -= OnAudioClipChange;
		}
	
		private void OnAudioClipChange(AudioClip clip)
		{
			int audioLength = (int)Math.Round((double)(clip.length * 1000f));
			beatlineDisplay.LoadFromTimingGroup(0, audioLength);
		}
	
		private void OnTimingPointDensityFactor(float value)
		{
			Values.TimingPointDensity = value;
			ResetJudge();
		}
	
		private void OnBaseBpm(float value)
		{
			Values.BaseBpm = value;
			ResetJudge();
		}
	
		private void OnChartAudioOffset(int value)
		{
			Values.ChartAudioOffset = value;
			ResetJudge();
		}
	
		private void OnGlobalOffsetChange(int offset)
		{
			ResetJudge();
		}
	}
	
}