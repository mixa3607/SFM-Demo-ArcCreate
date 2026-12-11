using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ArcCreate.Compose.Cursor;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Selection;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay.Data;
using ArcCreate.Utility;
using ArcCreate.Utility.InfiniteScroll;
using ArcCreate.Utility.Lua;
using Cysharp.Threading.Tasks;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.UI;

namespace ArcCreate.Compose.Macros
{
	/// <summary>Editor-scoped service implementing IMacroService: fulfills macro requests for dialogs, event/lane/position/timing selection, and exposes each as a navigable editor action.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Macro")]
	public class MacroService : MonoBehaviour, IMacroService
	{
		[SerializeField]
		private MacroDialog macroDialog;
	
		[SerializeField]
		private MacroPicker macroPicker;
	
		[SerializeField]
		private Button reloadButton;
	
		[SerializeField]
		private Button generateEmmyLuaButton;
	
		[SerializeField]
		private Button openExplorerButton;
	
		[SerializeField]
		private Button showFullListButton;
	
		[SerializeField]
		private Button hideFullListButton;
	
		[SerializeField]
		private GameObject fullMacroList;
	
		[SerializeField]
		private Transform macroCellParent;
	
		[SerializeField]
		private GameObject macroCellPrefab;
	
		[SerializeField]
		private float macroCellSize;
	
		private Pool<Cell> macroCellPool;
	
		/// <summary>Pending event-selection request together with its constraint; populated by RequestSelection and consumed asynchronously by SelectEventsAction.</summary>
		private (EventSelectionConstraint constraint, EventSelectionRequest request, bool selectSingle) currentSelectionRequest;
	
		/// <summary>Pending lane/position/timing request; timing is the target timing used by the vertical position picker and is 0 for lane/timing requests.</summary>
		private (MacroRequest request, int timing) currentMacroRequest;
	
		private MacroLuaEnvironment macroEnvironment;
	
		public void RunMacro(string macroId)
		{
			if (macroEnvironment.TryGetMacro(macroId, out MacroDefinition macro))
			{
				macroEnvironment.RunMacro(macro).Forget();
				macroPicker.SetLastRunMacro(macro);
				return;
			}
			Services.Popups.Notify(Severity.Error, I18n.S("Compose.Notify.Macros.NotFound", new object[] { macroId }));
		}
	
		public void CreateDialog(string dialogTitle, DialogField[] fields, MacroRequest request)
		{
			macroDialog.SetTitle(dialogTitle);
			macroDialog.CreateFields(fields, request);
			macroDialog.Open();
			macroEnvironment.WaitForRequest(request);
		}
	
		public void RequestSelection(EventSelectionConstraint constraint, EventSelectionRequest request, bool selectSingle)
		{
			currentSelectionRequest = (constraint, request, selectSingle);
			Services.Navigation.StartAction("Macro.SelectEvents");
			macroEnvironment.WaitForRequest(request);
		}
	
		/// <summary>Polls each frame until the selection satisfies the constraint and is confirmed (or is a single note when selectSingle), reverting invalid selections until then.</summary>
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[KeybindHint("Cancel", Priority = 999998)]
		[WhitelistScopes(new Type[]
		{
			typeof(TimelineService),
			typeof(SelectionService)
		})]
		[SubAction("Confirm", false, new string[] { "<cr>" })]
		[EditorAction("SelectEvents", false, new string[] { })]
		[KeybindHint("Confirm", Priority = 999999)]
		public async UniTask SelectEventsAction(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
			EventSelectionConstraint constraint = currentSelectionRequest.constraint;
			EventSelectionRequest request = currentSelectionRequest.request;
			bool selectSingle = currentSelectionRequest.selectSingle;
			bool complete = false;
			HashSet<Note> latestValidSelection = new HashSet<Note>();
			void OnSelectionChange(HashSet<Note> notes)
			{
				foreach (List<LuaChartEvent> events in Event.ConvertAll(notes).Values)
				{
					foreach (LuaChartEvent chartEvent in events)
					{
						(bool isValid, string message) = constraint.GetValidityDetail(chartEvent);
						if (!isValid)
						{
							Services.Popups.Notify(Severity.Warning, message);
							Services.Selection.SetSelection(latestValidSelection);
							return;
						}
					}
				}
				latestValidSelection = new HashSet<Note>(notes);
				if (selectSingle && notes.Count == 1)
				{
					complete = true;
				}
			}
			Services.Selection.OnSelectionChange += OnSelectionChange;
			OnSelectionChange(Services.Selection.SelectedNotes);
			while (!complete && !cancel.WasExecuted && (!confirm.WasExecuted || latestValidSelection.Count == 0))
			{
				await UniTask.NextFrame();
			}
			if (complete || (confirm.WasExecuted && latestValidSelection.Count > 0))
			{
				request.Result = Event.ConvertAll(latestValidSelection);
				request.Complete = true;
				Services.Selection.OnSelectionChange -= OnSelectionChange;
				Services.Selection.SetSelection(Enumerable.Empty<Note>());
			}
			else
			{
				macroEnvironment.CancelMacro();
				Services.Selection.OnSelectionChange -= OnSelectionChange;
			}
		}
	
