using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility.Parser;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Selection;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
[EditorScope("Inspector")]
public class InspectorMenu : MonoBehaviour
{
	private const string Mixed = "-";

	[SerializeField]
	private RectTransform rect;

	[SerializeField]
	private GameplayData gameplayData;

	[SerializeField]
	private GameObject timingFields;

	[SerializeField]
	private GameObject rangeTimingFields;

	[SerializeField]
	private GameObject laneFields;

	[SerializeField]
	private GameObject positionFields;

	[SerializeField]
	private GameObject arcSettingsFields;

	[SerializeField]
	private TMP_InputField timingField;

	[SerializeField]
	private TMP_InputField startTimingField;

	[SerializeField]
	private TMP_InputField endTimingField;

	[SerializeField]
	private TMP_InputField laneField;

	[SerializeField]
	private TMP_InputField startXField;

	[SerializeField]
	private TMP_InputField startYField;

	[SerializeField]
	private TMP_InputField endXField;

	[SerializeField]
	private TMP_InputField endYField;

	[SerializeField]
	private ArcTypeSelector arcTypeField;

	[SerializeField]
	private ArcColorSelector arcColorField;

	[SerializeField]
	private Button arcOrTraceButton;

	[SerializeField]
	private TMP_InputField sfxField;

	[SerializeField]
	private TMP_InputField arcResField;

	[SerializeField]
	private TMP_InputField widthField;

	[SerializeField]
	private TimingGroupField groupField;

	[SerializeField]
	private Button selectArcButton;

	[SerializeField]
	private Button selectArcTapButton;

	[SerializeField]
	private TMP_Text arcOrTraceIndicatorText;

	[SerializeField]
	private Image arcOrTraceIndicatorIcon;

	[SerializeField]
	private Sprite arcIcon;

	[SerializeField]
	private Sprite traceIcon;

	private HashSet<Note> selected;

