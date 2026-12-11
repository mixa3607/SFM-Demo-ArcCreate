using System;
using System.Collections.Generic;

namespace ArcCreate.Data
{
	/// <summary>Serialized metadata for a single chart entry in a project's chart list, including paths, difficulty, and skin/color overrides.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T16-09-02-487Z-d42e9328", Notes = 0)]
	public class ChartSettings
	{
		public string ChartPath { get; set; }
	
		public string AudioPath { get; set; }
	
		public string JacketPath { get; set; }
	
		public float BaseBpm { get; set; }
	
		public string BpmText { get; set; }
	
		public bool SyncBaseBpm { get; set; }
	
		public string BackgroundPath { get; set; }
	
		public string VideoPath { get; set; }
	
		public string Title { get; set; }
	
		public string Composer { get; set; }
	
		public string Charter { get; set; }
	
		public string Alias { get; set; }
	
		public string Illustrator { get; set; }
	
		public string Difficulty { get; set; }
	
		public double ChartConstant { get; set; }
	
		public string DifficultyColor { get; set; }
	
		public SkinSettings Skin { get; set; }
	
		public ColorSettings Colors { get; set; }
	
		public int LastWorkingTiming { get; set; }
	
		public int PreviewStart { get; set; }
	
		public int PreviewEnd { get; set; }
	
		public string SearchTags { get; set; }
	
		public ChartSettings Clone()
		{
			ChartSettings chartSettings = new ChartSettings();
			chartSettings.Title = Title;
			chartSettings.Composer = Composer;
			chartSettings.Charter = Charter;
			chartSettings.Alias = Alias;
			chartSettings.Illustrator = Illustrator;
			chartSettings.BaseBpm = BaseBpm;
			chartSettings.BpmText = BpmText;
			chartSettings.SyncBaseBpm = SyncBaseBpm;
			chartSettings.Difficulty = Difficulty;
			chartSettings.ChartConstant = ChartConstant;
			chartSettings.DifficultyColor = DifficultyColor;
			SkinSettings skinSettings = Skin;
			SkinSettings skinSettings2;
			if (Skin == null)
			{
				skinSettings2 = null;
			}
			else
			{
				SkinSettings skinSettings3 = new SkinSettings();
				skinSettings3.Side = skinSettings.Side;
				skinSettings3.Note = skinSettings.Note;
				skinSettings3.Particle = skinSettings.Particle;
				skinSettings3.Track = skinSettings.Track;
				skinSettings3.Accent = skinSettings.Accent;
				skinSettings3.SingleLine = skinSettings.SingleLine;
				skinSettings2 = skinSettings3;
			}
			chartSettings.Skin = skinSettings2;
			ColorSettings colorSettings = Colors;
			ColorSettings colorSettings2;
			if (Colors == null)
			{
				colorSettings2 = null;
			}
			else
			{
				ColorSettings colorSettings3 = new ColorSettings();
				colorSettings3.Trace = colorSettings.Trace;
				colorSettings3.Shadow = colorSettings.Shadow;
				colorSettings3.Arc = new List<string>(colorSettings.Arc);
				colorSettings3.ArcLow = new List<string>(colorSettings.ArcLow);
				colorSettings2 = colorSettings3;
			}
			chartSettings.Colors = colorSettings2;
			chartSettings.LastWorkingTiming = LastWorkingTiming;
			chartSettings.ChartPath = ChartPath;
			chartSettings.AudioPath = AudioPath;
			chartSettings.JacketPath = JacketPath;
			chartSettings.BackgroundPath = BackgroundPath;
			chartSettings.VideoPath = VideoPath;
			chartSettings.PreviewStart = PreviewStart;
			chartSettings.PreviewEnd = PreviewEnd;
			chartSettings.SearchTags = SearchTags;
			return chartSettings;
		}
	
		public IEnumerable<string> GetReferencedFiles()
		{
			yield return ChartPath;
			yield return AudioPath;
			yield return JacketPath;
			yield return BackgroundPath;
			yield return VideoPath;
		}
	
		public bool IsSameDifficulty(ChartSettings other, bool parseDifficutyName = true)
		{
			if (other == null)
			{
				return false;
			}
			return IsSameDifficulty(other.ChartPath, other.Difficulty, parseDifficutyName);
		}
	
		/// <summary>Compares charts by path ignoring the file extension, falling back to the difficulty name with its trailing numeric suffix ignored.</summary>
		public bool IsSameDifficulty(string chartPath, string difficultyName, bool parseDifficutyName = true)
		{
			int localDotIndex = ChartPath.LastIndexOf('.');
			int otherDotIndex = chartPath.LastIndexOf('.');
			if (localDotIndex == otherDotIndex)
			{
				bool sameBasePath = true;
				for (int i = 0; i < localDotIndex; i++)
				{
					if (ChartPath[i] != chartPath[i])
					{
						sameBasePath = false;
						break;
					}
				}
				if (sameBasePath)
				{
					return true;
				}
			}
			if (parseDifficutyName && localDotIndex != 1 && otherDotIndex != 1 && !string.IsNullOrEmpty(Difficulty) && !string.IsNullOrEmpty(difficultyName))
			{
				int localSpaceIndex = Difficulty.LastIndexOf(' ');
				int otherSpaceIndex = difficultyName.LastIndexOf(' ');
				if (localSpaceIndex != -1 && otherSpaceIndex != -1 && localSpaceIndex == otherSpaceIndex)
				{
					for (int j = 0; j < localSpaceIndex; j++)
					{
						if (Difficulty[j] != difficultyName[j])
						{
							return false;
						}
					}
					return true;
				}
			}
			return false;
		}
	
		/// <summary>Returns the integer part of the chart constant and whether its fractional part reaches the 0.7 threshold that marks the "plus" tier.</summary>
		public (int, bool) ParseChartConstant()
		{
			int integerConstant = (int)ChartConstant;
			bool isPlusTier = integerConstant >= 7 && ChartConstant - (double)integerConstant >= 0.69999;
			return (integerConstant, isPlusTier);
		}
	
		public (string, string) ParseDifficultyName(int maxNumberLength)
		{
			if (string.IsNullOrEmpty(Difficulty))
			{
				return (string.Empty, string.Empty);
			}
			int spaceIndex = Difficulty.LastIndexOf(' ');
			if (spaceIndex >= 0 && spaceIndex < Difficulty.Length)
			{
				return (Difficulty.Substring(0, spaceIndex), Difficulty.Substring(spaceIndex + 1));
			}
			if (Difficulty.Length > maxNumberLength)
			{
				return (Difficulty, string.Empty);
			}
			return (string.Empty, Difficulty);
		}
	}
	
}