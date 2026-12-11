using System;
using ArcCreate.Compose.Navigation;
using ArcCreate.Gameplay;
using ArcCreate.Utility.Parser;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Editor-scoped service that enables and drives the timing and vertical grids, persisting per-slot settings through GridSettings.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Grid")]
	public class GridService : MonoBehaviour, IGridService
	{
		[SerializeField]
		private TimingGrid timingGrid;
	
		[SerializeField]
		private VerticalGrid verticalGrid;
	
		/// <summary>Dropdown selecting one of the ten GridSettings slots whose values are loaded into the grid UI.</summary>
		[SerializeField]
		private TMP_Dropdown gridSlotDropdown;
	
		[SerializeField]
		private CanvasGroup canvasGroup;
	
		[SerializeField]
		private Toggle useDefaultToggle;
	
		[SerializeField]
		private TMP_InputField fromLaneField;
	
		[SerializeField]
		private TMP_InputField toLaneField;
	
		[SerializeField]
		private Toggle scaleGridToggle;
	
		[SerializeField]
		private TMP_InputField scriptField;
	
		private bool isGridEnabled;
	
		public bool IsGridEnabled
		{
			get
			{
				return isGridEnabled;
			}
			set
			{
				isGridEnabled = value;
				timingGrid.SetGridEnabled(value);
				verticalGrid.SetGridEnabled(value);
			}
		}
	
		private string DefaultGridScript => I18n.S("Compose.Grid.DefaultScript");
	
		public int MoveTimingBackward(int sourceTiming)
		{
			return timingGrid.MoveTimingBackward(sourceTiming);
		}
	
		public int MoveTimingForward(int sourceTiming)
		{
			return timingGrid.MoveTimingForward(sourceTiming);
		}
	
		public int MoveTimingBackwardByBeat(int sourceTiming)
		{
			return timingGrid.MoveTimingBackwardByBeat(sourceTiming);
		}
	
		public int MoveTimingForwardByBeat(int sourceTiming)
		{
			return timingGrid.MoveTimingForwardByBeat(sourceTiming);
		}
	
		public int SnapTimingToGrid(int sourceTiming)
		{
			return timingGrid.SnapToTimingGrid(sourceTiming);
		}
	
		public int SnapTimingToGridIfGridIsEnabled(int sourceTiming)
		{
			if (isGridEnabled)
			{
				return timingGrid.SnapToTimingGrid(sourceTiming);
			}
			return sourceTiming;
		}
	
		public Vector2 SnapPointToGridIfEnabled(Vector2 point)
		{
			if (isGridEnabled)
			{
				return verticalGrid.SnapToVerticalGrid(point);
			}
			return point;
		}
	
		public Vector2 SnapPointToGrid(Vector2 point)
		{
			return verticalGrid.SnapToVerticalGrid(point);
		}
	
		[EditorAction("Toggle", false, new string[] { })]
		[RequireGameplayLoaded]
		public void Toggle()
		{
			IsGridEnabled = !isGridEnabled;
		}
	
		[EditorAction("ToggleSlot", false, new string[] { "g" })]
		[RequireGameplayLoaded]
		[SubAction("Confirm", false, new string[] { "<u-g>" })]
		[SubAction("Slot1", false, new string[] { "1" })]
		[SubAction("Slot2", false, new string[] { "2" })]
		[SubAction("Slot3", false, new string[] { "3" })]
		[SubAction("Slot4", false, new string[] { "4" })]
		[SubAction("Slot5", false, new string[] { "5" })]
		[SubAction("Slot6", false, new string[] { "6" })]
		[SubAction("Slot7", false, new string[] { "7" })]
		[SubAction("Slot8", false, new string[] { "8" })]
		[SubAction("Slot9", false, new string[] { "9" })]
		[SubAction("Slot0", false, new string[] { "0" })]
		[KeybindHint(null, Priority = 3000)]
		[KeybindHint("Slot0", Priority = 3000)]
		[KeybindHint("Slot1", Priority = 3009)]
		[KeybindHint("Slot2", Priority = 3008)]
		[KeybindHint("Slot3", Priority = 3007)]
		[KeybindHint("Slot4", Priority = 3006)]
		[KeybindHint("Slot5", Priority = 3005)]
		[KeybindHint("Slot6", Priority = 3004)]
		[KeybindHint("Slot7", Priority = 3003)]
		[KeybindHint("Slot8", Priority = 3002)]
		[KeybindHint("Slot9", Priority = 3001)]
		[KeybindHint("Confirm", Exclude = true)]
		public async UniTask SetSlot(EditorAction action)
		{
			SubAction stop = action.GetSubAction("Confirm");
			SubAction[] slots = new SubAction[10]
			{
				action.GetSubAction("Slot1"),
				action.GetSubAction("Slot2"),
				action.GetSubAction("Slot3"),
				action.GetSubAction("Slot4"),
				action.GetSubAction("Slot5"),
				action.GetSubAction("Slot6"),
				action.GetSubAction("Slot7"),
				action.GetSubAction("Slot8"),
				action.GetSubAction("Slot9"),
				action.GetSubAction("Slot0")
			};
			bool slotSwitched = false;
			while (!stop.WasExecuted)
			{
				for (int i = 0; i < slots.Length; i++)
				{
					if (slots[i].WasExecuted)
					{
						Settings.GridSlot.Value = i;
						slotSwitched = true;
					}
				}
				await UniTask.NextFrame();
			}
			IsGridEnabled = slotSwitched || !isGridEnabled;
		}
	
		[EditorAction("DecreaseDensity", false, new string[] { "-" })]
		[KeybindHint(null, Priority = 2999)]
		public void DecreaseGridDensity()
		{
			float density = Values.BeatlineDensity.Value;
			Values.BeatlineDensity.Value = Math.Max(density - 1f, 1f);
		}
	
		[EditorAction("IncreaseDensity", false, new string[] { "=" })]
		[KeybindHint(null, Priority = 2998)]
		public void IncreaseGridDensity()
		{
			float density = Values.BeatlineDensity.Value;
			Values.BeatlineDensity.Value = density + 1f;
		}
	
		public (float, float, float, float) GetVerticalGridBound()
		{
			return verticalGrid.GetBounds();
		}
	
		public (float, float, float, float) GetTimingGridBound()
		{
			return timingGrid.GetBounds();
		}
	
		private void LoadGridSlot(int slot)
		{
			GridSettings settings = GridSettings.GetSlot(slot);
			IVerticalGridSettings verticalSettings = settings.GetVerticalSettings(DefaultGridScript);
	
			verticalGrid.LoadGridSettings(
				verticalSettings.ColliderArea,
				verticalSettings.PanelColor,
				verticalSettings.SnapTolerance,
				verticalSettings.Lines,
				verticalSettings.Areas,
				settings.ScaleGridToSkyInput.Value);
	
			timingGrid.LoadGridSettings(settings.FromLane.Value, settings.ToLane.Value);
	
			useDefaultToggle.SetIsOnWithoutNotify(settings.UseDefaultSettings.Value);
			fromLaneField.SetTextWithoutNotify(settings.FromLane.Value.ToString());
			toLaneField.SetTextWithoutNotify(settings.ToLane.Value.ToString());
			scaleGridToggle.SetIsOnWithoutNotify(settings.ScaleGridToSkyInput.Value);
			scriptField.SetTextWithoutNotify(
				settings.UseDefaultSettings.Value
					? string.Empty
					: settings.ScriptWithFallback(DefaultGridScript));
			canvasGroup.interactable = !settings.UseDefaultSettings.Value;
		}
	
		private void Awake()
		{
			IsGridEnabled = false;
			timingGrid.Setup();
			verticalGrid.Setup();
			GridSettings.Initialize();
	
			useDefaultToggle.onValueChanged.AddListener(OnUseDefaultToggle);
			fromLaneField.onEndEdit.AddListener(OnFromLaneField);
			toLaneField.onEndEdit.AddListener(OnToLaneField);
			scaleGridToggle.onValueChanged.AddListener(OnScaleGridToggle);
			scriptField.onEndEdit.AddListener(OnScriptField);
			gridSlotDropdown.onValueChanged.AddListener(OnGridSlotDropdown);
			Settings.GridSlot.OnValueChanged.AddListener(OnSettingsGridSlot);
	
			LoadGridSlot(Settings.GridSlot.Value);
		}
	
		private void OnDestroy()
		{
			useDefaultToggle.onValueChanged.RemoveListener(OnUseDefaultToggle);
			fromLaneField.onEndEdit.RemoveListener(OnFromLaneField);
			toLaneField.onEndEdit.RemoveListener(OnToLaneField);
			scaleGridToggle.onValueChanged.RemoveListener(OnScaleGridToggle);
			scriptField.onEndEdit.RemoveListener(OnScriptField);
			gridSlotDropdown.onValueChanged.RemoveListener(OnGridSlotDropdown);
			Settings.GridSlot.OnValueChanged.RemoveListener(OnSettingsGridSlot);
		}
	
		private void OnGridSlotDropdown(int slotIndex)
		{
			Settings.GridSlot.Value = slotIndex;
		}
	
		private void OnSettingsGridSlot(int slotIndex)
		{
			LoadGridSlot(slotIndex);
			gridSlotDropdown.SetValueWithoutNotify(slotIndex);
		}
	
		private void OnUseDefaultToggle(bool value)
		{
			GridSettings.GetSlot(Settings.GridSlot.Value).UseDefaultSettings.Value = value;
			LoadGridSlot(Settings.GridSlot.Value);
		}
	
		private void OnFromLaneField(string value)
		{
			if (Evaluator.TryInt(value, out int lane))
			{
				GridSettings.GetSlot(Settings.GridSlot.Value).FromLane.Value = lane;
				LoadGridSlot(Settings.GridSlot.Value);
			}
		}
	
		private void OnToLaneField(string value)
		{
			if (Evaluator.TryInt(value, out int lane))
			{
				GridSettings.GetSlot(Settings.GridSlot.Value).ToLane.Value = lane;
				LoadGridSlot(Settings.GridSlot.Value);
			}
		}
	
		private void OnScaleGridToggle(bool value)
		{
			GridSettings.GetSlot(Settings.GridSlot.Value).ScaleGridToSkyInput.Value = value;
			LoadGridSlot(Settings.GridSlot.Value);
		}
	
		private void OnScriptField(string value)
		{
			GridSettings.GetSlot(Settings.GridSlot.Value).Script.Value = value;
			LoadGridSlot(Settings.GridSlot.Value);
		}
	}
	
}