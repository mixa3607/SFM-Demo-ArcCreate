using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Components;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ArcCreate.Compose.Editing
{
	/// <summary>Note-creation palette that switches Values.CreateNoteMode and applies arc color/type edits to the current modify-target arcs, recording them as a single history command.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("NotePallete")]
	public class NotePallete : MonoBehaviour
	{
		public class RequirePalleteAttribute : ContextRequirementAttribute
		{
			public override bool CheckRequirement()
			{
				return Values.CreateNoteMode.Value != CreateNoteMode.Idle;
			}
		}
	
		[Header("Palette")]
		[SerializeField]
		private NoteCreation noteCreation;
	
		[SerializeField]
		private Button tapButton;
	
		[SerializeField]
		private Button holdButton;
	
		[SerializeField]
		private Button arcButton;
	
		[SerializeField]
		private Button traceButton;
	
		[SerializeField]
		private Button arctapButton;
	
		[SerializeField]
		private Button idleButton;
	
		[Header("Highlights")]
		[SerializeField]
		private GameObject tapButtonHighlight;
	
		[SerializeField]
		private GameObject holdButtonHighlight;
	
		[SerializeField]
		private GameObject arcButtonHighlight;
	
		[SerializeField]
		private GameObject traceButtonHighlight;
	
		[SerializeField]
		private GameObject arctapButtonHighlight;
	
		[SerializeField]
		private GameObject idleButtonHighlight;
	
		[Header("Arcs")]
		[SerializeField]
		private ArcTypeSelector arcTypeSelector;
	
		[SerializeField]
		private ArcColorSelector arcColorSelector;
	
		[SerializeField]
		private Image arcImage;
	
		[SerializeField]
		[Header("Tools")]
		private Button toggleGridButton;
	
		[SerializeField]
		private TMP_Text toggleGridText;
	
		[SerializeField]
		private GameObject showGridIcon;
	
		[SerializeField]
		private GameObject hideGridIcon;
	
		[SerializeField]
		private Button measurerButton;
	
		[SerializeField]
		private Button rangeSelectButton;
	
		/// <summary>Remembers whether the Arc keybind toggles into Arc mode (true) or Trace mode (false) while no arcs are selected.</summary>
		private bool creatingArc = true;
	
		[SubAction("Green", false, new string[] { "3" })]
		[EditorAction("Arc", false, new string[] { "a" })]
		[RequireGameplayLoaded]
		[SubAction("ConfirmColor", false, new string[] { "<u-a>" })]
		[SubAction("Blue", false, new string[] { "1" })]
		[SubAction("Red", false, new string[] { "2" })]
		[KeybindHint(null, Priority = 5002)]
		[KeybindHint("ConfirmColor", Exclude = true)]
		[KeybindHint("Blue", Priority = 5012)]
		[KeybindHint("Red", Priority = 5011)]
		[KeybindHint("Green", Priority = 5010)]
		public UniTask SwitchToArc(EditorAction action)
		{
			return ArcAction(action, creatingArc);
		}
	
		[KeybindHint("Blue", Priority = 5012)]
		[KeybindHint("Red", Priority = 5011)]
		[SubAction("Red", false, new string[] { "2" })]
		[KeybindHint("ConfirmColor", Exclude = true)]
		[KeybindHint("Green", Priority = 5010)]
		[KeybindHint(null, Priority = 5001)]
		[EditorAction("ArcAlt", false, new string[] { "<a-a>" })]
		[SubAction("Blue", false, new string[] { "1" })]
		[SubAction("ConfirmColor", false, new string[] { "<u-a>" })]
		[RequireGameplayLoaded]
		[SubAction("Green", false, new string[] { "3" })]
		public UniTask SwitchToArcAlt(EditorAction action)
		{
			bool shouldCreateArc = !creatingArc;
			return ArcAction(action, shouldCreateArc);
		}
	
		/// <summary>Enters Arc or Trace mode, then waits for the Blue/Red/Green color subactions until the ConfirmColor subaction is executed.</summary>
		public async UniTask ArcAction(EditorAction action, bool creatingArc)
		{
			SubAction blue = action.GetSubAction("Blue");
			SubAction red = action.GetSubAction("Red");
			SubAction green = action.GetSubAction("Green");
			SubAction confirmColor = action.GetSubAction("ConfirmColor");
	
			if (creatingArc)
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Arc;
			}
			else
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Trace;
			}
	
			while (!confirmColor.WasExecuted)
			{
				if (blue.WasExecuted)
				{
					Values.CreateArcColorMode.Value = 0;
				}
				if (red.WasExecuted)
				{
					Values.CreateArcColorMode.Value = 1;
				}
				if (green.WasExecuted)
				{
					Values.CreateArcColorMode.Value = 2;
				}
				await UniTask.NextFrame();
			}
		}
	
		[RequireGameplayLoaded]
		[EditorAction("Sky", false, new string[] { "s" })]
		[KeybindHint(null, Priority = 5003)]
		public void SwitchToSky()
		{
			Values.CreateNoteMode.Value = CreateNoteMode.ArcTap;
		}
	
		[RequireGameplayLoaded]
		[KeybindHint(null, Priority = 5005)]
		[EditorAction("Tap", false, new string[] { "z" })]
		public void SwitchToTap()
		{
			Values.CreateNoteMode.Value = CreateNoteMode.Tap;
		}
	
		[EditorAction("Hold", false, new string[] { "x" })]
		[KeybindHint(null, Priority = 5004)]
		[RequireGameplayLoaded]
		public void SwitchToHold()
		{
			Values.CreateNoteMode.Value = CreateNoteMode.Hold;
		}
	
		[KeybindHint(null, Exclude = true)]
		[EditorAction("Idle", false, new string[] { "w" })]
		[KeybindHint(null, Priority = 5006)]
		[RequirePallete]
		public void SwitchToIdle()
		{
			Values.CreateNoteMode.Value = CreateNoteMode.Idle;
		}
	
		[RequireGameplayLoaded]
		[KeybindHint(null, Exclude = true)]
		[EditorAction("SwitchArcMode", false, new string[] { "<f1>" })]
		public void SwitchArcMode()
		{
			List<Arc> modifyTargetArcs = GetModifyTargetArcs();
			if (modifyTargetArcs.Count <= 0)
			{
				creatingArc = !creatingArc;
				CreateNoteMode mode = Values.CreateNoteMode.Value;
				if (mode == CreateNoteMode.Arc)
				{
					Values.CreateNoteMode.Value = CreateNoteMode.Trace;
				}
				else if (mode == CreateNoteMode.Trace)
				{
					Values.CreateNoteMode.Value = CreateNoteMode.Arc;
				}
			}
			else
			{
				ModifyTargetArcs((Arc arc) => arc.IsTrace = !arc.IsTrace);
			}
		}
	
		[EditorAction("SwitchArcColor", false, new string[] { "<f2>" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void SwitchArcColor()
		{
			List<Arc> modifyTargetArcs = GetModifyTargetArcs();
			if (modifyTargetArcs.Count <= 0)
			{
				int color = Values.CreateArcColorMode.Value;
				if (color != 0 && color != 1)
				{
					return;
				}
				Values.CreateArcColorMode.Value = 1 - color;
			}
			else
			{
				ModifyTargetArcs((Arc a) => a.Color = 1 - a.Color, (Arc a) => a.Color == 0 || a.Color == 1);
			}
		}
	
		[EditorAction("SwitchArcType", false, new string[] { "<f3>" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void SwitchArcType()
		{
			List<Arc> modifyTargetArcs = GetModifyTargetArcs();
			if (modifyTargetArcs.Count <= 0)
			{
				Values.CreateArcTypeMode.Value = SwitchLineType(Values.CreateArcTypeMode.Value);
			}
			else
			{
				ModifyTargetArcs((Arc arc) => arc.LineType = SwitchLineType(arc.LineType));
			}
		}
	
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		[EditorAction("CycleArcType", false, new string[] { "<f4>" })]
		public void CycleArcType()
		{
			List<Arc> modifyTargetArcs = GetModifyTargetArcs();
			if (modifyTargetArcs.Count <= 0)
			{
				Values.CreateArcTypeMode.Value = CycleLineType(Values.CreateArcTypeMode.Value);
			}
			else
			{
				ModifyTargetArcs((Arc arc) => arc.LineType = CycleLineType(arc.LineType));
			}
		}
	
		[EditorAction("CycleArcTypeReversed", false, new string[] { "<f5>" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void CycleArcTypeReversed()
		{
			List<Arc> modifyTargetArcs = GetModifyTargetArcs();
			if (modifyTargetArcs.Count <= 0)
			{
				Values.CreateArcTypeMode.Value = CycleLineTypeReversed(Values.CreateArcTypeMode.Value);
			}
			else
			{
				ModifyTargetArcs((Arc arc) => arc.LineType = CycleLineTypeReversed(arc.LineType));
			}
		}
	
		[EditorAction("B", false, new string[] { "1" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void SetTypeB()
		{
			SetType(ArcLineType.B);
		}
	
		[EditorAction("S", false, new string[] { "2" })]
		[RequireGameplayLoaded]
		[KeybindHint(null, Exclude = true)]
		public void SetTypeS()
		{
			SetType(ArcLineType.S);
		}
	
		[RequireGameplayLoaded]
		[EditorAction("Si", false, new string[] { "3" })]
		[KeybindHint(null, Exclude = true)]
		public void SetTypeSi()
		{
			SetType(ArcLineType.Si);
		}
	
		[RequireGameplayLoaded]
		[EditorAction("So", false, new string[] { "4" })]
		[KeybindHint(null, Exclude = true)]
		public void SetTypeSo()
		{
			SetType(ArcLineType.So);
		}
	
		[EditorAction("SiSi", false, new string[] { "5" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void SetTypeSiSi()
		{
			SetType(ArcLineType.SiSi);
		}
	
		[EditorAction("SoSo", false, new string[] { "6" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void SetTypeSoSo()
		{
			SetType(ArcLineType.SoSo);
		}
	
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		[EditorAction("SiSo", false, new string[] { "7" })]
		public void SetTypeSiSo()
		{
			SetType(ArcLineType.SiSo);
		}
	
		[EditorAction("SoSi", false, new string[] { "8" })]
		[KeybindHint(null, Exclude = true)]
		[RequireGameplayLoaded]
		public void SetTypeSoSi()
		{
			SetType(ArcLineType.SoSi);
		}
	
		private void SetType(ArcLineType type)
		{
			List<Arc> modifyTargetArcs = GetModifyTargetArcs();
			if (modifyTargetArcs.Count > 0)
			{
				ModifyTargetArcs((Arc a) => a.LineType = type, (Arc a) => a.LineType != type);
			}
			Values.CreateArcTypeMode.Value = type;
		}
	
		private List<Arc> GetModifyTargetArcs()
		{
			IEnumerable<Note> source = NoteModifyTarget.Current ?? Services.Selection.SelectedNotes;
			return source.Where((Note note) => note is Arc).Cast<Arc>().ToList();
		}
	
		/// <summary>Applies the modifier to clones of the target arcs that satisfy the optional requirement, then pushes the resulting pair updates as one EventCommand.</summary>
		private void ModifyTargetArcs(Action<Arc> modifier, Func<Arc, bool> requirement = null)
		{
			List<(ArcEvent, ArcEvent)> updates = new List<(ArcEvent, ArcEvent)>();
			foreach (Arc arc in GetModifyTargetArcs())
			{
				if (arc == null || (requirement != null && !requirement(arc)))
				{
					continue;
				}
				Arc clone = (Arc)arc.Clone();
				modifier(clone);
				updates.Add((arc, clone));
			}
			NoteModifyTarget.MarkCurrentAsModified();
			if (updates.Count > 0)
			{
				string commandDescription = I18n.S("Compose.Notify.History.EditArc");
				EventCommand command = new EventCommand(commandDescription, null, null, updates);
				Services.History.AddCommand(command);
			}
		}
	
		private ArcLineType SwitchLineType(ArcLineType type)
		{
			return type switch
			{
				ArcLineType.S => ArcLineType.B, 
				ArcLineType.Si => ArcLineType.So, 
				ArcLineType.So => ArcLineType.Si, 
				ArcLineType.SiSi => ArcLineType.SoSo, 
				ArcLineType.SiSo => ArcLineType.SoSi, 
				ArcLineType.SoSi => ArcLineType.SiSo, 
				ArcLineType.SoSo => ArcLineType.SiSi, 
				_ => ArcLineType.S, 
			};
		}
	
		private ArcLineType CycleLineType(ArcLineType type)
		{
			return type switch
			{
				ArcLineType.S => ArcLineType.Si, 
				ArcLineType.Si => ArcLineType.So, 
				ArcLineType.So => ArcLineType.SiSi, 
				ArcLineType.SiSi => ArcLineType.SoSo, 
				ArcLineType.SiSo => ArcLineType.SoSi, 
				ArcLineType.SoSi => ArcLineType.B, 
				ArcLineType.SoSo => ArcLineType.SiSo, 
				_ => ArcLineType.S, 
			};
		}
	
		private ArcLineType CycleLineTypeReversed(ArcLineType type)
		{
			return type switch
			{
				ArcLineType.B => ArcLineType.SoSi, 
				ArcLineType.S => ArcLineType.B, 
				ArcLineType.So => ArcLineType.Si, 
				ArcLineType.SiSi => ArcLineType.So, 
				ArcLineType.SiSo => ArcLineType.SoSo, 
				ArcLineType.SoSi => ArcLineType.SiSo, 
				ArcLineType.SoSo => ArcLineType.SiSi, 
				_ => ArcLineType.S, 
			};
		}
	
		private void Awake()
		{
			tapButton.onClick.AddListener(OnTapButton);
			holdButton.onClick.AddListener(OnHoldButton);
			arcButton.onClick.AddListener(OnArcButton);
			traceButton.onClick.AddListener(OnTraceButton);
			arctapButton.onClick.AddListener(OnArcTapButton);
			idleButton.onClick.AddListener(OnIdleButton);
			arcTypeSelector.OnTypeChanged += OnArcTypeSelector;
			arcColorSelector.OnColorChanged += OnArcColorSelector;
			toggleGridButton.onClick.AddListener(OnToggleGrid);
			measurerButton.onClick.AddListener(OnMeasurer);
			rangeSelectButton.onClick.AddListener(OnRangeSelect);
			Values.CreateNoteMode.OnValueChange += UpdateModePalleteVisual;
			Values.CreateArcTypeMode.OnValueChange += UpdateArcTypeVisual;
			Values.CreateArcColorMode.OnValueChange += UpdateArcColorVisual;
			UpdateModePalleteVisual(Values.CreateNoteMode.Value);
			UpdateArcTypeVisual(Values.CreateArcTypeMode.Value);
		}
	
		private void OnDestroy()
		{
			tapButton.onClick.RemoveListener(OnTapButton);
			holdButton.onClick.RemoveListener(OnHoldButton);
			arcButton.onClick.RemoveListener(OnArcButton);
			traceButton.onClick.RemoveListener(OnTraceButton);
			arctapButton.onClick.RemoveListener(OnArcTapButton);
			idleButton.onClick.RemoveListener(OnIdleButton);
			toggleGridButton.onClick.RemoveListener(OnToggleGrid);
			measurerButton.onClick.RemoveListener(OnMeasurer);
			rangeSelectButton.onClick.RemoveListener(OnRangeSelect);
			arcTypeSelector.OnTypeChanged -= OnArcTypeSelector;
			arcColorSelector.OnColorChanged -= OnArcColorSelector;
			Values.CreateNoteMode.OnValueChange -= UpdateModePalleteVisual;
			Values.CreateArcTypeMode.OnValueChange -= UpdateArcTypeVisual;
			Values.CreateArcColorMode.OnValueChange -= UpdateArcColorVisual;
		}
	
		private void UpdateModePalleteVisual(CreateNoteMode mode)
		{
			tapButtonHighlight.SetActive(mode == CreateNoteMode.Tap);
			holdButtonHighlight.SetActive(mode == CreateNoteMode.Hold);
			arcButtonHighlight.SetActive(mode == CreateNoteMode.Arc);
			traceButtonHighlight.SetActive(mode == CreateNoteMode.Trace);
			arctapButtonHighlight.SetActive(mode == CreateNoteMode.ArcTap);
			idleButtonHighlight.SetActive(mode == CreateNoteMode.Idle);
			Services.Cursor.EnableLaneCursor = mode != CreateNoteMode.Idle;
		}
	
		private void UpdateArcTypeVisual(ArcLineType type)
		{
			arcTypeSelector.SetValueWithoutNotify(type);
		}
	
		private void UpdateArcColorVisual(int color)
		{
			arcColorSelector.SetValueWithoutNotify(color);
			arcImage.color = arcColorSelector.PreviewColor;
		}
	
		private void OnTapButton()
		{
			if (Values.CreateNoteMode.Value != CreateNoteMode.Tap)
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Tap;
			}
			else
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Idle;
			}
		}
	
		private void OnHoldButton()
		{
			if (Values.CreateNoteMode.Value != CreateNoteMode.Hold)
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Hold;
			}
			else
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Idle;
			}
		}
	
		private void OnArcButton()
		{
			if (Values.CreateNoteMode.Value != CreateNoteMode.Arc)
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Arc;
			}
			else
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Idle;
			}
		}
	
		private void OnTraceButton()
		{
			if (Values.CreateNoteMode.Value != CreateNoteMode.Trace)
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Trace;
			}
			else
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Idle;
			}
		}
	
		private void OnArcTapButton()
		{
			if (Values.CreateNoteMode.Value != CreateNoteMode.ArcTap)
			{
				Values.CreateNoteMode.Value = CreateNoteMode.ArcTap;
			}
			else
			{
				Values.CreateNoteMode.Value = CreateNoteMode.Idle;
			}
		}
	
		private void OnIdleButton()
		{
			Values.CreateNoteMode.Value = CreateNoteMode.Idle;
		}
	
		private void OnArcColorSelector(int color)
		{
			Values.CreateArcColorMode.Value = color;
		}
	
		private void OnArcTypeSelector(ArcLineType type)
		{
			Values.CreateArcTypeMode.Value = type;
		}
	
		private void OnToggleGrid()
		{
			Services.Grid.IsGridEnabled = !Services.Grid.IsGridEnabled;
			showGridIcon.SetActive(!Services.Grid.IsGridEnabled);
			hideGridIcon.SetActive(Services.Grid.IsGridEnabled);
			string key = (Services.Grid.IsGridEnabled ? "Compose.UI.Toolbox.Settings.HideGrid" : "Compose.UI.Toolbox.Settings.ShowGrid");
			toggleGridText.text = I18n.S(key);
			EventSystem.current.SetSelectedGameObject(null);
		}
	
		private void OnMeasurer()
		{
			Services.Navigation.StartAction("Measure.Start");
			EventSystem.current.SetSelectedGameObject(null);
		}
	
		private void OnRangeSelect()
		{
			Services.Navigation.StartAction("Selection.RangeSelect");
			EventSystem.current.SetSelectedGameObject(null);
		}
	}
	
}