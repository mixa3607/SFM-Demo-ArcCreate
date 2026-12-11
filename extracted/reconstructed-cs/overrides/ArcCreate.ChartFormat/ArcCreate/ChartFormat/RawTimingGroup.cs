using System.Collections.Generic;
using ArcCreate.Utility.Parser;

namespace ArcCreate.ChartFormat;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-05-13-284Z-04581cd0", Notes = 0)]
public class RawTimingGroup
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

	public bool IgnoreMirror { get; set; }

	public bool Autoplay { get; set; }

	public Dictionary<JudgementMap, JudgementMap> JudgementMaps { get; set; }

	public float ArcResolution { get; set; }

	public float DropRate { get; set; }

	public float AngleX { get; set; }

	public float AngleY { get; set; }

	public float JudgementSizeX { get; set; }

	public float JudgementSizeY { get; set; }

	public float JudgementOffsetX { get; set; }

	public float JudgementOffsetY { get; set; }

	public float JudgementOffsetZ { get; set; }

	public bool SloppyJudgement { get; set; }

	public bool EarlyJudgement { get; set; }

	public SideOverride Side { get; set; }

	public string File { get; set; }

	public bool Editable { get; set; }

	public static Result<RawTimingGroup, ChartError> Parse(string def, int lineNumber = 0)
	{
		RawTimingGroup rawTimingGroup = new RawTimingGroup();
		if (def == "")
		{
			return rawTimingGroup;
		}
		string lineContent = def + ",";
		StringParser stringParser = new StringParser(lineContent);
		while (!stringParser.HasEnded)
		{
			Result<TextSpan<string>, ParsingError> result = stringParser.ReadString(",");
			if (!result.TryUnwrap(out var value, out var error))
			{
				return ChartError.Parsing(lineContent, lineNumber, RawEventType.TimingGroup, error);
			}
			string property = ((string)value).Trim();
			if (property.Contains("="))
			{
				string[] pair = property.Split('=');
				string rawValue = pair[1];
				string key = pair[0].ToLower();
				switch (key)
				{
				case "max":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.Max);
					continue;
				case "goodlate":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.GoodLate);
					continue;
				case "good":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.GoodEarly, JudgementMap.GoodLate);
					continue;
				case "judgeoffsety":
					rawTimingGroup.JudgementOffsetY = (Evaluator.TryFloat(rawValue, out var judgeOffsetY) ? judgeOffsetY : 1f);
					continue;
				case "judgeoffsetx":
					rawTimingGroup.JudgementOffsetX = (Evaluator.TryFloat(rawValue, out var judgeOffsetX) ? judgeOffsetX : 1f);
					continue;
				case "arcresolution":
				{
					bool parsed = Evaluator.TryFloat(rawValue, out var arcResolution);
					float clamped;
					if (arcResolution < 0.1f)
					{
						clamped = 0.1f;
					}
					else if (arcResolution > 10f)
					{
						clamped = 10f;
					}
					else
					{
						clamped = arcResolution;
					}
					if (!parsed)
					{
						clamped = 1f;
					}
					rawTimingGroup.ArcResolution = clamped;
					continue;
				}
				case "missearly":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.MissEarly);
					continue;
				case "judgeoffsetz":
					rawTimingGroup.JudgementOffsetZ = (Evaluator.TryFloat(rawValue, out var judgeOffsetZ) ? judgeOffsetZ : 1f);
					continue;
				case "perfectearly":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.PerfectEarly);
					continue;
				case "name":
					rawTimingGroup.Name = rawValue.Trim('"');
					continue;
				case "judgesizex":
					rawTimingGroup.JudgementSizeX = (Evaluator.TryFloat(rawValue, out var judgeSizeX) ? judgeSizeX : 1f);
					continue;
				case "miss":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.MissEarly, JudgementMap.MissLate);
					continue;
				case "perfect":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.PerfectEarly, JudgementMap.PerfectLate);
					continue;
				case "droprate":
					rawTimingGroup.DropRate = (Evaluator.TryFloat(rawValue, out var dropRate) ? dropRate : 0f);
					continue;
				case "judgesizey":
					rawTimingGroup.JudgementSizeY = (Evaluator.TryFloat(rawValue, out var judgeSizeY) ? judgeSizeY : 1f);
					continue;
				case "goodearly":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.GoodEarly);
					continue;
				case "anglex":
					rawTimingGroup.AngleX = (Evaluator.TryFloat(rawValue, out var angleX) ? angleX : 0f);
					continue;
				case "angley":
					rawTimingGroup.AngleY = (Evaluator.TryFloat(rawValue, out var angleY) ? angleY : 0f);
					continue;
				case "perfectlate":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.PerfectLate);
					continue;
				case "misslate":
					AddRemapRules(rawTimingGroup, rawValue, JudgementMap.MissLate);
					continue;
				}
			}
			else
			{
				string flag = property.ToLower();
				switch (flag)
				{
				case "nohead":
					rawTimingGroup.NoHead = true;
					continue;
				case "light":
					rawTimingGroup.Side = SideOverride.Light;
					continue;
				case "earlyjudge":
					rawTimingGroup.EarlyJudgement = true;
					continue;
				case "noarccap":
					rawTimingGroup.NoArcCap = true;
					continue;
				case "conflict":
					rawTimingGroup.Side = SideOverride.Conflict;
					continue;
				case "noheightindicator":
					rawTimingGroup.NoHeightIndicator = true;
					continue;
				case "noshadow":
					rawTimingGroup.NoShadow = true;
					continue;
				case "fadingholds":
					rawTimingGroup.FadingHolds = true;
					continue;
				case "ignoremirror":
					rawTimingGroup.IgnoreMirror = true;
					continue;
				case "noinput":
					rawTimingGroup.NoInput = true;
					continue;
				case "noclip":
					rawTimingGroup.NoClip = true;
					continue;
				case "autoplay":
					rawTimingGroup.Autoplay = true;
					continue;
				case "noconnection":
					rawTimingGroup.NoConnection = true;
					continue;
				case "sloppyjudge":
					rawTimingGroup.SloppyJudgement = true;
					continue;
				}
			}
			return ChartError.Property(lineContent, lineNumber, RawEventType.TimingGroup, Option<int>.Some(value.StartPos), Option<int>.Some(value.Length), ChartError.Kind.TimingGroupPropertiesInvalid);
		}
		return rawTimingGroup;
	}

	public override string ToString()
	{
		return string.Join(",", GetPropertyStrings(true));
	}

	public string ToStringWithoutName()
	{
		return string.Join(",", GetPropertyStrings(false));
	}

	private static bool TryGetJudgement(string mapTo, out JudgementMap result)
	{
		switch (mapTo)
		{
		case "missearly":
			result = JudgementMap.MissEarly;
			return true;
		case "goodearly":
			result = JudgementMap.GoodEarly;
			return true;
		case "perfectearly":
			result = JudgementMap.PerfectEarly;
			return true;
		case "max":
			result = JudgementMap.Max;
			return true;
		case "perfectlate":
			result = JudgementMap.PerfectLate;
			return true;
		case "goodlate":
			result = JudgementMap.GoodLate;
			return true;
		case "misslate":
			result = JudgementMap.MissLate;
			return true;
		case "perfect":
			result = JudgementMap.PerfectMapped;
			return true;
		case "good":
			result = JudgementMap.GoodMapped;
			return true;
		case "miss":
			result = JudgementMap.MissMapped;
			return true;
		default:
			result = JudgementMap.MissEarly;
			return false;
		}
	}

	private static void AddRemapRules(RawTimingGroup tg, string value, params JudgementMap[] fromJudgements)
	{
		string mapTo = value.Trim('"').ToLower();
		if (TryGetJudgement(mapTo, out var result) && fromJudgements.Length > 0)
		{
			for (int i = 0; i < fromJudgements.Length; i++)
			{
				tg.JudgementMaps.Add(fromJudgements[i], result);
			}
		}
	}

	private List<string> GetPropertyStrings(bool withName)
	{
		List<string> list = new List<string>();
		if (withName && !string.IsNullOrEmpty(Name))
		{
			list.Add("name=\"" + Name + "\"");
		}
		if (NoInput)
		{
			list.Add("noinput");
		}
		if (NoClip)
		{
			list.Add("noclip");
		}
		if (NoHeightIndicator)
		{
			list.Add("noheightindicator");
		}
		if (NoHead)
		{
			list.Add("nohead");
		}
		if (NoShadow)
		{
			list.Add("noshadow");
		}
		if (NoArcCap)
		{
			list.Add("noarccap");
		}
		if (FadingHolds)
		{
			list.Add("fadingholds");
		}
		if (IgnoreMirror)
		{
			list.Add("ignoremirror");
		}
		if (SloppyJudgement)
		{
			list.Add("sloppyjudge");
		}
		if (EarlyJudgement)
		{
			list.Add("earlyjudge");
		}
		if (Autoplay)
		{
			list.Add("autoplay");
		}
		if (NoConnection)
		{
			list.Add("noconnection");
		}
		if (JudgementMaps.TryGetValue(JudgementMap.Max, out var max))
		{
			list.Add("max=" + GetStringFrom(max));
		}
		if (JudgementMaps.TryGetValue(JudgementMap.PerfectEarly, out var perfectEarly) && JudgementMaps.TryGetValue(JudgementMap.PerfectLate, out var perfectLate) && perfectEarly == perfectLate)
		{
			list.Add("perfect=" + GetStringFrom(perfectEarly));
		}
		else
		{
			if (JudgementMaps.TryGetValue(JudgementMap.PerfectEarly, out var perfectEarlyOnly))
			{
				list.Add("perfectearly=" + GetStringFrom(perfectEarlyOnly));
			}
			if (JudgementMaps.TryGetValue(JudgementMap.PerfectLate, out var perfectLateOnly))
			{
				list.Add("perfectlate=" + GetStringFrom(perfectLateOnly));
			}
		}
		if (JudgementMaps.TryGetValue(JudgementMap.GoodEarly, out var goodEarly) && JudgementMaps.TryGetValue(JudgementMap.GoodLate, out var goodLate) && goodEarly == goodLate)
		{
			list.Add("good=" + GetStringFrom(goodEarly));
		}
		else
		{
			if (JudgementMaps.TryGetValue(JudgementMap.GoodEarly, out var goodEarlyOnly))
			{
				list.Add("goodearly=" + GetStringFrom(goodEarlyOnly));
			}
			if (JudgementMaps.TryGetValue(JudgementMap.GoodLate, out var goodLateOnly))
			{
				list.Add("goodlate=" + GetStringFrom(goodLateOnly));
			}
		}
		if (JudgementMaps.TryGetValue(JudgementMap.MissEarly, out var missEarly) && JudgementMaps.TryGetValue(JudgementMap.MissLate, out var missLate) && missEarly == missLate)
		{
			list.Add("miss=" + GetStringFrom(missEarly));
		}
		else
		{
			if (JudgementMaps.TryGetValue(JudgementMap.MissEarly, out var missEarlyOnly))
			{
				list.Add("missearly=" + GetStringFrom(missEarlyOnly));
			}
			if (JudgementMaps.TryGetValue(JudgementMap.MissLate, out var missLateOnly))
			{
				list.Add("misslate=" + GetStringFrom(missLateOnly));
			}
		}
		if (AngleX != 0f)
		{
			list.Add(string.Format("anglex={0:f2}", AngleX));
		}
		if (AngleY != 0f)
		{
			list.Add(string.Format("angley={0:f2}", AngleY));
		}
		if (ArcResolution != 1f)
		{
			list.Add(string.Format("arcresolution={0:f1}", ArcResolution));
		}
		if (!float.IsNaN(DropRate))
		{
			list.Add(string.Format("droprate={0:f1}", DropRate));
		}
		if (JudgementOffsetX != 0f)
		{
			list.Add(string.Format("judgeoffsetx={0:f1}", JudgementOffsetX));
		}
		if (JudgementOffsetY != 0f)
		{
			list.Add(string.Format("judgeoffsety={0:f1}", JudgementOffsetY));
		}
		if (JudgementOffsetZ != 0f)
		{
			list.Add(string.Format("judgeoffsetz={0:f1}", JudgementOffsetZ));
		}
		if (JudgementSizeX != 1f)
		{
			list.Add(string.Format("judgesizex={0:f1}", JudgementSizeX));
		}
		if (JudgementSizeY != 1f)
		{
			list.Add(string.Format("judgesizey={0:f1}", JudgementSizeY));
		}
		if (Side != SideOverride.None)
		{
			list.Add((Side == SideOverride.Light) ? "light" : "conflict");
		}
		return list;
	}

	private string GetStringFrom(JudgementMap j)
	{
		switch (j)
		{
		case JudgementMap.MissEarly:
			return "missearly";
		case JudgementMap.GoodEarly:
			return "goodearly";
		case JudgementMap.PerfectEarly:
			return "perfectearly";
		case JudgementMap.Max:
			return "max";
		case JudgementMap.PerfectLate:
			return "perfectlate";
		case JudgementMap.GoodLate:
			return "goodlate";
		case JudgementMap.MissLate:
			return "misslate";
		case JudgementMap.PerfectMapped:
			return "perfect";
		case JudgementMap.GoodMapped:
			return "good";
		case JudgementMap.MissMapped:
			return "miss";
		default:
			return j.ToString().ToLower();
		}
	}

	public RawTimingGroup()
	{
		JudgementMaps = new Dictionary<JudgementMap, JudgementMap>();
		ArcResolution = 1f;
		DropRate = float.NaN;
		JudgementSizeX = 1f;
		JudgementSizeY = 1f;
		File = "";
		Editable = true;
	}
}
