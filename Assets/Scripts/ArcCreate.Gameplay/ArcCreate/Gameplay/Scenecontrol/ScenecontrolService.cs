using System;
using System.Collections.Generic;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Extension;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Owns the chart's scenecontrol events and referenced scene controllers, driving scene, post-processing, and glow updates as playback advances.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class ScenecontrolService : MonoBehaviour, IScenecontrolService, IScenecontrolControl
	{
		[Serializable]
		private struct FontEntry
		{
			public string Name;
	
			public TMP_FontAsset FontAsset;
		}
	
		private static readonly int OffsetShaderId = Shader.PropertyToID("_Offset");
	
		[SerializeField]
		private TMP_FontAsset defaultFont;
	
		[SerializeField]
		private List<FontEntry> fonts;
	
		[SerializeField]
		private Scene scene;
	
		[SerializeField]
		private PostProcessing postProcessing;
	
		[SerializeField]
		private SpriteRenderer trackSprite;
	
		[SerializeField]
		private SpriteRenderer singleLineL;
	
		[SerializeField]
		private SpriteRenderer singleLineR;
	
		[SerializeField]
		private GlowingSprite skyInputLine;
	
		[SerializeField]
		private GlowingSprite skyInputLabel;
	
		[SerializeField]
		private SpriteRenderer laneExtraL;
	
		[SerializeField]
		private SpriteRenderer laneExtraR;
	
		private List<ScenecontrolEvent> events;
	
		private readonly List<ISceneController> referencedControllers;
	
		private float trackOffset;
	
		private float singleLineOffset;
	
		/// <summary>Elapsed time within the current beat, clamped to [0, beatLength], used to interpolate the track glow alpha.</summary>
		private float count;
	
		/// <summary>Ping-pong direction (+1/-1) that reverses the beat countdown when it reaches either end of the beat.</summary>
		private int loopSwitch;
	
		private readonly Context context;
	
		public List<ScenecontrolEvent> Events => events;
	
		public Scene Scene => scene;
	
		public PostProcessing PostProcessing => postProcessing;
	
		public Context Context => context;
	
		public string ScenecontrolFolder { get; set; }
	
		public bool IsLoaded { get; private set; }
	
		public void Load(List<ScenecontrolEvent> cameras)
		{
			events = cameras;
			RebuildList();
		}
	
		public void Clear()
		{
			events.Clear();
			Clean();
		}
	
		public void Add(IEnumerable<ScenecontrolEvent> events)
		{
			this.events.AddRange(events);
			RebuildList();
		}
	
		public void Change(IEnumerable<ScenecontrolEvent> events)
		{
			RebuildList();
		}
	
		public void Remove(IEnumerable<ScenecontrolEvent> events)
		{
			foreach (ScenecontrolEvent scenecontrolEvent in events)
			{
				this.events.Remove(scenecontrolEvent);
			}
			RebuildList();
		}
	
		public void RemoveTimingGroup(TimingGroup group)
		{
			events.RemoveAll((ScenecontrolEvent scenecontrolEvent) => scenecontrolEvent.TimingGroup == group.GroupNumber);
			foreach (ScenecontrolEvent scenecontrolEvent in events)
			{
				if (scenecontrolEvent.TimingGroup > group.GroupNumber)
				{
					scenecontrolEvent.TimingGroup = scenecontrolEvent.TimingGroup - 1;
					scenecontrolEvent.ResetTimingGroupChangedFrom();
				}
			}
			RebuildList();
		}
	
		public void InsertTimingGroup(TimingGroup group)
		{
			foreach (ScenecontrolEvent scenecontrolEvent in events)
			{
				if (scenecontrolEvent.TimingGroup >= group.GroupNumber)
				{
					scenecontrolEvent.TimingGroup = scenecontrolEvent.TimingGroup + 1;
					scenecontrolEvent.ResetTimingGroupChangedFrom();
				}
			}
			RebuildList();
		}
	
		public IEnumerable<ScenecontrolEvent> FindByTiming(int from, int to)
		{
			int i = events.BisectLeft(from, (ScenecontrolEvent scenecontrolEvent) => scenecontrolEvent.Timing);
			while (i >= 0 && i < events.Count && events[i].Timing >= from && events[i].Timing <= to)
			{
				yield return events[i];
				i++;
			}
		}
	
		public IEnumerable<ScenecontrolEvent> FindWithinRange(int from, int to)
		{
			for (int i = 0; i < events.Count; i++)
			{
				ScenecontrolEvent scenecontrolEvent = events[i];
				if (scenecontrolEvent.Timing >= from && scenecontrolEvent.Timing <= to)
				{
					yield return scenecontrolEvent;
				}
			}
		}
	
		public void UpdateScenecontrol(int currentTiming)
		{
			Values.LaneFrom = ((laneExtraL.color.a > Mathf.Epsilon && laneExtraL.gameObject.activeInHierarchy) ? 0f : 1f);
			Values.LaneTo = ((laneExtraR.color.a > Mathf.Epsilon && laneExtraR.gameObject.activeInHierarchy) ? 5f : 4f);
	
			foreach (ISceneController controller in referencedControllers)
			{
				controller.UpdateController(currentTiming);
			}
	
			Services.Score.ClearJudgementsThisFrame();
			if (!Services.Audio.IsPlayingAndNotStationary && !Services.Audio.IsRendering)
			{
				return;
			}
	
			TimingGroup timingGroup = Services.Chart.GetTimingGroup(0);
			float bpm = timingGroup.GetBpm(currentTiming);
			float beatLength = ((bpm == 0f) ? float.PositiveInfinity : (60f / bpm));
			float absBpm = Mathf.Abs(bpm);
	
			float newCount = count + loopSwitch * Time.deltaTime;
			count = newCount;
			if (newCount >= beatLength)
			{
				count = beatLength;
				loopSwitch = -loopSwitch;
			}
			else if (newCount <= 0f)
			{
				count = 0f;
				loopSwitch = -loopSwitch;
			}
	
			float bpmRatio = absBpm / Values.BaseBpm;
			float progress = Mathf.Clamp(count / beatLength, 0f, 1f);
			float alpha = progress * 0.25f + 0.75f;
	
			trackOffset += Time.deltaTime * bpmRatio * 6f;
			trackSprite.material.SetFloat(OffsetShaderId, trackOffset);
	
			float singleLineDelta = ((bpmRatio < 0f) ? (Time.deltaTime * 0.6f) : (Time.deltaTime * bpmRatio * 6f));
			singleLineOffset += singleLineDelta;
			singleLineL.material.SetFloat(OffsetShaderId, singleLineOffset);
			singleLineR.material.SetFloat(OffsetShaderId, singleLineOffset);
	
			skyInputLine.ApplyGlow(alpha);
			skyInputLabel.ApplyGlow(alpha);
		}
	
		public void Clean()
		{
			scene.ClearCache();
			postProcessing.DisablePostProcess();
			foreach (ISceneController controller in referencedControllers)
			{
				controller.CleanController();
			}
			referencedControllers.Clear();
		}
	
		public string Export()
		{
			ScenecontrolSerialization scenecontrolSerialization = new ScenecontrolSerialization();
			if (referencedControllers.Count == 0)
			{
				return null;
			}
			foreach (ISceneController controller in referencedControllers)
			{
				scenecontrolSerialization.AddUnitAndGetId(controller);
			}
			return JsonConvert.SerializeObject(scenecontrolSerialization.Result);
		}
	
		public void Import(string def, IFileAccessWrapper fileAccess)
		{
			if (def == null)
			{
				return;
			}
	
			scene.SetFileAccess(fileAccess);
			List<SerializedUnit> serializedUnits = JsonConvert.DeserializeObject<List<SerializedUnit>>(def);
			ScenecontrolDeserialization scenecontrolDeserialization = new ScenecontrolDeserialization(scene, postProcessing, serializedUnits);
			foreach (ISerializableUnit unit in scenecontrolDeserialization.Result)
			{
				if (unit is ISceneController controller)
				{
					AddReferencedController(controller);
				}
			}
		}
	
		public void AddReferencedController(ISceneController controller)
		{
			if (!referencedControllers.Contains(controller))
			{
				referencedControllers.Add(controller);
			}
		}
	
		public void WaitForSceneLoad()
		{
			IsLoaded = false;
			UniTask task = scene.WaitForTasksComplete();
			task.ContinueWith(delegate
			{
				IsLoaded = true;
				UpdateScenecontrol(Services.Audio.ChartTiming);
			});
		}
	
		public TMP_FontAsset GetFont(string font)
		{
			foreach (FontEntry fontEntry in fonts)
			{
				if (fontEntry.Name == font || fontEntry.FontAsset.name == font)
				{
					return fontEntry.FontAsset;
				}
			}
			return defaultFont;
		}
	
		private void RebuildList()
		{
			events.Sort((ScenecontrolEvent firstEvent, ScenecontrolEvent secondEvent) => firstEvent.Timing.CompareTo(secondEvent.Timing));
		}
	
		private void Awake()
		{
			foreach (Controller controller in scene.DisabledByDefault)
			{
				controller.Start();
			}
		}
	
		public ScenecontrolService()
		{
			events = new List<ScenecontrolEvent>();
			referencedControllers = new List<ISceneController>();
			loopSwitch = 1;
			context = new Context();
		}
	}
	
}