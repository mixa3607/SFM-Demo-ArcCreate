using System;
using System.Text;
using UltraLiteDB;

namespace ArcCreate.Data
{
	/// <summary>Persisted per-play statistics (judgement counts, gauge, offsets) from which Score, ClearResult, and Grade are derived.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-09-02-487Z-d42e9328", Notes = 0)]
	public class PlayResult
	{
		public DateTime DateTime { get; set; }
	
		public int LateMissCount { get; set; }
	
		public int LateGoodCount { get; set; }
	
		public int LatePerfectCount { get; set; }
	
		public int MaxCount { get; set; }
	
		public int EarlyPerfectCount { get; set; }
	
		public int EarlyGoodCount { get; set; }
	
		public int EarlyMissCount { get; set; }
	
		public int MappedPerfectCount { get; set; }
	
		public int MappedGoodCount { get; set; }
	
		public int MappedMissCount { get; set; }
	
		public int MaxCombo { get; set; }
	
		public int RetryCount { get; set; }
	
		public double OffsetMean { get; set; }
	
		public double OffsetStd { get; set; }
	
		public float GaugeValue { get; set; }
	
		public float GaugeClearRequirement { get; set; }
	
		public float GaugeMax { get; set; }
	
		public double BestScore { get; set; }
	
		public int PlayCount { get; set; }
	
		public int NoteCount { get; set; }
	
		[BsonIgnore]
		public int PerfectCount => MappedPerfectCount + EarlyPerfectCount + MaxCount + LatePerfectCount;
	
		[BsonIgnore]
		public int GoodCount => MappedGoodCount + EarlyGoodCount + LateGoodCount;
	
		[BsonIgnore]
		public int MissCount => MappedMissCount + EarlyMissCount + LateMissCount;
	
		[BsonIgnore]
		public double Score
		{
			get
			{
				if (NoteCount == 0)
				{
					return 0.0;
				}
				double scorePerNote = 10000000.0 / NoteCount;
				return GoodCount * scorePerNote * 0.5 + PerfectCount * scorePerNote + MaxCount;
			}
		}
	
		[BsonIgnore]
		public ClearResult ClearResult
		{
			get
			{
				if (NoteCount == 0)
				{
					return ClearResult.Unknown;
				}
				if (MaxCount == NoteCount)
				{
					return ClearResult.Max;
				}
				if (PerfectCount == NoteCount)
				{
					return ClearResult.AllPerfect;
				}
				if (GoodCount == NoteCount)
				{
					return ClearResult.AllGood;
				}
				if (MaxCombo == NoteCount)
				{
					return ClearResult.FullCombo;
				}
				if (!(GaugeValue > GaugeClearRequirement))
				{
					return ClearResult.Fail;
				}
				return ClearResult.Clear;
			}
		}
	
		[BsonIgnore]
		public Grade Grade
		{
			get
			{
				double score;
				if (NoteCount != 0)
				{
					double scorePerNote = 10000000.0 / NoteCount;
					score = GoodCount * scorePerNote * 0.5 + PerfectCount * scorePerNote + MaxCount;
				}
				else
				{
					score = 0.0;
				}
				Grade grade = Grade.D;
				foreach (Grade value in Enum.GetValues(typeof(Grade)))
				{
					if (score > (double)value && (double)value > (double)grade)
					{
						grade = value;
					}
				}
				return grade;
			}
		}
	
		public string FormattedScore
		{
			get
			{
				double score;
				if (NoteCount != 0)
				{
					double scorePerNote = 10000000.0 / NoteCount;
					score = GoodCount * scorePerNote * 0.5 + PerfectCount * scorePerNote + MaxCount;
				}
				else
				{
					score = 0.0;
				}
				return FormatScore(score);
			}
		}
	
		/// <summary>Renders the score as an 8-digit string with apostrophe thousands separators.</summary>
		public static string FormatScore(double score)
		{
			int roundedScore = (int)Math.Round(score);
			string digits = roundedScore.ToString("D8");
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = digits.Length - 1; i >= 0; i--)
			{
				stringBuilder.Insert(0, digits[i]);
				if ((digits.Length - i) % 3 == 0 && i != 0)
				{
					stringBuilder.Insert(0, '\'');
				}
			}
			return stringBuilder.ToString();
		}
	}
	
}