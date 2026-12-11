using System;
using System.Collections.Generic;
using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Chart;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Lua-exposed mirror of a RawTimingGroup, letting macros read, edit, and commit timing group properties through LuaChartCommand.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 1)]
	[EmmyGroup("Macros")]
	[MoonSharpUserData]
	public class LuaTimingGroup
	{
		public string Name { get; set; }
	
		public bool NoInput { get; set; }
	
		public bool NoClip { get; set; }
	
		public bool NoHeightIndicator { get; set; }
	
		public bool NoShadow { get; set; }
	
		public bool NoHead { get; set; }
	
		public bool NoArcCap { get; set; }
	
		public bool NoConnection { get; set; }
	
		public bool FadingHolds { get; set; }
	
		public bool SloppyJudgement { get; set; }
	
		public bool EarlyJudgement { get; set; }
	
		public bool IgnoreMirror { get; set; }
	
		public bool Autoplay { get; set; }
	
		public float ArcResolution { get; set; }
	
		public float DropRate { get; set; }
	
		public float AngleX { get; set; }
	
		public float AngleY { get; set; }
	
		public float JudgementSizeX { get; set; }
	
		public float JudgementSizeY { get; set; }
	
		public float JudgementOffsetX { get; set; }
	
		public float JudgementOffsetY { get; set; }
	
		public float JudgementOffsetZ { get; set; }
	
		public string Side { get; set; }
	
		public string File { get; set; }
	
		/// <summary>Maps aff judgement keys (e.g. "perfect", "goodearly") to their target judgement names.</summary>
		public Dictionary<string, string> JudgementMaps { get; set; }
	
		/// <summary>Backing gameplay timing group; null until the group is added to (or loaded from) the chart.</summary>
		[MoonSharpHidden]
		public TimingGroup Instance { get; set; }
	
		/// <summary>Group number of the attached gameplay timing group, or -1 when this instance is not yet committed to the chart.</summary>
		public int Num
		{
			get
			{
				TimingGroup instance = Instance;
				if (instance != null)
				{
					return instance.GroupNumber;
				}
	
				return -1;
			}
		}
	
		public bool Attached => Instance != null;
	
		public LuaTimingGroup()
		{
		}
	
		public LuaTimingGroup(RawTimingGroup raw)
		{
			SetProperties(raw);
		}
	
		[MoonSharpHidden]
		public RawTimingGroup ToProperty()
		{
			SideOverride side;
			string sideText = Side.ToLower();
			if (sideText == "none")
			{
				side = SideOverride.None;
			}
			else if (sideText == "light")
			{
				side = SideOverride.Light;
			}
			else if (sideText == "conflict")
			{
				side = SideOverride.Conflict;
			}
			else
			{
				side = SideOverride.None;
			}
	
			Dictionary<JudgementMap, JudgementMap> judgementMaps = new Dictionary<JudgementMap, JudgementMap>();
			foreach (KeyValuePair<string, string> pair in JudgementMaps)
			{
				JudgementMap value = ParseJudgementMapTo(pair.Value);
				JudgementMap[] from = ParseJudgementMapFrom(pair.Key);
				for (int i = 0; i < from.Length; i++)
				{
					JudgementMap key = from[i];
					if (judgementMaps.ContainsKey(key))
					{
						judgementMaps[key] = value;
					}
					else
					{
						judgementMaps.Add(key, value);
					}
				}
			}
	
			RawTimingGroup raw = new RawTimingGroup();
			raw.Name = Name;
			raw.NoInput = NoInput;
			raw.NoClip = NoClip;
			raw.NoHeightIndicator = NoHeightIndicator;
			raw.NoShadow = NoShadow;
			raw.NoHead = NoHead;
			raw.NoArcCap = NoArcCap;
			raw.NoConnection = NoConnection;
			raw.FadingHolds = FadingHolds;
			raw.SloppyJudgement = SloppyJudgement;
			raw.EarlyJudgement = EarlyJudgement;
			raw.IgnoreMirror = IgnoreMirror;
			raw.Autoplay = Autoplay;
			raw.ArcResolution = ArcResolution;
			raw.DropRate = DropRate;
			raw.AngleX = AngleX;
			raw.AngleY = AngleY;
			raw.JudgementSizeX = JudgementSizeX;
			raw.JudgementSizeY = JudgementSizeY;
			raw.JudgementOffsetX = JudgementOffsetX;
			raw.JudgementOffsetY = JudgementOffsetY;
			raw.JudgementOffsetZ = JudgementOffsetZ;
			raw.JudgementMaps = judgementMaps;
			raw.Side = side;
			raw.File = File;
			return raw;
		}
	
		[EmmyDoc("Set the properties of this group using aff timing group property syntax.")]
		public void SetProperties(string props)
		{
			RawTimingGroup raw = RawTimingGroup.Parse(props).UnwrapOrElse(e => throw new Exception(e.Message));
			SetProperties(raw);
		}
	
		/// <summary>Copies raw properties and collapses matching early/late judgement maps into a single combined entry.</summary>
		[MoonSharpHidden]
		public void SetProperties(RawTimingGroup raw)
		{
			switch (raw.Side)
			{
				case SideOverride.Light:
					Side = "light";
					break;
				case SideOverride.Conflict:
					Side = "conflict";
					break;
				default:
					Side = "none";
					break;
			}
	
			Dictionary<string, string> judgementMaps = new Dictionary<string, string>();
			foreach (KeyValuePair<JudgementMap, JudgementMap> pair in raw.JudgementMaps)
			{
				string key = JudgementMapToString(pair.Key);
				string value = JudgementMapToString(pair.Value);
				judgementMaps.Add(key, value);
			}
	
			string[] combinedJudgements = new string[3] { "perfect", "good", "miss" };
			foreach (string judgement in combinedJudgements)
			{
				if (judgementMaps.TryGetValue(judgement + "early", out string early)
					&& judgementMaps.TryGetValue(judgement + "late", out string late)
					&& early == late)
				{
					if (judgementMaps.ContainsKey(judgement))
					{
						judgementMaps[judgement] = early;
					}
					else
					{
						judgementMaps.Add(judgement, early);
					}
				}
			}
	
			Name = raw.Name;
			NoInput = raw.NoInput;
			NoClip = raw.NoClip;
			NoHeightIndicator = raw.NoHeightIndicator;
			NoShadow = raw.NoShadow;
			NoHead = raw.NoHead;
			NoArcCap = raw.NoArcCap;
			NoConnection = raw.NoConnection;
			IgnoreMirror = raw.IgnoreMirror;
			JudgementSizeX = raw.JudgementSizeX;
			JudgementSizeY = raw.JudgementSizeY;
			JudgementOffsetX = raw.JudgementOffsetX;
			JudgementOffsetY = raw.JudgementOffsetY;
			JudgementOffsetZ = raw.JudgementOffsetZ;
			JudgementMaps = judgementMaps;
			FadingHolds = raw.FadingHolds;
			SloppyJudgement = raw.SloppyJudgement;
			EarlyJudgement = raw.EarlyJudgement;
			Autoplay = raw.Autoplay;
			ArcResolution = raw.ArcResolution;
			AngleX = raw.AngleX;
			AngleY = raw.AngleY;
			File = raw.File;
		}
	
		public override string ToString()
		{
			return ToProperty().ToString();
		}
	
		/// <summary>Returns a command that edits the attached group, or adds this group if it is not yet attached.</summary>
		[EmmyDoc("Create a command that saves changes made to this timing group.")]
		public LuaChartCommand Save()
		{
			if (Instance != null)
			{
				return new LuaChartCommand(editedTG: new List<LuaTimingGroup> { this });
			}
	
			return new LuaChartCommand(addedTG: new List<LuaTimingGroup> { this });
		}
	
		[EmmyDoc("Create a command that delete current timing group, if it's connected to a real group in the chart.")]
		public LuaChartCommand Delete()
		{
			if (Instance == null)
			{
				throw null;
			}
	
			return new LuaChartCommand(removedTG: new List<LuaTimingGroup> { this });
		}
	
		[EmmyDoc("Check if the attached instance equals that of another group")]
		public bool InstanceEquals(LuaTimingGroup group)
		{
			return Instance == group.Instance;
		}
	
		private JudgementMap[] ParseJudgementMapFrom(string key)
		{
			switch (key.ToLower())
			{
				case "missearly":
					return new JudgementMap[1];
				case "goodearly":
					return new JudgementMap[1] { JudgementMap.GoodEarly };
				case "perfectearly":
					return new JudgementMap[1] { JudgementMap.PerfectEarly };
				case "max":
					return new JudgementMap[1] { JudgementMap.Max };
				case "perfectlate":
					return new JudgementMap[1] { JudgementMap.PerfectLate };
				case "goodlate":
					return new JudgementMap[1] { JudgementMap.GoodLate };
				case "misslate":
					return new JudgementMap[1] { JudgementMap.MissLate };
				case "perfect":
					return new JudgementMap[2]
					{
						JudgementMap.PerfectEarly,
						JudgementMap.PerfectLate
					};
				case "good":
					return new JudgementMap[2]
					{
						JudgementMap.GoodEarly,
						JudgementMap.GoodLate
					};
				case "miss":
					return new JudgementMap[2]
					{
						JudgementMap.MissEarly,
						JudgementMap.MissLate
					};
				default:
					throw new Exception("Invalid judgement type $" + key);
			}
		}
	
		private JudgementMap ParseJudgementMapTo(string key)
		{
			switch (key.ToLower())
			{
				case "missearly":
					return JudgementMap.MissEarly;
				case "goodearly":
					return JudgementMap.GoodEarly;
				case "perfectearly":
					return JudgementMap.PerfectEarly;
				case "max":
					return JudgementMap.Max;
				case "perfectlate":
					return JudgementMap.PerfectLate;
				case "goodlate":
					return JudgementMap.GoodLate;
				case "misslate":
					return JudgementMap.MissLate;
				case "perfect":
					return JudgementMap.PerfectMapped;
				case "good":
					return JudgementMap.GoodMapped;
				case "miss":
					return JudgementMap.MissMapped;
				default:
					throw new Exception("Invalid judgement type $" + key);
			}
		}
	
		private string JudgementMapToString(JudgementMap value)
		{
			return value switch
			{
				JudgementMap.MissEarly => "missearly",
				JudgementMap.GoodEarly => "goodearly",
				JudgementMap.PerfectEarly => "perfectearly",
				JudgementMap.Max => "max",
				JudgementMap.PerfectLate => "perfectlate",
				JudgementMap.GoodLate => "goodlate",
				JudgementMap.MissLate => "misslate",
				JudgementMap.PerfectMapped => "perfect",
				JudgementMap.GoodMapped => "good",
				JudgementMap.MissMapped => "miss",
				_ => null,
			};
		}
	}
	
}