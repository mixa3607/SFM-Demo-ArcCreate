using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Data;
using UltraLiteDB;

namespace ArcCreate.Storage.Data;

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

	public PlayResult BestScorePlay { get; set; }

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

	public void AddPlay(PlayResult play)
	{
		RecentPlays.Add(play);
		RecentPlays.Sort((PlayResult a, PlayResult b) => -a.DateTime.CompareTo(b.DateTime));

		TopScorePlays.Add(play);
		TopScorePlays.Sort((PlayResult a, PlayResult b) => -a.Score.CompareTo(b.Score));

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

	public void Delete()
	{
		Database.Current.GetCollection<PlayHistory>().Delete(Id);
		cache.Remove((LevelIdentifier, ChartPath));
	}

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