	public bool IsCursorHovering
	{
		get
		{
			return RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, null);
		}
	}

	public void ApplySelection(HashSet<Note> selected)
	{
		this.selected = selected;
		Rebuild();
	}

	[KeybindHint(null, Exclude = true)]
	[EditorAction("AssignToGroup", false, new string[] { "<c-s-g>" })]
	[SelectionService.RequireSelection]
	public void AssignSelectedToGroup()
	{
		groupField.Open(I18n.S("Compose.Dialog.GroupPicker.AssignNotesToGroup"));
	}

	private void Rebuild()
	{
		bool hasTap = false;
		bool hasHold = false;
		bool hasArcTap = false;
		bool hasArc = false;
		bool hasTrace = false;

		foreach (Note note in selected)
		{
			hasTap |= note is Tap;
			hasHold |= note is Hold;
			hasArcTap |= note is ArcTap;
			if (note is Arc arc)
			{
				if (arc.IsTrace)
				{
					hasTrace = true;
				}
				else
				{
					hasArc = true;
				}
			}
		}

		bool onlyArcs = !hasTap && !hasHold && !hasArcTap && (hasArc || hasTrace);
		bool showWidth = hasArcTap && Settings.EnableArctapWidthEditing.Value;

		timingFields.SetActive(hasTap || hasArcTap);
		rangeTimingFields.SetActive((hasHold || hasArc || hasTrace) && !hasTap && !hasArcTap);
		laneFields.SetActive((hasTap || hasHold) && !hasArc && !hasTrace && !hasArcTap);
		positionFields.SetActive(onlyArcs);
		arcSettingsFields.SetActive(onlyArcs);
		arcResField.transform.parent.gameObject.SetActive(onlyArcs);
		widthField.gameObject.SetActive(showWidth);
		sfxField.gameObject.SetActive(onlyArcs);
		groupField.gameObject.SetActive(selected.Any(n => !(n is ArcTap)));
		selectArcButton.gameObject.SetActive(hasArcTap);
		selectArcTapButton.gameObject.SetActive(true);

		timingField.text = ExtractCommonProperty<Note, int>(n => n.Timing, out int timing) ? timing.ToString() : Mixed;
		startTimingField.text = ExtractCommonProperty<LongNote, int>(l => l.Timing, out int startTiming) ? startTiming.ToString() : Mixed;
		endTimingField.text = ExtractCommonProperty<LongNote, int>(l => l.EndTiming, out int endTiming) ? endTiming.ToString() : Mixed;

		string laneText;
		if (hasHold && hasTap)
		{
			if (ExtractCommonProperty<Tap, float>(n => n.Lane, out float tapLane) && ExtractCommonProperty<Hold, float>(n => n.Lane, out float holdLane) && tapLane == holdLane)
			{
				laneText = tapLane.ToString();
			}
			else
			{
				laneText = Mixed;
			}
		}
		else if (hasTap)
		{
			laneText = ExtractCommonProperty<Tap, float>(n => n.Lane, out float tapLane) ? tapLane.ToString() : Mixed;
		}
		else
		{
			laneText = ExtractCommonProperty<Hold, float>(n => n.Lane, out float holdLane) ? holdLane.ToString() : Mixed;
		}

		laneField.text = laneText;
		startXField.text = ExtractCommonProperty<Arc, float>(a => a.XStart, out float xStart) ? xStart.ToString() : Mixed;
		startYField.text = ExtractCommonProperty<Arc, float>(a => a.YStart, out float yStart) ? yStart.ToString() : Mixed;
		endXField.text = ExtractCommonProperty<Arc, float>(a => a.XEnd, out float xEnd) ? xEnd.ToString() : Mixed;
		endYField.text = ExtractCommonProperty<Arc, float>(a => a.YEnd, out float yEnd) ? yEnd.ToString() : Mixed;
		arcResField.text = ExtractCommonProperty<Arc, float>(a => a.ArcResolutionMultiplier, out float arcRes) ? arcRes.ToString() : Mixed;

		arcTypeField.SetValueWithoutNotify(ExtractCommonProperty<Arc, int>(a => (int)a.LineType, out int lineType) ? (ArcLineType)lineType : ArcLineType.Unknown);
		arcColorField.SetValueWithoutNotify(ExtractCommonProperty<Arc, int>(a => a.Color, out int color) ? color : int.MinValue);
		sfxField.text = ExtractCommonProperty<Arc, string>(a => a.Sfx, out string sfx) ? sfx : Mixed;
		widthField.text = ExtractCommonProperty<ArcTap, float>(n => n.Width, out float width) ? width.ToString() : Mixed;

		groupField.SetValueWithoutNotify(null);
		if (ExtractCommonProperty<Note, int>(n => n.TimingGroup, out int timingGroup))
		{
			TimingGroup tg = Services.Gameplay.Chart.GetTimingGroup(timingGroup);
			if (tg.GroupProperties.Editable)
			{
				groupField.SetValueWithoutNotify(tg);
			}
		}

		bool hasCommonTrace = ExtractCommonProperty<Arc, bool>(a => a.IsTrace, out bool isTrace);
		if (hasCommonTrace && isTrace)
		{
			arcOrTraceIndicatorText.text = I18n.S("Compose.UI.Inspector.Trace");
			arcOrTraceIndicatorIcon.sprite = traceIcon;
			arcOrTraceIndicatorIcon.color = Color.white;
		}
		else if (hasCommonTrace && !isTrace)
		{
			arcOrTraceIndicatorText.text = I18n.S("Compose.UI.Inspector.Arc");
			arcOrTraceIndicatorIcon.sprite = arcIcon;
			arcOrTraceIndicatorIcon.color = arcColorField.PreviewColor;
		}
		else
		{
			arcOrTraceIndicatorText.text = I18n.S("Compose.UI.Inspector.Mixed");
			arcOrTraceIndicatorIcon.sprite = null;
			arcOrTraceIndicatorIcon.color = Color.clear;
		}

		LayoutRebuilder.ForceRebuildLayoutImmediate(rect);
		rect.sizeDelta = new Vector2(rect.sizeDelta.x, rect.sizeDelta.y + 1f);
	}

	private bool ExtractCommonProperty<NoteType, T>(Func<NoteType, T> extractor, out T commonValue) where NoteType : Note where T : IComparable<T>
	{
		commonValue = default(T);
		bool hasValue = false;
		foreach (Note note in selected)
		{
			if (!(note is NoteType noteType))
			{
				continue;
			}

			T value = extractor(noteType);
			if (hasValue)
			{
				if (commonValue.CompareTo(value) != 0)
				{
					return false;
				}
			}
			else
			{
				commonValue = value;
				hasValue = true;
			}
		}

		return true;
	}

	private void Awake()
	{
		timingField.onEndEdit.AddListener(OnTimingField);
		startTimingField.onEndEdit.AddListener(OnStartTimingField);
		endTimingField.onEndEdit.AddListener(OnEndTimingField);
		laneField.onEndEdit.AddListener(OnLaneField);
		startXField.onEndEdit.AddListener(OnStartXField);
		startYField.onEndEdit.AddListener(OnStartYField);
		endXField.onEndEdit.AddListener(OnEndXField);
		endYField.onEndEdit.AddListener(OnEndYField);
		arcResField.onEndEdit.AddListener(OnArcResField);
		arcTypeField.OnTypeChanged += OnArcTypeField;
		arcColorField.OnColorChanged += OnArcColorField;
		arcOrTraceButton.onClick.AddListener(OnArcOrTraceButton);
		sfxField.onEndEdit.AddListener(OnSfxField);
		widthField.onEndEdit.AddListener(OnWidthField);
		groupField.OnValueChanged += OnGroupField;
		selectArcButton.onClick.AddListener(OnSelectArcButton);
		selectArcTapButton.onClick.AddListener(OnSelectArcTapButton);
		gameplayData.OnChartEdit += Rebuild;
	}

	private void OnDestroy()
	{
		timingField.onEndEdit.RemoveListener(OnTimingField);
		startTimingField.onEndEdit.RemoveListener(OnStartTimingField);
		endTimingField.onEndEdit.RemoveListener(OnEndTimingField);
		laneField.onEndEdit.RemoveListener(OnLaneField);
		startXField.onEndEdit.RemoveListener(OnStartXField);
		startYField.onEndEdit.RemoveListener(OnStartYField);
		endXField.onEndEdit.RemoveListener(OnEndXField);
		endYField.onEndEdit.RemoveListener(OnEndYField);
		arcResField.onEndEdit.RemoveListener(OnArcResField);
		arcTypeField.OnTypeChanged -= OnArcTypeField;
		arcColorField.OnColorChanged -= OnArcColorField;
		arcOrTraceButton.onClick.RemoveListener(OnArcOrTraceButton);
		sfxField.onEndEdit.RemoveListener(OnSfxField);
		widthField.onEndEdit.RemoveListener(OnWidthField);
		groupField.OnValueChanged -= OnGroupField;
		selectArcButton.onClick.RemoveListener(OnSelectArcButton);
		selectArcTapButton.onClick.RemoveListener(OnSelectArcTapButton);
		gameplayData.OnChartEdit -= Rebuild;
	}

	private void OnTimingField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotesFloatProperty(
				value,
				(Note n) => n.Timing,
				(Note n, double v) => n.Timing = (int)v);
		}
	}

	private void OnStartTimingField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotesFloatProperty(
				value,
				(LongNote l) => l.Timing,
				(LongNote l, double startTiming) => l.Timing = (int)startTiming,
				(LongNote l, double startTiming) => (l is Arc) ? (l.EndTiming >= startTiming) : (l.EndTiming > startTiming));
		}
	}

	private void OnEndTimingField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotesFloatProperty(
				value,
				(LongNote l) => l.EndTiming,
				(LongNote l, double endTiming) => l.EndTiming = (int)endTiming,
				(LongNote l, double endTiming) => (l is Arc) ? (endTiming >= l.Timing) : (endTiming > l.Timing));
		}
	}

	private void OnLaneField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotesFloatProperty(
				value,
				(Note ev) => (ev is Tap tap) ? ((double)tap.Lane) : ((ev is Hold hold) ? ((double)hold.Lane) : (-1.0)),
				delegate(Note ev, double lane)
				{
					if (ev is Tap tap)
					{
						tap.Lane = (float)lane;
					}
					else if (ev is Hold hold)
					{
						hold.Lane = (float)lane;
					}
				},
				null,
				(Note ev) => ev is Tap || ev is Hold);
		}
	}

	private void OnStartXField(string value)
	{
		if (value == Mixed)
		{
			return;
		}

		if (!TryParseXY(value, out float x, out float y))
		{
			ModifyNotesFloatProperty(
				value,
				(Arc a) => a.XStart,
				(Arc a, double v) => a.XStart = (float)v);
			return;
		}

		ModifyNotes(
			(Arc a) => a.XStart != x || a.YStart != y,
			delegate(Arc a)
			{
				a.XStart = x;
				a.YStart = y;
			});
	}

	private void OnStartYField(string value)
	{
		if (value == Mixed)
		{
			return;
		}

		if (!TryParseXY(value, out float x, out float y))
		{
			ModifyNotesFloatProperty(
				value,
				(Arc a) => a.YStart,
				(Arc a, double v) => a.YStart = (float)v);
			return;
		}

		ModifyNotes(
			(Arc a) => a.XStart != x || a.YStart != y,
			delegate(Arc a)
			{
				a.XStart = x;
				a.YStart = y;
			});
	}

	private void OnEndXField(string value)
	{
		if (value == Mixed)
		{
			return;
		}

		if (!TryParseXY(value, out float x, out float y))
		{
			ModifyNotesFloatProperty(
				value,
				(Arc a) => a.XEnd,
				(Arc a, double v) => a.XEnd = (float)v);
			return;
		}

		ModifyNotes(
			(Arc a) => a.XEnd != x || a.YEnd != y,
			delegate(Arc a)
			{
				a.XEnd = x;
				a.YEnd = y;
			});
	}

	private void OnEndYField(string value)
	{
		if (value == Mixed)
		{
			return;
		}

		if (!TryParseXY(value, out float x, out float y))
		{
			ModifyNotesFloatProperty(
				value,
				(Arc a) => a.YEnd,
				(Arc a, double v) => a.YEnd = (float)v);
			return;
		}

		ModifyNotes(
			(Arc a) => a.XEnd != x || a.YEnd != y,
			delegate(Arc a)
			{
				a.XEnd = x;
				a.YEnd = y;
			});
	}

	private void OnArcResField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotesFloatProperty(
				value,
				(Arc a) => a.ArcResolutionMultiplier,
				(Arc a, double v) => a.ArcResolutionMultiplier = (float)v);
		}
	}

	private bool TryParseXY(string value, out float x, out float y)
	{
		x = 0f;
		y = 0f;
		string[] array = value.Split(',');
		if (array.Length == 2)
		{
			string str = array[1];
			bool flag = Evaluator.TryFloat(array[0], out x);
			if (flag)
			{
				flag = Evaluator.TryFloat(str, out y);
			}

			return flag;
		}

		return false;
	}

	private void OnArcTypeField(ArcLineType type)
	{
		ModifyNotes(
			(Arc a) => a.LineType != type,
			(Arc a) => a.LineType = type);
	}

	private void OnArcColorField(int c)
	{
		ModifyNotes(
			(Arc a) => a.Color != c,
			(Arc a) => a.Color = c);
	}

	private void OnArcOrTraceButton()
	{
		ModifyNotes(
			(Arc a) => true,
			(Arc a) => a.IsTrace = !a.IsTrace);
	}

	private void OnSfxField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotes(
				(Arc a) => a.Sfx != value,
				(Arc a) => a.Sfx = value);
		}
	}

	private void OnWidthField(string value)
	{
		if (value != Mixed)
		{
			ModifyNotesFloatProperty(
				value,
				(ArcTap n) => n.Width,
				(ArcTap n, double w) => n.Width = (float)w);
		}
	}

	private void OnGroupField(TimingGroup tg)
	{
		if (tg.GroupProperties.Editable)
		{
			HashSet<Note> customList = new HashSet<Note>();
			foreach (Note note in selected)
			{
				if (note is Arc arc)
				{
					foreach (ArcTap at in Services.Gameplay.Chart.GetAll<ArcTap>().Where(at => at.Arc == arc))
					{
						customList.Add(at);
					}
				}
				else if (note is ArcTap)
				{
					continue;
				}

				customList.Add(note);
			}

			ModifyNotes(
				(Note ev) => ev.TimingGroup != tg.GroupNumber,
				(Note ev) => ev.TimingGroup = tg.GroupNumber,
				null,
				customList);
		}

		groupField.SetValueWithoutNotify(selected.First().TimingGroupInstance);
	}

	private void ModifyNotesFloatProperty<T>(string str, Func<T, double> propSelector, Action<T, double> modifier, Func<T, double, bool> requirement = null, Func<T, bool> preselect = null) where T : ArcEvent
	{
		if (str.Length >= 1 && str[0] == '=')
		{
			string operand = str.Substring(2);
			if (str[1] == '+')
			{
				if (Evaluator.TryDouble(operand, out double increase) && increase != 0.0)
				{
					Func<T, bool> req = null;
					if (requirement != null)
					{
						req = (T n) => requirement(n, propSelector(n) + increase);
					}

					ModifyNotes(
						(T n) => preselect == null || preselect(n),
						(T n) => modifier(n, propSelector(n) + increase),
						req);
					return;
				}
			}

			if (str[1] == '-')
			{
				if (Evaluator.TryDouble(operand, out double decrease) && decrease != 0.0)
				{
					Func<T, bool> req = null;
					if (requirement != null)
					{
						req = (T n) => requirement(n, propSelector(n) - decrease);
					}

					ModifyNotes(
						(T n) => preselect == null || preselect(n),
						(T n) => modifier(n, propSelector(n) - decrease),
						req);
					return;
				}
			}

			if (str[1] == '*' || str[1] == 'x')
			{
				if (Evaluator.TryDouble(operand, out double mult) && mult != 1.0)
				{
					Func<T, bool> req = null;
					if (requirement != null)
					{
						req = (T n) => requirement(n, propSelector(n) * mult);
					}

					ModifyNotes(
						(T n) => preselect == null || preselect(n),
						(T n) => modifier(n, propSelector(n) * mult),
						req);
					return;
				}
			}

			if (str[1] == '/')
			{
				if (Evaluator.TryDouble(operand, out double div) && div > Mathf.Epsilon && div != 1.0)
				{
					Func<T, bool> req = null;
					if (requirement != null)
					{
						req = (T n) => requirement(n, propSelector(n) / div);
					}

					ModifyNotes(
						(T n) => preselect == null || preselect(n),
						(T n) => modifier(n, propSelector(n) / div),
						req);
					return;
				}
			}

			string formula = str.Substring(1);
			Dictionary<string, double> vars = new Dictionary<string, double>();
			vars.Add("this", 0.0);
			PopulateVarName(typeof(T), vars);

			Func<T, bool> formulaRequirement = null;
			if (requirement != null)
			{
				formulaRequirement = (T n) =>
				{
					vars["this"] = propSelector(n);
					PopulateVars(n, vars);
					return requirement(n, Evaluator.Calculate(formula, vars));
				};
			}

			ModifyNotes(
				(T n) => preselect == null || preselect(n),
				delegate(T n)
				{
					vars["this"] = propSelector(n);
					PopulateVars(n, vars);
					modifier(n, Evaluator.Calculate(formula, vars));
				},
				formulaRequirement);
		}
		else if (Evaluator.TryDouble(str, out double value))
		{
			Func<T, bool> req = null;
			if (requirement != null)
			{
				req = (T n) => requirement(n, value);
			}

			ModifyNotes(
				(T n) => (preselect == null || preselect(n)) && propSelector(n) != value,
				(T n) => modifier(n, value),
				req);
		}
	}

	private void PopulateVars<T>(T n, Dictionary<string, double> vars) where T : ArcEvent
	{
		vars["timing"] = n.Timing;
		vars["group"] = n.TimingGroup;
		if (n is LongNote longNote)
		{
			vars["endtiming"] = longNote.EndTiming;
		}

		if (n is Tap tap)
		{
			vars["lane"] = tap.Lane;
		}

		if (n is Hold hold)
		{
			vars["lane"] = hold.Lane;
		}

		if (n is Arc arc)
		{
			vars["xstart"] = arc.XStart;
			vars["xend"] = arc.XEnd;
			vars["ystart"] = arc.YStart;
			vars["yend"] = arc.YEnd;
			vars["istrace"] = arc.IsTrace ? 1 : 0;
			vars["isarc"] = arc.IsTrace ? 0 : 1;
			vars["color"] = arc.Color;
		}

		if (n is ArcTap arcTap)
		{
			vars["width"] = arcTap.Width;
		}
	}

	private void PopulateVarName(Type type, Dictionary<string, double> vars)
	{
		if (typeof(ArcEvent).IsAssignableFrom(type))
		{
			vars.Add("timing", 0.0);
			vars.Add("group", 0.0);
		}

		if (typeof(LongNote).IsAssignableFrom(type))
		{
			vars.Add("endtiming", 0.0);
		}

		if (typeof(Tap).IsAssignableFrom(type))
		{
			vars.Add("lane", 0.0);
		}

		if (typeof(Hold).IsAssignableFrom(type))
		{
			vars.Add("lane", 0.0);
		}

		if (typeof(Arc).IsAssignableFrom(type))
		{
			vars.Add("xstart", 0.0);
			vars.Add("xend", 0.0);
			vars.Add("ystart", 0.0);
			vars.Add("yend", 0.0);
			vars.Add("istrace", 0.0);
			vars.Add("color", 0.0);
		}

		if (typeof(ArcTap).IsAssignableFrom(type))
		{
			vars.Add("width", 0.0);
		}
	}

	private void ModifyNotes<T>(Func<T, bool> include, Action<T> modifier, Func<T, bool> requirement = null, HashSet<Note> customList = null) where T : ArcEvent
	{
		List<(ArcEvent, ArcEvent)> update = new List<(ArcEvent, ArcEvent)>();
		HashSet<Note> notes = customList ?? selected;
		foreach (Note note in notes)
		{
			if (!(note is T arcEvent) || !include(arcEvent))
			{
				continue;
			}

			if (requirement != null && !requirement(arcEvent))
			{
				Rebuild();
				Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Inspector.InvalidParameter"));
				return;
			}

			ArcEvent newValues = note.Clone();
			modifier((T)newValues);
			update.Add((note, newValues));
		}

		if (update.Count > 0)
		{
			Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.EditValue"), null, null, update));
		}

		Rebuild();
	}

	private void OnSelectArcButton()
	{
		HashSet<Note> arcs = new HashSet<Note>();
		foreach (Note note in selected)
		{
			if (note is ArcTap arcTap)
			{
				arcs.Add(arcTap.Arc);
			}
		}

		Services.Selection.SetSelection(arcs);
	}

	private void OnSelectArcTapButton()
	{
		HashSet<Note> arcTaps = new HashSet<Note>();
		foreach (Note note in selected)
		{
			if (note is Arc arc)
			{
				foreach (ArcTap at in Services.Gameplay.Chart.GetAll<ArcTap>().Where(at => at.Arc == arc))
				{
					arcTaps.Add(at);
				}
			}
		}

		Services.Selection.SetSelection(arcTaps);
	}
}
