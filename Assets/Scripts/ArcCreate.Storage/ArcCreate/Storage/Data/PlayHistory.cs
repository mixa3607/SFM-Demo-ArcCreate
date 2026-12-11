using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Data;
using UltraLiteDB;

namespace ArcCreate.Storage.Data
{
	/// <summary>Per-level/chart play record persisted in LiteDB, caching recent plays, top scores, and best result; retrieved via GetHistoryForChart and updated by StorageData.OnPlayComplete.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-41-47-775Z-54071257", Notes = 0)]
	public class PlayHistory
	{
		public const int MaxRecentPlaysCount = 10;
	
		public const int MaxTopScorePlaysCount = 10;
	
		private static Dictionary<(string levelId, string chartPath), PlayHistory> cache;
	
		[BsonId]
		public int Id { get; set; }
	
		public string LevelIdentifier { get; set; }
	
		public string ChartPath { get; set; }
	
		public List<PlayResult> RecentPlays { get; set; } = new List<PlayResult>();
	
		public List<PlayResult> TopScorePlays { get; set; } = new List<PlayResult>();
	
		/// <summary>Play with the highest score, used as the previous best score shown on the result screen.</summary>
		public PlayResult BestScorePlay { get; set; }
	
		/// <summary>Play with the highest-priority clear result (e.g. full recall over clear), independent of score.</summary>
		public PlayResult BestResultPlay { get; set; }
	
		[BsonIgnore]
		public PlayResult BestScorePlayOrDefault
		{
			get
			{
				PlayResult playResult = BestScorePlay;
				if (playResult == null)
				{
					playResult = new PlayResult();
				}
	
				return playResult;
			}
		}
	
		[BsonIgnore]
		public PlayResult BestResultPlayOrDefault
		{
			get
			{
				PlayResult playResult = BestResultPlay;
				if (playResult == null)
				{
					playResult = new PlayResult();
				}
	
				return playResult;
			}
		}
	
		public int PlayCount { get; set; }
	
		public int Rating { get; set; }
	
		public static PlayHistory GetHistoryForChart(string levelId, string chartPath)
		{
			if (cache == null)
			{
				cache = new Dictionary<(string levelId, string chartPath), PlayHistory>();
				List<PlayHistory> histories = Database.Current.GetCollection<PlayHistory>().FindAll().ToList();
				foreach (PlayHistory history in histories)
				{
					if (!cache.ContainsKey((history.LevelIdentifier, history.ChartPath)))
					{
						cache.Add((history.LevelIdentifier, history.ChartPath), history);
					}
				}
			}
	
			cache.TryGetValue((levelId, chartPath), out PlayHistory playHistory);
			if (playHistory == null)
			{
				playHistory = new PlayHistory();
				playHistory.LevelIdentifier = levelId;
				playHistory.ChartPath = chartPath;
			}
	
			return playHistory;
		}
	
		/// <summary>Appends a play, re-sorts recent-by-date and top-by-score lists, trims them to their caps, and updates best score/result plus the play count.</summary>
		public void AddPlay(PlayResult play)
		{
			RecentPlays.Add(play);
			RecentPlays.Sort((PlayResult play1, PlayResult play2) => -play1.DateTime.CompareTo(play2.DateTime));
	
			TopScorePlays.Add(play);
			TopScorePlays.Sort((PlayResult play1, PlayResult play2) => -play1.Score.CompareTo(play2.Score));
	
			for (int i = RecentPlays.Count - 1; i >= MaxRecentPlaysCount; i--)
			{
				RecentPlays.RemoveAt(i);
			}
	
			for (int i = TopScorePlays.Count - 1; i >= MaxTopScorePlaysCount; i--)
			{
				TopScorePlays.RemoveAt(i);
			}
	
			if (play.Score > BestScorePlayOrDefault.Score)
			{
				BestScorePlay = play;
			}
	
			if (play.ClearResult > BestResultPlayOrDefault.ClearResult)
			{
				BestResultPlay = play;
			}
	
			PlayCount++;
		}
	
		/// <summary>Removes this record from the database and the in-memory cache lookup.</summary>
		public void Delete()
		{
			Database.Current.GetCollection<PlayHistory>().Delete(Id);
			cache.Remove((LevelIdentifier, ChartPath));
		}
	
		/// <summary>Upserts this record into the database and registers/refreshes it in the cache.</summary>
		public void Save()
		{
			(string levelId, string chartPath) key = (LevelIdentifier, ChartPath);
			Database.Current.GetCollection<PlayHistory>().Upsert(this);
			if (!cache.ContainsKey(key))
			{
				cache.Add(key, this);
			}
			else
			{
				cache[key] = this;
			}
		}
	}
	
}