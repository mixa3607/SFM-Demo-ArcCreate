using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.SceneTransition;
using ArcCreate.Storage.Data;
using ArcCreate.Utility.Extension;
using ArcCreate.Utility.LRUCache;
using Cysharp.Threading.Tasks;
using UltraLiteDB;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace ArcCreate.Storage
{
	/// <summary>ScriptableObject registry owning the level/pack/character collections, the shared jacket texture cache, and the gameplay/result scene transitions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 1)]
	[CreateAssetMenu(fileName = "StorageData", menuName = "ScriptableObject/StorageData")]
	public class StorageData : ScriptableObject
	{
		/// <summary>Shared cache entry exposing in-flight load completion, success, and value so concurrent callers can wait on a single texture request.</summary>
		private class Incompletable<T>
		{
			public bool Completed { get; set; }
	
			public T Value { get; set; }
	
			public bool IsSuccess { get; set; }
		}
	
		private readonly struct UnityWebRequestAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			private readonly UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter;
	
			public UnityWebRequestAwaiter(UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter awaiter)
			{
				this.awaiter = awaiter;
			}
	
			public bool IsCompleted
			{
				get
				{
					return awaiter.IsCompleted;
				}
			}
	
			public UnityWebRequestAwaiter GetAwaiter()
			{
				return this;
			}
	
			public UnityWebRequest GetResult()
			{
				return awaiter.GetResult();
			}
	
			public void OnCompleted(Action continuation)
			{
				awaiter.OnCompleted(continuation);
			}
	
			public void UnsafeOnCompleted(Action continuation)
			{
				awaiter.UnsafeOnCompleted(continuation);
			}
		}
	
		/// <summary>LRU cache of jacket textures keyed by resolved file path, bounded to 50 entries and evicted through DestroyCache.</summary>
		private static readonly LRUCache<string, Incompletable<Texture>> JacketCache;
	
		/// <summary>Objects pinned for the app lifetime; evicting their cache entry defers destruction until ReleasePersistent.</summary>
		private static readonly HashSet<UnityEngine.Object> PersistentCache;
	
		/// <summary>Evicted objects whose destruction is postponed until their last persistent reference is released.</summary>
		private static readonly HashSet<UnityEngine.Object> QueuedForDelete;
	
		[SerializeField]
		private Texture defaultJacket;
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private StringSO transitionPlayCount;
	
		[SerializeField]
		private StringSO transitionRetryCount;
	
		private (LevelStorage level, ChartSettings chart) currentGameplayChart;
	
		public event Action OnStorageChange;
	
		public event Action OnSwitchToGameplayScene;
	
		public event Action OnOpenFilePicker;
	
		public event Action<Exception> OnSwitchToGameplaySceneException;
	
		public State<PackStorage> SelectedPack { get; }
	
		public State<(LevelStorage level, ChartSettings chart)> SelectedChart { get; }
	
		public UltraLiteCollection<LevelStorage> LevelCollection { get; private set; }
	
		public UltraLiteCollection<PackStorage> PackCollection { get; private set; }
	
		public UltraLiteCollection<CharacterStorage> CharacterCollection { get; private set; }
	
		public bool IsTransitioning
		{
			get
			{
				if (SceneTransitionManager.Instance != null)
				{
					return SceneTransitionManager.Instance.IsTransitioning;
				}
				return false;
			}
		}
	
		public bool IsLoaded
		{
			get
			{
				if (LevelCollection != null && PackCollection != null)
				{
					return CharacterCollection != null;
				}
				return false;
			}
		}
	
		public LevelStorage GetLevel(string id)
		{
			return LevelCollection.FindOne(Query.EQ("Identifier", (BsonValue)id));
		}
	
		public IEnumerable<LevelStorage> GetLevels(List<string> ids)
		{
			if (ids != null && ids.Count >= 1)
			{
				return LevelCollection.Find(Query.In("Identifier", ids.Select(BsonValue.FromObject)));
			}
			return Enumerable.Empty<LevelStorage>();
		}
	
		public IEnumerable<LevelStorage> GetAllLevels()
		{
			return LevelCollection.FindAll();
		}
	
		public void ClearLevels()
		{
			LevelCollection.Delete(Query.All());
		}
	
		public PackStorage GetPack(string id)
		{
			PackStorage pack = PackCollection.FindOne(Query.EQ("Identifier", (BsonValue)id));
			if (pack != null)
			{
				FetchLevelsForPack(pack);
			}
			return pack;
		}
	
		public IEnumerable<PackStorage> GetAllPacks()
		{
			List<PackStorage> packs = PackCollection.FindAll().ToList();
			foreach (PackStorage pack in packs)
			{
				FetchLevelsForPack(pack);
			}
			return packs;
		}
	
		public void ClearPacks()
		{
			PackCollection.Delete(Query.All());
		}
	
		public void FetchLevelsForPack(PackStorage pack)
		{
			pack.Levels = new List<LevelStorage>();
			pack.Levels.AddRange(GetLevels(pack.LevelIdentifiers).ToList().Where((LevelStorage level) => level != null));
		}
	
		public CharacterStorage GetCharacter(string id)
		{
			return CharacterCollection.FindOne(Query.EQ("Identifier", (BsonValue)id));
		}
	
		public void NotifyStorageChange()
		{
			LevelCollection = Database.Current.GetCollection<LevelStorage>();
			PackCollection = Database.Current.GetCollection<PackStorage>();
			CharacterCollection = Database.Current.GetCollection<CharacterStorage>();
			string lastPack = PlayerPrefs.GetString("Selection.LastPack", null);
			SelectedPack.Value = ((lastPack != null) ? GetPack(lastPack) : null);
			SelectedChart.Value = GetLastSelectedChart(SelectedPack.Value?.Identifier);
			OnStorageChange?.Invoke();
		}
	
		public void NotifyOpenFilePicker()
		{
			OnOpenFilePicker?.Invoke();
		}
	
		public async UniTask AssignTexture(RawImage image, IStorageUnit storage, string jacketPath, CancellationToken ct = default(CancellationToken))
		{
			Option<string> realPath = storage.GetRealPath(jacketPath);
			if (!realPath.HasValue)
			{
				image.texture = defaultJacket;
				return;
			}
			jacketPath = realPath.Value;
			Incompletable<Texture> cachedTexture = JacketCache.Get(jacketPath);
			if (cachedTexture == null)
			{
				Incompletable<Texture> loading = new Incompletable<Texture>();
				JacketCache.Add(jacketPath, loading);
				using (UnityWebRequest req = UnityWebRequestTexture.GetTexture(new Uri(jacketPath)))
				{
					await new UnityWebRequestAwaiter(UnityAsyncExtensions.GetAwaiter(req.SendWebRequest()));
					loading.Completed = true;
					if (string.IsNullOrEmpty(req.error))
					{
						Texture content = DownloadHandlerTexture.GetContent(req);
						loading.Value = content;
						loading.IsSuccess = true;
						if (!ct.IsCancellationRequested)
						{
							image.texture = content;
						}
					}
					else
					{
						loading.IsSuccess = false;
					}
				}
				return;
			}
			while (!cachedTexture.Completed)
			{
				await UniTask.NextFrame();
				if (ct.IsCancellationRequested)
				{
					return;
				}
			}
			if (cachedTexture.IsSuccess)
			{
				image.texture = cachedTexture.Value;
			}
		}
	
		/// <summary>Pins an object so cache eviction queues it for deletion instead of destroying it immediately.</summary>
		public void EnsurePersistent(UnityEngine.Object persistentAsset)
		{
			PersistentCache.Add(persistentAsset);
		}
	
		public void ReleasePersistent(UnityEngine.Object persistentAsset)
		{
			PersistentCache.Remove(persistentAsset);
			if (QueuedForDelete.Contains(persistentAsset))
			{
				UnityEngine.Object.Destroy(persistentAsset);
				QueuedForDelete.Remove(persistentAsset);
			}
		}
	
		public bool TryAssignTextureFromCache(RawImage jacket, IStorageUnit level, string jacketPath)
		{
			Option<string> realPath = level.GetRealPath(jacketPath);
			if (realPath.HasValue)
			{
				Incompletable<Texture> cachedTexture = JacketCache.Get(realPath.Value);
				if (cachedTexture != null && cachedTexture.Completed && cachedTexture.IsSuccess && cachedTexture.Value != null)
				{
					jacket.texture = cachedTexture.Value;
					return true;
				}
				jacket.texture = defaultJacket;
			}
			return false;
		}
	
		public async UniTask<AudioClip> GetAudioClipStreaming(IStorageUnit level, string audioPath)
		{
			Option<string> realPath = level.GetRealPath(audioPath);
			if (!realPath.HasValue)
			{
				return null;
			}
			audioPath = realPath.Value;
			Uri uri = new Uri(audioPath);
			AudioType audioType = ((!audioPath.EndsWith(".ogg")) ? AudioType.WAV : AudioType.OGGVORBIS);
			using (UnityWebRequest req = UnityWebRequestMultimedia.GetAudioClip(uri, audioType))
			{
				(req.downloadHandler as DownloadHandlerAudioClip).streamAudio = true;
				await new UnityWebRequestAwaiter(UnityAsyncExtensions.GetAwaiter(req.SendWebRequest()));
				while (req.result == UnityWebRequest.Result.ConnectionError && req.downloadedBytes < 1024)
				{
					await UniTask.NextFrame();
				}
				if (!string.IsNullOrEmpty(req.error))
				{
					return null;
				}
				return (req.downloadHandler as DownloadHandlerAudioClip).audioClip;
			}
		}
	
		/// <summary>Writes chart metadata into gameplay data, runs the transition sequence, and starts loading the selection; ignored while a transition is active.</summary>
		public void SwitchToPlayScene((LevelStorage level, ChartSettings chart) selection)
		{
			if (SceneTransitionManager.Instance.IsTransitioning)
			{
				return;
			}
			LevelStorage level = selection.level;
			ChartSettings chart = selection.chart;
			currentGameplayChart = selection;
			if (gameplayData.EnableAutoplayMode.Value)
			{
				transitionPlayCount.Value = "AUTOPLAY";
				transitionRetryCount.Value = string.Empty;
			}
			else if (gameplayData.EnablePracticeMode.Value)
			{
				transitionPlayCount.Value = "PRACTICE MODE";
				transitionRetryCount.Value = string.Empty;
			}
			else
			{
				PlayHistory history = PlayHistory.GetHistoryForChart(level.Identifier, chart.ChartPath);
				transitionPlayCount.Value = TextFormat.FormatPlayCount(history.PlayCount + 1);
				transitionRetryCount.Value = TextFormat.FormatRetryCount(1);
			}
			TransitionSequence transitionSequence = new TransitionSequence().OnShow().AddTransition(new SoundTransition(TransitionScene.Sound.EnterGameplay)).AddTransition(new TriangleTileTransition())
				.AddTransition(new DecorationTransition())
				.AddTransition(new InfoTransition())
				.OnHide()
				.AddTransition(new SoundTransition(TransitionScene.Sound.GameplayLoadComplete))
				.AddTransition(new InfoTransition())
				.AddTransitionReversed(new PlayRetryCountTransition())
				.AddTransition(new PlayRetryCountTransition(), 1200)
				.AddTransition(new TriangleTileTransition(), 1200)
				.AddTransition(new DecorationTransition(), 1200)
				.SetWaitDuration(2000);
			SceneTransitionManager.Instance.SetTransition(transitionSequence);
			IGameplayControl gameplay = null;
			OnSwitchToGameplayScene?.Invoke();
			gameplayData.BaseBpm.Value = chart.BaseBpm;
			gameplayData.Title.Value = chart.Title;
			gameplayData.Composer.Value = chart.Composer;
			gameplayData.DifficultyName.Value = chart.Difficulty;
			UniTask task = SceneTransitionManager.Instance.SwitchScene("Gameplay", async delegate(SceneRepresentative rep)
			{
				IGameplayControl gameplayControl = rep.GetComponent<IGameplayControl>();
				if (gameplayControl != null)
				{
					await new GameplayLoader(gameplayControl, gameplayData).Load(level, chart);
					gameplay = gameplayControl;
					gameplay.Audio.AudioTiming = -2000;
					gameplayData.PlaybackSpeed.Value = 1f;
				}
			}, delegate(Exception e)
			{
				OnSwitchToGameplaySceneException?.Invoke(e);
			});
			task.ContinueWith(delegate
			{
				if (gameplay != null)
				{
					gameplay.Audio.PlayWithDelay(0, 2000);
				}
			});
			gameplayData.OnPlayComplete -= OnPlayComplete;
			gameplayData.OnPlayComplete += OnPlayComplete;
		}
	
		public void SwitchToResultScene(LevelStorage level, ChartSettings chart, PlayResult result, bool isAuto)
		{
			TransitionSequence transitionSequence = new TransitionSequence().OnShow().AddTransition(new TriangleTileTransition()).OnBoth()
				.AddTransition(new DecorationTransition());
			SceneTransitionManager.Instance.SetTransition(transitionSequence);
			SceneTransitionManager.Instance.SwitchScene("Result", delegate(SceneRepresentative rep)
			{
				rep.PassData(new object[4] { level, chart, result, isAuto });
				return default(UniTask);
			}).Forget();
		}
	
		/// <summary>Resolves the last selected level and chart for a pack, falling back to saved preferences and then the closest difficulty.</summary>
		public (LevelStorage, ChartSettings) GetLastSelectedChart(string packId)
		{
			string key = "Selection.LastLevel." + (packId ?? "all");
			string lastLevelId = PlayerPrefs.GetString(key, null);
			string chartPath = PlayerPrefs.GetString("Selection.LastChartPath", null);
			string difficultyName = PlayerPrefs.GetString("Selection.LastDifficultyName", null);
			float lastCc = PlayerPrefs.GetFloat("Selection.LastCc", 0f);
			LevelStorage level;
			if (string.IsNullOrEmpty(lastLevelId))
			{
				PackStorage pack = GetPack(packId);
				if (pack != null && pack.Levels.Count > 0)
				{
					level = pack.Levels[0];
				}
				else
				{
					level = LevelCollection.FindOne(Query.All());
				}
			}
			else
			{
				level = LevelCollection.FindOne(Query.EQ("Identifier", (BsonValue)lastLevelId));
			}
			if (level == null)
			{
				IEnumerable<LevelStorage> levels = ((SelectedPack.Value == null) ? LevelCollection.FindAll() : SelectedPack.Value.Levels);
				level = levels.First();
			}
			ChartSettings chart;
			if (SelectedChart.Value.Item2 == null)
			{
				foreach (ChartSettings prefChart in level.Settings.Charts)
				{
					if (prefChart.IsSameDifficulty(chartPath, difficultyName))
					{
						return (level, prefChart);
					}
				}
				chart = level.Settings.GetClosestDifficultyToConstant(lastCc, string.Empty);
			}
			else
			{
				foreach (ChartSettings previousChart in level.Settings.Charts)
				{
					if (previousChart.IsSameDifficulty(SelectedChart.Value.Item2))
					{
						return (level, previousChart);
					}
				}
				chart = level.Settings.GetClosestDifficultyToChart(SelectedChart.Value.Item2);
			}
			return (level, chart);
		}
	
		public PackStorage GetLastSelectedPack()
		{
			string lastPack = PlayerPrefs.GetString("Selection.LastPack", null);
			if (lastPack != null)
			{
				return GetPack(lastPack);
			}
			return null;
		}
	
		public CharacterStorage GetSelectedCharacter()
		{
			if (CharacterCollection.Count() == 1)
			{
				return CharacterCollection.FindAll().First();
			}
			string lastCharacter = PlayerPrefs.GetString("Selection.LastCharacter", null);
			if (lastCharacter != null)
			{
				return CharacterCollection.FindOne(Query.EQ("Identifier", (BsonValue)lastCharacter));
			}
			return null;
		}
	
		/// <summary>LRU eviction callback that destroys an entry's texture unless it is currently pinned as persistent.</summary>
		private static void DestroyCache<T>(Incompletable<T> cacheEntry) where T : UnityEngine.Object
		{
			if (PersistentCache.Contains(cacheEntry.Value))
			{
				QueuedForDelete.Add(cacheEntry.Value);
			}
			else
			{
				UnityEngine.Object.Destroy(cacheEntry.Value);
			}
		}
	
		private void OnPlayComplete(PlayResult result)
		{
			LevelStorage level = currentGameplayChart.level;
			ChartSettings chart = currentGameplayChart.chart;
			PlayHistory history = PlayHistory.GetHistoryForChart(level.Identifier, chart.ChartPath);
			if (!gameplayData.EnableAutoplayMode.Value && !gameplayData.EnablePracticeMode.Value)
			{
				result.BestScore = history.BestScorePlayOrDefault.Score;
				result.PlayCount = history.PlayCount + 1;
				history.AddPlay(result);
				history.Save();
			}
			SwitchToResultScene(level, chart, result, gameplayData.EnableAutoplayMode.Value);
		}
	
		public StorageData()
		{
			SelectedPack = new State<PackStorage>();
			SelectedChart = new State<(LevelStorage, ChartSettings)>();
		}
	
		static StorageData()
		{
			JacketCache = new LRUCache<string, Incompletable<Texture>>(50, DestroyCache);
			PersistentCache = new HashSet<UnityEngine.Object>();
			QueuedForDelete = new HashSet<UnityEngine.Object>();
		}
	}
	
}