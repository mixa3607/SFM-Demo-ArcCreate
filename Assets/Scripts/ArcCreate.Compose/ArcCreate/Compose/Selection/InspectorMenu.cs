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

namespace ArcCreate.Compose.Selection
{
	/// <summary>Inspector panel that displays and edits the properties shared by the current note selection, recording every edit as an undoable history command.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Inspector")]
	public class InspectorMenu : MonoBehaviour
	{
		/// <summary>Placeholder text shown in a field when the selected notes do not share a common value.</summary>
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
	
		/// <summary>Toggles the field groups for the selection's note kinds and fills each field with the common value or the Mixed placeholder.</summary>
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
			groupField.gameObject.SetActive(selected.Any(note => !(note is ArcTap)));
			selectArcButton.gameObject.SetActive(hasArcTap);
			selectArcTapButton.gameObject.SetActive(true);
	
			timingField.text = ExtractCommonProperty<Note, int>(note => note.Timing, out int timing) ? timing.ToString() : Mixed;
			startTimingField.text = ExtractCommonProperty<LongNote, int>(longNote => longNote.Timing, out int startTiming) ? startTiming.ToString() : Mixed;
			endTimingField.text = ExtractCommonProperty<LongNote, int>(longNote => longNote.EndTiming, out int endTiming) ? endTiming.ToString() : Mixed;
	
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
				laneText = ExtractCommonProperty<Tap, float>(tap => tap.Lane, out float tapLane) ? tapLane.ToString() : Mixed;
			}
			else
			{
				laneText = ExtractCommonProperty<Hold, float>(hold => hold.Lane, out float holdLane) ? holdLane.ToString() : Mixed;
			}
	
			laneField.text = laneText;
			startXField.text = ExtractCommonProperty<Arc, float>(arc => arc.XStart, out float xStart) ? xStart.ToString() : Mixed;
			startYField.text = ExtractCommonProperty<Arc, float>(arc => arc.YStart, out float yStart) ? yStart.ToString() : Mixed;
			endXField.text = ExtractCommonProperty<Arc, float>(arc => arc.XEnd, out float xEnd) ? xEnd.ToString() : Mixed;
			endYField.text = ExtractCommonProperty<Arc, float>(arc => arc.YEnd, out float yEnd) ? yEnd.ToString() : Mixed;
			arcResField.text = ExtractCommonProperty<Arc, float>(arc => arc.ArcResolutionMultiplier, out float arcRes) ? arcRes.ToString() : Mixed;
	
			arcTypeField.SetValueWithoutNotify(ExtractCommonProperty<Arc, int>(arc => (int)arc.LineType, out int lineType) ? (ArcLineType)lineType : ArcLineType.Unknown);
			arcColorField.SetValueWithoutNotify(ExtractCommonProperty<Arc, int>(arc => arc.Color, out int color) ? color : int.MinValue);
			sfxField.text = ExtractCommonProperty<Arc, string>(arc => arc.Sfx, out string sfx) ? sfx : Mixed;
			widthField.text = ExtractCommonProperty<ArcTap, float>(arcTap => arcTap.Width, out float width) ? width.ToString() : Mixed;
	
			groupField.SetValueWithoutNotify(null);
			if (ExtractCommonProperty<Note, int>(note => note.TimingGroup, out int timingGroup))
			{
				TimingGroup tg = Services.Gameplay.Chart.GetTimingGroup(timingGroup);
				if (tg.GroupProperties.Editable)
				{
					groupField.SetValueWithoutNotify(tg);
				}
			}
	
			bool hasCommonTrace = ExtractCommonProperty<Arc, bool>(arc => arc.IsTrace, out bool isTrace);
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
	
