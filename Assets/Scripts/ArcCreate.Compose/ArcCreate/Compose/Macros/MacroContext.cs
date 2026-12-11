using System.Collections.Generic;
using ArcCreate.Data;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Lua;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Read-mostly facade exposing Compose chart, audio, and editor settings state to Lua macros as the global `Context` object registered by MacroLuaEnvironment.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[MoonSharpUserData]
	[EmmySingleton]
	[EmmyGroup("Macros")]
	[EmmyAlias("Context")]
	public class MacroContext
	{
		public static float Offset => ArcCreate.Gameplay.Values.ChartAudioOffset;
	
		public static float TimingPointDensityFactor => ArcCreate.Gameplay.Values.TimingPointDensity;
	
		public static float BeatlineDensity => Values.BeatlineDensity.Value;
	
		public static string Language => I18n.CurrentLocale;
	
		public static float BaseBpm => ArcCreate.Gameplay.Values.BaseBpm;
	
		public static int SongLength => Services.Gameplay.Audio.AudioLength;
	
		public static int MaxCombo => Services.Gameplay.Chart.NoteCount;
	
		public static int NoteCount => Services.Gameplay.Chart.NoteCount;
	
		public static string Title => Services.Project.CurrentChart.Title;
	
		public static string Composer => Services.Project.CurrentChart.Composer;
	
		public static string Charter => Services.Project.CurrentChart.Charter;
	
		public static string Alias => Services.Project.CurrentChart.Alias;
	
		public static string Difficulty => Services.Project.CurrentChart.Difficulty;
	
		public static string DifficultyColor => Services.Project.CurrentChart.DifficultyColor;
	
		public static string ChartPath => Services.Project.CurrentChart.ChartPath;
	
		/// <summary>Chart accent side from the skin, defaulting to "light" when the chart has no skin accent configured.</summary>
		public static string Side => Services.Project.CurrentChart.Skin?.Accent ?? "light";
	
		public static bool IsLight => Side == "light" || Side == "colorless";
	
		public static int CurrentArcColor => Values.CreateArcColorMode.Value;
	
		/// <summary>Highest valid arc color index for the current chart, or 2 when the chart defines no color palette.</summary>
		public static int MaxArcColor
		{
			get
			{
				ColorSettings colors = Services.Project.CurrentChart.Colors;
				if (colors == null)
				{
					return 2;
				}
	
				return colors.Arc.Count - 1;
			}
		}
	
		/// <summary>The eight arc shape identifiers (b, s, si, so, sisi, soso, siso, sosi) recognized by chart arc line types.</summary>
		public static string[] AllArcTypes => new string[8] { "b", "s", "si", "so", "sisi", "soso", "siso", "sosi" };
	
		public static string CurrentArcType => ArcLineTypeConvert.ToLineTypeString(Values.CreateArcTypeMode.Value);
	
		public static bool CurrentIsVoidMode => Values.CreateNoteMode.Value == CreateNoteMode.Trace;
	
		public static bool CurrentIsTraceMode => Values.CreateNoteMode.Value == CreateNoteMode.Trace;
	
		public static int CurrentTimingGroup => Values.EditingTimingGroup.Value;
	
		public static int TimingGroupCount => Services.Gameplay.Chart.TimingGroups.Count;
	
		public static int CurrentTiming
		{
			get => Services.Gameplay.Audio.ChartTiming;
			set => Services.Gameplay.Audio.ChartTiming = value;
		}
	
		public static int ScreenWidth => Screen.width;
	
		public static int ScreenHeight => Screen.height;
	
		public static float ScreenAspectRatio => (float)(Screen.width / Screen.height);
	
		public static XY ScreenMiddle => new XY(Screen.width / 2, Screen.height / 2);
	
		public static string SystemClipboard
		{
			get => GUIUtility.systemCopyBuffer;
			set => GUIUtility.systemCopyBuffer = value;
		}
	
		/// <summary>Drop rate of the given timing group, falling back to the editor's global drop rate setting when the group value is NaN.</summary>
		public static float DropRate(int timingGroup = 0)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup group = chart.GetTimingGroup(timingGroup);
			GroupProperties properties = group.GroupProperties;
			float dropRate = properties.DropRate;
			if (float.IsNaN(dropRate))
			{
				dropRate = Settings.DropRate.Value;
			}
	
			return dropRate;
		}
	
		/// <summary>Beat duration in milliseconds (60000 / BPM) at the given timing and timing group.</summary>
		public static float BeatLengthAt(int timing, int timingGroup = 0)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup group = chart.GetTimingGroup(timingGroup);
			float bpm = group.GetBpm(timing);
			return 60000f / bpm;
		}
	
		public static float BpmAt(int timing, int timingGroup = 0)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup group = chart.GetTimingGroup(timingGroup);
			return group.GetBpm(timing);
		}
	
		public static float DivisorAt(int timing, int timingGroup = 0)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup group = chart.GetTimingGroup(timingGroup);
			return group.GetDivisor(timing);
		}
	
		public static double FloorPositionAt(int timing, int timingGroup = 0)
		{
			IChartControl chart = Services.Gameplay.Chart;
			TimingGroup group = chart.GetTimingGroup(timingGroup);
			return group.GetFloorPosition(timing);
		}
	}
	
}