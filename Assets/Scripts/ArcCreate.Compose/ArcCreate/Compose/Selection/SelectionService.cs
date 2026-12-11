using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Cursor;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Popups;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Selection
{
	/// <summary>Owns the editor's selected-note set, translating pointer raycasts and range markers into selection changes, inspector refreshes, and selection-change events.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Selection")]
	public class SelectionService : MonoBehaviour, ISelectionService
	{
		/// <summary>Context requirement enabling editor actions only while at least one note is selected; its static set is wired to the service's live selection.</summary>
		public class RequireSelectionAttribute : ContextRequirementAttribute
		{
			public static HashSet<Note> Selection { get; set; }
	
			public override bool CheckRequirement()
			{
				return Selection.Count > 0;
			}
		}
	
		/// <summary>Orders note raycast hits by ascending distance so the nearest note is considered first.</summary>
		private class RaycastHitComparer : IComparer<NoteRaycastHit>
		{
			public int Compare(NoteRaycastHit x, NoteRaycastHit y)
			{
				return x.HitDistance.CompareTo(y.HitDistance);
			}
		}
	
		[SerializeField]
		private LayerMask gameplayLayer;
	
		[SerializeField]
		private GameObject inspectorWindow;
	
		[SerializeField]
		private InspectorMenu inspectorMenu;
	
		[SerializeField]
		private TimingGroupPicker timingGroupPicker;
	
		[SerializeField]
		private MarkerRange rangeSelectPreview;
	
		private readonly HashSet<Note> selectedNotes;
	
		/// <summary>Set when a range selection completes; the next single click consumes and clears it to avoid immediately deselecting the fresh range.</summary>
		private bool rangeSelected;
	
		/// <summary>Reused fixed-size buffer of 32 raycast hits, sorted nearest-first before picking a note.</summary>
		private readonly NoteRaycastHit[] hitResults;
	
		/// <summary>Scratch set used while expanding arc chains or swapping between arcs and arc taps.</summary>
		private readonly HashSet<Note> search;
	
		private RaycastHitComparer hitComparer;
	
		public HashSet<Note> SelectedNotes => selectedNotes;
	
		private bool RangeSelected
		{
			get
			{
				bool result = rangeSelected;
				rangeSelected = false;
				return result;
			}
		}
	
		public event Action<HashSet<Note>> OnSelectionChange;
	
		[EditorAction("Single", false, new string[] { "<mouse1>" })]
		[KeybindHint(null, Priority = 6004)]
		[RequireGameplayLoaded]
		public void SelectSingle()
		{
			if (EventSystem.current.currentSelectedGameObject != null || !Services.Cursor.IsCursorAboveViewport)
			{
				return;
			}
	
			if (inspectorMenu.IsCursorHovering || timingGroupPicker.IsCursorHovering)
			{
				return;
			}
	
			if (RangeSelected)
			{
				return;
			}
	
			if (TryGetNoteUnderCursor(out Note note, SelectionMode.Any))
			{
				ClearSelection();
				if (note.TimingGroupInstance.GroupProperties.Editable)
				{
					selectedNotes.Add(note);
					note.IsSelected = true;
				}
			}
			else if (Values.CreateNoteMode.Value != CreateNoteMode.ArcTap || !Services.Cursor.IsHittingLane)
			{
				ClearSelection();
			}
	
			UpdateInspector();
			OnSelectionChange?.Invoke(selectedNotes);
		}
	
		[EditorAction("Add", false, new string[] { "<s-h-mouse2>" })]
		[KeybindHint(null, Priority = 6002)]
		[RequireGameplayLoaded]
		public void AddToSelection()
		{
			if (TryGetNoteUnderCursor(out Note note, SelectionMode.Deselected))
			{
				if (note.TimingGroupInstance.GroupProperties.Editable)
				{
					selectedNotes.Add(note);
					note.IsSelected = true;
				}
			}
	
			UpdateInspector();
			OnSelectionChange?.Invoke(selectedNotes);
		}
	
		[EditorAction("Remove", false, new string[] { "<a-h-mouse2>" })]
		[KeybindHint(null, Priority = 6001)]
		[RequireGameplayLoaded]
		public void RemoveFromSelection()
		{
			if (TryGetNoteUnderCursor(out Note note, SelectionMode.Selected))
			{
				selectedNotes.Remove(note);
				note.IsSelected = false;
				if (selectedNotes.Count == 0)
				{
					rangeSelectPreview.gameObject.SetActive(false);
				}
			}
	
			UpdateInspector();
			OnSelectionChange?.Invoke(selectedNotes);
		}
	
		[EditorAction("Toggle", false, new string[] { "<c-mouse1>" })]
		[KeybindHint(null, Priority = 6003)]
		[RequireGameplayLoaded]
		public void ToggleNoteSelection()
		{
			if (TryGetNoteUnderCursorToggle(out Note note))
			{
				if (!selectedNotes.Contains(note))
				{
					if (note.TimingGroupInstance.GroupProperties.Editable)
					{
						selectedNotes.Add(note);
						note.IsSelected = true;
					}
				}
				else
				{
					selectedNotes.Remove(note);
					note.IsSelected = false;
					if (selectedNotes.Count == 0)
					{
						rangeSelectPreview.gameObject.SetActive(false);
					}
				}
			}
	
			UpdateInspector();
			OnSelectionChange?.Invoke(selectedNotes);
		}
	
		[EditorAction("Clear", true, new string[] { })]
		[RequireSelection]
		[RequireGameplayLoaded]
		public void ClearSelection()
		{
			foreach (Note note in selectedNotes)
			{
				note.IsSelected = false;
			}
	
			selectedNotes.Clear();
			rangeSelectPreview.gameObject.SetActive(false);
			UpdateInspector();
			OnSelectionChange?.Invoke(selectedNotes);
		}
	
		[KeybindHint(null, Exclude = true)]
		[RequireSelection]
		[RequireGameplayLoaded]
		[EditorAction("ArcChain", false, new string[] { "c" })]
		public void SelectArcChain()
		{
			search.Clear();
			foreach (Note note in selectedNotes)
			{
				if (!(note is Arc arc) || search.Contains(arc))
				{
					continue;
				}
	
				search.Add(arc);
				for (Arc next = arc.NextArc; next != null; next = next.NextArc)
				{
					if (search.Contains(next))
					{
						break;
					}
	
					search.Add(next);
				}
	
				for (Arc previous = arc.PreviousArc; previous != null; previous = previous.PreviousArc)
				{
					if (search.Contains(previous))
					{
						break;
					}
	
					search.Add(previous);
				}
			}
	
			foreach (Note note in search)
			{
				if (note.TimingGroupInstance.GroupProperties.Editable)
				{
					selectedNotes.Add(note);
					note.IsSelected = true;
				}
			}
		}
	
		[EditorAction("ToggleArcTapAndArc", false, new string[] { "v" })]
		[KeybindHint(null, Exclude = true)]
		[RequireSelection]
		public void SwitchSelectArcAndArcTap()
		{
			search.Clear();
	
			bool selectingArc = false;
			foreach (Note note in selectedNotes)
			{
				if (note is Arc)
				{
					selectingArc = true;
				}
			}
	
			if (selectingArc)
			{
				foreach (Note note in selectedNotes)
				{
					if (note is Arc arc)
					{
						foreach (ArcTap arcTap in Services.Gameplay.Chart.GetAll<ArcTap>().Where(at => at.Arc == arc))
						{
							search.Add(arcTap);
						}
					}
				}
			}
			else
			{
				foreach (Note note in selectedNotes)
				{
					if (note is ArcTap arcTap)
					{
						search.Add(arcTap.Arc);
					}
				}
			}
	
			SetSelection(search);
		}
	
		public void RemoveFromSelection(IEnumerable<ArcEvent> events)
		{
			bool modified = false;
			foreach (ArcEvent ev in events)
			{
				if (ev is Note note && selectedNotes.Contains(note))
				{
					selectedNotes.Remove(note);
					note.IsSelected = false;
					modified = true;
				}
			}
	
			if (modified)
			{
				UpdateInspector();
				OnSelectionChange?.Invoke(selectedNotes);
			}
		}
	
		[EditorAction("RangeSelect", false, new string[] { "<c-r>" })]
		[KeybindHint(null, Priority = 6000)]
		[RequireGameplayLoaded]
		[SubAction("Confirm", false, new string[] { "<mouse1>" })]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[WhitelistScopes(new Type[]
		{
			typeof(GridService),
			typeof(TimelineService),
			typeof(HistoryService),
			typeof(CursorService)
		})]
		public async UniTask RangeSelect(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Confirm");
	
			(bool successful, int timing1) = await Services.Cursor.RequestTimingSelection(confirm, cancel);
			if (!successful)
			{
				return;
			}
	
			(bool successful2, int timing2) = await Services.Cursor.RequestTimingSelection(confirm, cancel);
			if (!successful2)
			{
				return;
			}
	
			int from = Mathf.Min(timing1, timing2);
			int to = Mathf.Max(timing1, timing2);
			rangeSelectPreview.gameObject.SetActive(true);
			rangeSelectPreview.SetTiming(from, to);
			SetSelection(GetNotesBetweenRange(from, to).Where(x => x.TimingGroupInstance.IsVisible && x.TimingGroupInstance.GroupProperties.Editable));
			rangeSelected = true;
			rangeSelectPreview.gameObject.SetActive(true);
		}
	
		public void AddNoteToSelection(Note note)
		{
			if (note.TimingGroupInstance.GroupProperties.Editable)
			{
				selectedNotes.Add(note);
				note.IsSelected = true;
			}
		}
	
		public void AddNotesToSelection(IEnumerable<Note> notes)
		{
			foreach (Note note in notes)
			{
				if (note.TimingGroupInstance.GroupProperties.Editable)
				{
					selectedNotes.Add(note);
					note.IsSelected = true;
				}
			}
		}
	
		public void RemoveNoteFromSelection(Note note)
		{
			selectedNotes.Remove(note);
			note.IsSelected = false;
			if (selectedNotes.Count == 0)
			{
				rangeSelectPreview.gameObject.SetActive(false);
			}
		}
	
		public void RemoveNoteFromSelection(IEnumerable<Note> notes)
		{
			foreach (Note note in notes)
			{
				selectedNotes.Remove(note);
				note.IsSelected = false;
				if (selectedNotes.Count == 0)
				{
					rangeSelectPreview.gameObject.SetActive(false);
				}
			}
		}
	
		public void SetSelection(IEnumerable<Note> notes)
		{
			foreach (Note note in selectedNotes)
			{
				if (!note.TimingGroupInstance.IsVisible || !note.TimingGroupInstance.GroupProperties.Editable)
				{
					return;
				}
	
				note.IsSelected = false;
			}
	
			selectedNotes.Clear();
			AddNotesToSelection(notes);
			UpdateInspector();
			OnSelectionChange?.Invoke(selectedNotes);
		}
	
		/// <summary>Raycasts under the mouse and returns a valid hit matching selectionMode, cycling past already-selected notes for Any mode.</summary>
		private bool TryGetNoteUnderCursor(out Note note, SelectionMode selectionMode)
		{
			int inputMode = Settings.InputMode.Value;
			if (EventSystem.current.currentSelectedGameObject == null
				&& (inputMode == (int)InputMode.Auto || inputMode == (int)InputMode.AutoController || inputMode == (int)InputMode.Idle))
			{
				Ray ray = Services.Gameplay.Camera.GameplayCamera.ScreenPointToRay(Input.mousePosition);
				int hitCount = NoteRaycaster.Raycast(ray, hitResults, 99999);
				Array.Sort(hitResults, 0, hitCount, hitComparer);
				int count = Math.Min(hitResults.Length, hitCount);
	
				int start = 0;
				if (selectionMode == SelectionMode.Any)
				{
					for (int i = 0; i < count; i++)
					{
						if (selectedNotes.Contains(hitResults[i].Note))
						{
							start = i + 1;
						}
					}
				}
				else if (count <= 0)
				{
					note = null;
					return false;
				}
	
				for (int i = 0; i < count; i++)
				{
					NoteRaycastHit hit = hitResults[(i + start) % count];
					if (!IsValidHit(hit))
					{
						continue;
					}
	
					note = hit.Note;
					switch (selectionMode)
					{
					case SelectionMode.Any:
						return true;
					case SelectionMode.Selected:
						if (note.IsSelected)
						{
							return true;
						}
						break;
					case SelectionMode.Deselected:
						if (!note.IsSelected)
						{
							return true;
						}
						break;
					}
				}
			}
	
			note = null;
			return false;
		}
	
		/// <summary>Raycasts under the mouse, preferring unselected valid notes before falling back to any valid hit for toggle selection.</summary>
		private bool TryGetNoteUnderCursorToggle(out Note note)
		{
			int inputMode = Settings.InputMode.Value;
			if (EventSystem.current.currentSelectedGameObject == null
				&& (inputMode == (int)InputMode.Auto || inputMode == (int)InputMode.AutoController || inputMode == (int)InputMode.Idle))
			{
				Ray ray = Services.Gameplay.Camera.GameplayCamera.ScreenPointToRay(Input.mousePosition);
				int hitCount = NoteRaycaster.Raycast(ray, hitResults, 99999);
				Array.Sort(hitResults, 0, hitCount, hitComparer);
				int count = Math.Min(hitResults.Length, hitCount);
	
				if (count > 0)
				{
					for (int i = 0; i < count; i++)
					{
						if (!selectedNotes.Contains(hitResults[i].Note) && IsValidHit(hitResults[i]))
						{
							note = hitResults[i].Note;
							return true;
						}
					}
	
					for (int j = 0; j < count; j++)
					{
						if (IsValidHit(hitResults[j]))
						{
							note = hitResults[j].Note;
							return true;
						}
					}
				}
			}
	
			note = null;
			return false;
		}
	
		/// <summary>Rejects hits outside the playfield z-range and notes that are not editable or are behind the current chart timing, allowing long notes that are still held.</summary>
		private bool IsValidHit(NoteRaycastHit hit)
		{
			if (hit.HitPoint.z < 53.5f && hit.HitPoint.z > -100f)
			{
				if (hit.Note.TimingGroupInstance.GroupProperties.Editable)
				{
					int chartTiming = Services.Gameplay.Audio.ChartTiming;
					if (hit.Note is LongNote longNote)
					{
						if (longNote.EndTiming >= chartTiming)
						{
							double floorPosition = hit.Note.TimingGroupInstance.GetFloorPosition(chartTiming);
							if (hit.Note.ZPos(floorPosition) * hit.HitPoint.z > 0f)
							{
								return hit.Note.Timing >= chartTiming;
							}
	
							return true;
						}
					}
					else if (hit.Note.Timing >= chartTiming)
					{
						return true;
					}
				}
			}
	
			return false;
		}
	
		private void SelectNotesBetweenRange(int from, int to)
		{
			SetSelection(GetNotesBetweenRange(from, to).Where(x => x.TimingGroupInstance.IsVisible && x.TimingGroupInstance.GroupProperties.Editable));
			rangeSelected = true;
		}
	
		private IEnumerable<Note> GetNotesBetweenRange(int from, int to)
		{
			foreach (Tap tap in Services.Gameplay.Chart.FindEventsWithinRange<Tap>(from, to))
			{
				yield return tap;
			}
	
			foreach (Hold hold in Services.Gameplay.Chart.FindEventsWithinRange<Hold>(from, to))
			{
				yield return hold;
			}
	
			foreach (Arc arc in Services.Gameplay.Chart.FindEventsWithinRange<Arc>(from, to))
			{
				yield return arc;
			}
	
			foreach (ArcTap arcTap in Services.Gameplay.Chart.FindEventsWithinRange<ArcTap>(from, to))
			{
				yield return arcTap;
			}
		}
	
		private void UpdateInspector()
		{
			inspectorWindow.SetActive(selectedNotes.Count > 0);
			inspectorMenu.ApplySelection(selectedNotes);
		}
	
		private void Awake()
		{
			RequireSelectionAttribute.Selection = selectedNotes;
			Physics.queriesHitBackfaces = true;
			rangeSelectPreview.OnEndEdit += SelectNotesBetweenRange;
		}
	
		private void OnDestroy()
		{
			rangeSelectPreview.OnEndEdit -= SelectNotesBetweenRange;
		}
	
		public SelectionService()
		{
			selectedNotes = new HashSet<Note>();
			hitResults = new NoteRaycastHit[32];
			search = new HashSet<Note>();
			hitComparer = new RaycastHitComparer();
		}
	}
	
}