		/// <summary>Returns whether every selected note of type NoteType yields the same extracted value, which is written to commonValue.</summary>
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
					(Note note) => note.Timing,
					(Note note, double newTiming) => note.Timing = (int)newTiming);
			}
		}
	
		private void OnStartTimingField(string value)
		{
			if (value != Mixed)
			{
				ModifyNotesFloatProperty(
					value,
					(LongNote longNote) => longNote.Timing,
					(LongNote longNote, double startTiming) => longNote.Timing = (int)startTiming,
					(LongNote longNote, double startTiming) => (longNote is Arc) ? (longNote.EndTiming >= startTiming) : (longNote.EndTiming > startTiming));
			}
		}
	
		private void OnEndTimingField(string value)
		{
			if (value != Mixed)
			{
				ModifyNotesFloatProperty(
					value,
					(LongNote longNote) => longNote.EndTiming,
					(LongNote longNote, double endTiming) => longNote.EndTiming = (int)endTiming,
					(LongNote longNote, double endTiming) => (longNote is Arc) ? (endTiming >= longNote.Timing) : (endTiming > longNote.Timing));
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
					(Arc arc) => arc.XStart,
					(Arc arc, double newX) => arc.XStart = (float)newX);
				return;
			}
	
			ModifyNotes(
				(Arc arc) => arc.XStart != x || arc.YStart != y,
				delegate(Arc arc)
				{
					arc.XStart = x;
					arc.YStart = y;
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
					(Arc arc) => arc.YStart,
					(Arc arc, double newY) => arc.YStart = (float)newY);
				return;
			}
	
			ModifyNotes(
				(Arc arc) => arc.XStart != x || arc.YStart != y,
				delegate(Arc arc)
				{
					arc.XStart = x;
					arc.YStart = y;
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
					(Arc arc) => arc.XEnd,
					(Arc arc, double newX) => arc.XEnd = (float)newX);
				return;
			}
	
			ModifyNotes(
				(Arc arc) => arc.XEnd != x || arc.YEnd != y,
				delegate(Arc arc)
				{
					arc.XEnd = x;
					arc.YEnd = y;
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
					(Arc arc) => arc.YEnd,
					(Arc arc, double newY) => arc.YEnd = (float)newY);
				return;
			}
	
			ModifyNotes(
				(Arc arc) => arc.XEnd != x || arc.YEnd != y,
				delegate(Arc arc)
				{
					arc.XEnd = x;
					arc.YEnd = y;
				});
		}
	
		private void OnArcResField(string value)
		{
			if (value != Mixed)
			{
				ModifyNotesFloatProperty(
					value,
					(Arc arc) => arc.ArcResolutionMultiplier,
					(Arc arc, double newResolution) => arc.ArcResolutionMultiplier = (float)newResolution);
			}
		}
	
		/// <summary>Parses "x,y" coordinate input, returning false when the text is not exactly two evaluable numbers.</summary>
		private bool TryParseXY(string value, out float x, out float y)
		{
			x = 0f;
			y = 0f;
			string[] parts = value.Split(',');
			if (parts.Length == 2)
			{
				string yPart = parts[1];
				bool parsed = Evaluator.TryFloat(parts[0], out x);
				if (parsed)
				{
					parsed = Evaluator.TryFloat(yPart, out y);
				}
	
				return parsed;
			}
	
			return false;
		}
	
		private void OnArcTypeField(ArcLineType type)
		{
			ModifyNotes(
				(Arc arc) => arc.LineType != type,
				(Arc arc) => arc.LineType = type);
		}
	
		private void OnArcColorField(int color)
		{
			ModifyNotes(
				(Arc arc) => arc.Color != color,
				(Arc arc) => arc.Color = color);
		}
	
		private void OnArcOrTraceButton()
		{
			ModifyNotes(
				(Arc arc) => true,
				(Arc arc) => arc.IsTrace = !arc.IsTrace);
		}
	
		private void OnSfxField(string value)
		{
			if (value != Mixed)
			{
				ModifyNotes(
					(Arc arc) => arc.Sfx != value,
					(Arc arc) => arc.Sfx = value);
			}
		}
	
		private void OnWidthField(string value)
		{
			if (value != Mixed)
			{
				ModifyNotesFloatProperty(
					value,
					(ArcTap arcTap) => arcTap.Width,
					(ArcTap arcTap, double newWidth) => arcTap.Width = (float)newWidth);
			}
		}
	
		/// <summary>Moves the selection (including the arc taps of any selected arc) into the chosen editable timing group.</summary>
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
	
		/// <summary>Applies a field value to matching notes as a constant, a relative operator (+ - * x /) or an evaluator formula using note variables.</summary>
		private void ModifyNotesFloatProperty<T>(string expression, Func<T, double> propSelector, Action<T, double> modifier, Func<T, double, bool> requirement = null, Func<T, bool> preselect = null) where T : ArcEvent
		{
			if (expression.Length >= 1 && expression[0] == '=')
			{
				string operand = expression.Substring(2);
				if (expression[1] == '+')
				{
					if (Evaluator.TryDouble(operand, out double increase) && increase != 0.0)
					{
						Func<T, bool> req = null;
						if (requirement != null)
						{
							req = (T note) => requirement(note, propSelector(note) + increase);
						}
	
						ModifyNotes(
							(T note) => preselect == null || preselect(note),
							(T note) => modifier(note, propSelector(note) + increase),
							req);
						return;
					}
				}
	
				if (expression[1] == '-')
				{
					if (Evaluator.TryDouble(operand, out double decrease) && decrease != 0.0)
					{
						Func<T, bool> req = null;
						if (requirement != null)
						{
							req = (T note) => requirement(note, propSelector(note) - decrease);
						}
	
						ModifyNotes(
							(T note) => preselect == null || preselect(note),
							(T note) => modifier(note, propSelector(note) - decrease),
							req);
						return;
					}
				}
	
				if (expression[1] == '*' || expression[1] == 'x')
				{
					if (Evaluator.TryDouble(operand, out double mult) && mult != 1.0)
					{
						Func<T, bool> req = null;
						if (requirement != null)
						{
							req = (T note) => requirement(note, propSelector(note) * mult);
						}
	
						ModifyNotes(
							(T note) => preselect == null || preselect(note),
							(T note) => modifier(note, propSelector(note) * mult),
							req);
						return;
					}
				}
	
				if (expression[1] == '/')
				{
					if (Evaluator.TryDouble(operand, out double div) && div > Mathf.Epsilon && div != 1.0)
					{
						Func<T, bool> req = null;
						if (requirement != null)
						{
							req = (T note) => requirement(note, propSelector(note) / div);
						}
	
						ModifyNotes(
							(T note) => preselect == null || preselect(note),
							(T note) => modifier(note, propSelector(note) / div),
							req);
						return;
					}
				}
	
				string formula = expression.Substring(1);
				Dictionary<string, double> vars = new Dictionary<string, double>();
				vars.Add("this", 0.0);
				PopulateVarName(typeof(T), vars);
	
				Func<T, bool> formulaRequirement = null;
				if (requirement != null)
				{
					formulaRequirement = (T note) =>
					{
						vars["this"] = propSelector(note);
						PopulateVars(note, vars);
						return requirement(note, Evaluator.Calculate(formula, vars));
					};
				}
	
				ModifyNotes(
					(T note) => preselect == null || preselect(note),
					delegate(T note)
					{
						vars["this"] = propSelector(note);
						PopulateVars(note, vars);
						modifier(note, Evaluator.Calculate(formula, vars));
					},
					formulaRequirement);
			}
			else if (Evaluator.TryDouble(expression, out double value))
			{
				Func<T, bool> req = null;
				if (requirement != null)
				{
					req = (T note) => requirement(note, value);
				}
	
				ModifyNotes(
					(T note) => (preselect == null || preselect(note)) && propSelector(note) != value,
					(T note) => modifier(note, value),
					req);
			}
		}
	
		/// <summary>Seeds the formula evaluator variables with the note's timing, group, lane, arc and width properties.</summary>
		private void PopulateVars<T>(T arcEvent, Dictionary<string, double> vars) where T : ArcEvent
		{
			vars["timing"] = arcEvent.Timing;
			vars["group"] = arcEvent.TimingGroup;
			if (arcEvent is LongNote longNote)
			{
				vars["endtiming"] = longNote.EndTiming;
			}
	
			if (arcEvent is Tap tap)
			{
				vars["lane"] = tap.Lane;
			}
	
			if (arcEvent is Hold hold)
			{
				vars["lane"] = hold.Lane;
			}
	
			if (arcEvent is Arc arc)
			{
				vars["xstart"] = arc.XStart;
				vars["xend"] = arc.XEnd;
				vars["ystart"] = arc.YStart;
				vars["yend"] = arc.YEnd;
				vars["istrace"] = arc.IsTrace ? 1 : 0;
				vars["isarc"] = arc.IsTrace ? 0 : 1;
				vars["color"] = arc.Color;
			}
	
			if (arcEvent is ArcTap arcTap)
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
	
		/// <summary>Clones each matching note, applies modifier, and pushes all changes as a single undoable EventCommand before rebuilding the inspector.</summary>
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
	
}