		public void RequestTrackLane(MacroRequest request)
		{
			currentMacroRequest = (request, 0);
			Services.Navigation.StartAction("Macro.SelectLane");
			macroEnvironment.WaitForRequest(request);
		}
	
		[EditorAction("SelectLane", false, new string[] { })]
		[KeybindHint("Cancel", Priority = 999998)]
		[WhitelistScopes(new Type[]
		{
			typeof(TimelineService),
			typeof(GridService),
			typeof(CursorService)
		})]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[KeybindHint("Confirm", Priority = 999999)]
		public async UniTask SelectLaneAction(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
			MacroRequest request = currentMacroRequest.request;
			(bool wasSuccessful, int lane) = await Services.Cursor.RequestLaneSelection(confirm, cancel);
			if (wasSuccessful)
			{
				request.Result["lane"] = DynValue.NewNumber(lane);
				request.Complete = true;
			}
			else
			{
				macroEnvironment.CancelMacro();
			}
		}
	
		public void RequestTrackPosition(MacroRequest request, int timing)
		{
			currentMacroRequest = (request, timing);
			Services.Navigation.StartAction("Macro.SelectPosition");
			macroEnvironment.WaitForRequest(request);
		}
	
		[KeybindHint("Confirm", Priority = 999999)]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[EditorAction("SelectPosition", false, new string[] { })]
		[KeybindHint("Cancel", Priority = 999998)]
		[WhitelistScopes(new Type[]
		{
			typeof(TimelineService),
			typeof(GridService),
			typeof(CursorService)
		})]
		public async UniTask SelectPositionAction(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
			int timing = currentMacroRequest.timing;
			MacroRequest request = currentMacroRequest.request;
			(bool wasSuccessful, Vector2 point) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing);
			if (wasSuccessful)
			{
				float x = point.x;
				float y = point.y;
				request.Result["x"] = DynValue.NewNumber(x);
				request.Result["y"] = DynValue.NewNumber(y);
				request.Result["xy"] = UserData.Create(new XY(x, y));
				request.Complete = true;
			}
			else
			{
				macroEnvironment.CancelMacro();
			}
		}
	
		public void RequestTrackTiming(MacroRequest request)
		{
			currentMacroRequest = (request, 0);
			Services.Navigation.StartAction("Macro.SelectTiming");
			macroEnvironment.WaitForRequest(request);
		}
	
		[WhitelistScopes(new Type[]
		{
			typeof(TimelineService),
			typeof(GridService),
			typeof(CursorService)
		})]
		[EditorAction("SelectTiming", false, new string[] { })]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[KeybindHint("Confirm", Priority = 999999)]
		[KeybindHint("Cancel", Priority = 999998)]
		public async UniTask SelectTimingAction(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
			MacroRequest request = currentMacroRequest.request;
			(bool wasSuccessful, int timing) = await Services.Cursor.RequestTimingSelection(confirm, cancel);
			if (wasSuccessful)
			{
				request.Result["timing"] = DynValue.NewNumber(timing);
				request.Complete = true;
			}
			else
			{
				macroEnvironment.CancelMacro();
			}
		}
	
		private void Awake()
		{
			macroCellPool = new Pool<Cell>(macroCellPrefab, macroCellParent, 5);
			macroEnvironment = new MacroLuaEnvironment(macroPicker, macroCellPool, macroCellSize);
			reloadButton.onClick.AddListener(Reload);
			generateEmmyLuaButton.onClick.AddListener(GenerateEmmyLua);
			openExplorerButton.onClick.AddListener(OpenExplorer);
			showFullListButton.onClick.AddListener(ShowFullList);
			hideFullListButton.onClick.AddListener(HideFullList);
			macroEnvironment.ReloadMacros();
			Application.quitting += SaveMacroPersistent;
		}
	
		private void OnDestroy()
		{
			macroCellPool.Destroy();
			reloadButton.onClick.RemoveListener(Reload);
			generateEmmyLuaButton.onClick.RemoveListener(GenerateEmmyLua);
			openExplorerButton.onClick.RemoveListener(OpenExplorer);
			showFullListButton.onClick.AddListener(ShowFullList);
			hideFullListButton.onClick.AddListener(HideFullList);
			macroEnvironment.CancelMacro();
			Application.quitting -= SaveMacroPersistent;
		}
	
		private void SaveMacroPersistent()
		{
			macroEnvironment.SavePersistent();
		}
	
		private void ShowFullList()
		{
			fullMacroList.SetActive(value: true);
		}
	
		private void HideFullList()
		{
			fullMacroList.SetActive(value: false);
		}
	
		private void OpenExplorer()
		{
			string macroDefFolder = macroEnvironment.MacroDefFolder;
			if (!Directory.Exists(macroDefFolder))
			{
				Directory.CreateDirectory(macroEnvironment.MacroDefFolder);
			}
			Shell.OpenExplorer(macroEnvironment.MacroDefFolder);
		}
	
		private void GenerateEmmyLua()
		{
			macroEnvironment.GenerateEmmyLua();
			Services.Popups.Notify(Severity.Info, I18n.S("Compose.Notify.EmmyLuaGenerated.Macros"));
		}
	
		private void Reload()
		{
			macroEnvironment.ReloadMacros();
		}
	}
	
}