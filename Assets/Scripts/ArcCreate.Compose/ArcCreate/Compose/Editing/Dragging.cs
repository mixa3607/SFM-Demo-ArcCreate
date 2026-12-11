using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.Grid;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Timeline;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Compose.Editing
{
	/// <summary>Editor scope that drags the current selection along timing, position, or lane axes and commits the resulting chart edits to history.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
	[EditorScope("Dragging")]
	public class Dragging : MonoBehaviour
	{
		private enum PositionArctapMode
		{
			SnapToExisting,
			Free,
			Connected
		}
	
		[SerializeField]
		private GameplayData gameplayData;
	
		[SerializeField]
		private Marker shortMarker;
	
		[SerializeField]
		private MarkerRange longMarker;
	
		/// <summary>Maximum squared screen-distance difference within which notes are grouped into a single position drag.</summary>
		[SerializeField]
		private float dragPosCombineThreshold;
	
		private Note targetShort;
	
		private LongNote targetLong;
	
		private readonly List<(Arc, Vector2)> snappableArcs;
	
		private readonly List<Arc> pairedArcs;
	
		private readonly List<ArcTap> pairedArcTaps;
	
		private readonly List<(Arc, ArcTap, float)> pairings;
	
		[WhitelistScopes(new Type[]
		{
			typeof(GridService),
			typeof(TimelineService)
		})]
		[KeybindHint("Cancel", Priority = 999998)]
		[KeybindHint("Confirm", Priority = 999999)]
		[KeybindHint(null, Priority = 1001)]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[SubAction("Confirm", false, new string[] { "<u-mouse1>" })]
		[EditorAction("Timing", false, new string[] { "<a-mouse1>" })]
		public async UniTask DragTiming(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
	
			List<Note> selection = GetSelection().ToList();
			Services.Cursor.EnableLaneCursor = true;
			Services.Cursor.ForceUpdateLaneCursor();
			if (!Services.Cursor.IsHittingLane)
			{
				return;
			}
	
			int cursorTiming = Services.Cursor.CursorTiming;
			int timing = cursorTiming;
			int minDistance = int.MaxValue;
	
			foreach (Note note in selection)
			{
				int distance = Mathf.Abs(note.Timing - cursorTiming);
				if (distance < minDistance)
				{
					minDistance = distance;
					timing = note.Timing;
				}
				if (note is LongNote longNote)
				{
					int endDistance = Mathf.Abs(longNote.EndTiming - cursorTiming);
					if (endDistance < minDistance)
					{
						minDistance = endDistance;
						timing = longNote.EndTiming;
					}
				}
			}
	
			List<(ArcEvent, ArcEvent)> events = new List<(ArcEvent, ArcEvent)>();
			List<ArcTap> arcTaps = new List<ArcTap>();
			List<Arc> oldParentArcs = new List<Arc>();
			List<Note> dragStart = new List<Note>();
			List<LongNote> dragEnd = new List<LongNote>();
			List<LongNote> dragBoth = new List<LongNote>();
			int limitLower = int.MinValue;
			int limitUpper = int.MaxValue;
	
			foreach (Note note in selection)
			{
				int diff = Mathf.Abs(note.Timing - timing);
				if (diff <= 1)
				{
					bool isLongEndClose = note is LongNote ln && Mathf.Abs(ln.EndTiming - timing) <= 1;
	
					if (note is Tap)
					{
						Note clone = (Note)note.Clone();
						events.Add((note, clone));
						dragStart.Add(clone);
					}
					else if (note is Hold)
					{
						if (!isLongEndClose || cursorTiming < timing)
						{
							Note clone = (Note)note.Clone();
							events.Add((note, clone));
							dragStart.Add(clone);
							limitUpper = Mathf.Min(limitUpper, ((LongNote)note).EndTiming - 1);
						}
					}
					else if (note is ArcTap arcTap)
					{
						ArcTap clone = (ArcTap)arcTap.Clone();
						events.Add((arcTap, clone));
						arcTaps.Add(clone);
						if (!oldParentArcs.Contains(arcTap.Arc))
						{
							oldParentArcs.Add(arcTap.Arc);
						}
					}
					else if (note is Arc arc)
					{
						bool isVertical = arc.XStart == arc.XEnd && arc.YStart == arc.YEnd;
						bool addStart = true;
						if (isLongEndClose)
						{
							if (arc.EndTiming != arc.Timing)
							{
								if (cursorTiming >= timing)
								{
									addStart = false;
								}
							}
							else if (cursorTiming >= timing - 1)
							{
								Arc clone = (Arc)arc.Clone();
								events.Add((arc, clone));
								dragBoth.Add(clone);
								addStart = false;
							}
						}
						if (addStart)
						{
							Arc clone = (Arc)arc.Clone();
							events.Add((arc, clone));
							dragStart.Add(clone);
							limitUpper = Mathf.Min(limitUpper, isVertical ? arc.EndTiming - 1 : arc.EndTiming);
						}
						foreach (ArcTap at in Services.Gameplay.Chart.GetAll<ArcTap>().Where(otherArcTap => otherArcTap.Arc == arc && !selection.Contains(otherArcTap)))
						{
							limitUpper = Mathf.Min(limitUpper, at.Timing);
						}
					}
				}
	
				if (note is LongNote longNote && Mathf.Abs(longNote.EndTiming - timing) <= 1)
				{
					int diff2 = Mathf.Abs(note.Timing - timing);
					if (note is Hold)
					{
						if (diff2 > 1 || cursorTiming >= timing)
						{
							LongNote clone = (LongNote)note.Clone();
							events.Add((note, clone));
							dragEnd.Add(clone);
							limitLower = Mathf.Max(limitLower, note.Timing + 1);
						}
					}
					else if (note is Arc arc)
					{
						bool isVertical = arc.XStart == arc.XEnd && arc.YStart == arc.YEnd;
						bool addEnd = true;
						if (diff2 <= 1)
						{
							if (arc.EndTiming == arc.Timing)
							{
								if (cursorTiming <= timing + 1)
								{
									addEnd = false;
								}
							}
							else if (cursorTiming < timing)
							{
								addEnd = false;
							}
						}
						if (addEnd)
						{
							Arc clone = (Arc)arc.Clone();
							events.Add((arc, clone));
							dragEnd.Add(clone);
							limitLower = Mathf.Max(limitLower, isVertical ? arc.Timing + 1 : arc.Timing);
						}
						foreach (ArcTap at in Services.Gameplay.Chart.GetAll<ArcTap>().Where(otherArcTap => otherArcTap.Arc == arc && !selection.Contains(otherArcTap)))
						{
							limitLower = Mathf.Max(limitLower, at.Timing);
						}
					}
				}
			}
	
			Debug.Log(string.Format("{0} - {1}", limitUpper, limitLower));
	
			EventCommand command = new EventCommand(string.Empty, null, null, events);
	
			Action<int> update = newTiming =>
			{
				int clampedTiming = Mathf.Clamp(newTiming, limitLower, limitUpper);
				if (arcTaps.Count > 0)
				{
					snappableArcs.Clear();
					pairedArcs.Clear();
					pairedArcTaps.Clear();
					pairings.Clear();
					snappableArcs.AddRange(
						Services.Gameplay.Chart.FindEventsWithinRange<Arc>(clampedTiming, clampedTiming, false)
							.Where(a => a.IsTrace)
							.Select(a => (a, new Vector2(a.WorldXAt(clampedTiming), a.WorldYAt(clampedTiming)))));
	
					for (int i = 0; i < arcTaps.Count; i++)
					{
						ArcTap arcTap = arcTaps[i];
						Arc arc = arcTap.Arc;
						float x = arc.WorldXAt(clampedTiming);
						float y = arc.WorldYAt(clampedTiming);
						bool paired = false;
						for (int j = 0; j < i; j++)
						{
							ArcTap other = arcTaps[j];
							if (other.Timing == clampedTiming)
							{
								float dx = other.WorldX - x;
								float dy = other.WorldY - y;
								if (dx * dx + dy * dy <= 2f)
								{
									paired = true;
									break;
								}
							}
						}
	
						if (!paired)
						{
							arcTap.Timing = Mathf.Clamp(clampedTiming, arc.Timing, arc.EndTiming);
							pairedArcs.Add(arc);
						}
	
						if (clampedTiming > arc.EndTiming || clampedTiming < arc.Timing)
						{
							foreach ((Arc snappable, Vector2 position) in snappableArcs)
							{
								if (snappable.TimingGroup == arcTap.TimingGroup)
								{
									float dx = x - position.x;
									float dy = y - position.y;
									pairings.Add((snappable, arcTap, dy * dy + dx * dx));
								}
							}
						}
					}
	
					if (pairings.Count > 0)
					{
						pairings.Sort((left, right) => left.Item3.CompareTo(right.Item3));
						for (int i = 0; i < pairings.Count; i++)
						{
							(Arc arc, ArcTap arcTap, float _) = pairings[i];
							if (!pairedArcs.Contains(arc) && !pairedArcTaps.Contains(arcTap))
							{
								arcTap.Arc = arc;
								pairedArcs.Add(arc);
								pairedArcTaps.Add(arcTap);
							}
						}
					}
				}
	
				foreach (Note note in dragStart)
				{
					note.Timing = clampedTiming;
				}
				foreach (LongNote note in dragEnd)
				{
					note.EndTiming = clampedTiming;
				}
				foreach (LongNote note in dragBoth)
				{
					note.Timing = clampedTiming;
					note.EndTiming = clampedTiming;
				}
	
				command.Execute();
			};
	
			(bool wasSuccessful, int _) result = await Services.Cursor.RequestTimingSelection(confirm, cancel, update);
			if (result.wasSuccessful)
			{
				List<ArcEvent> toRemove = null;
				foreach (Arc arc in oldParentArcs)
				{
					if (arc == null)
					{
						continue;
					}
					if (arc.Timing < arc.EndTiming - 1)
					{
						continue;
					}
					if (arc.XStart != arc.XEnd)
					{
						continue;
					}
					if (arc.YStart != arc.YEnd)
					{
						continue;
					}
					if (Services.Gameplay.Chart.GetAll<ArcTap>().Where(arcTap => arcTap.Arc == arc).Count() == 0)
					{
						if (toRemove == null)
						{
							toRemove = new List<ArcEvent>();
						}
						toRemove.Add(arc);
					}
				}
	
				EventCommand removeCommand = new EventCommand(string.Empty, null, toRemove, null);
				Services.History.AddCommand(
					new CombinedCommand(
						I18n.S("Compose.Notify.History.Drag.Timing"),
						new ICommand[] { command, removeCommand }));
			}
			else
			{
				command.Undo();
			}
		}
	
		[WhitelistScopes(new Type[]
		{
			typeof(GridService),
			typeof(TimelineService)
		})]
		[SubAction("Cancel", false, new string[] { "<esc>" })]
		[KeybindHint(null, Priority = 1000)]
		[KeybindHint("CycleSkyNoteMode", Priority = 1000000)]
		[KeybindHint("Confirm", Priority = 999999)]
		[KeybindHint("Cancel", Priority = 999998)]
		[SubAction("Confirm", false, new string[] { "<u-mouse1>" })]
		[SubAction("CycleSkyNoteMode", false, new string[] { "<s>" })]
		[EditorAction("Position", false, new string[] { "<s-mouse1>" })]
		public async UniTask DragPosition(EditorAction action)
		{
			SubAction confirm = action.GetSubAction("Confirm");
			SubAction cancel = action.GetSubAction("Cancel");
			SubAction cycleSkyNoteMode = action.GetSubAction("CycleSkyNoteMode");
	
			IEnumerable<Note> selection = GetSelection();
			Vector3 mousePosition = Input.mousePosition;
			float mouseX = mousePosition.x;
			float mouseY = mousePosition.y;
			Vector2 mousePos = new Vector2(mouseX, mouseY);
	
			int timing = 0;
			float minDistance = float.MaxValue;
	
			foreach (Note note in selection)
			{
				if (TryGetDistance(note, mousePos, out float distanceToNote) && minDistance > distanceToNote)
				{
					minDistance = distanceToNote;
					timing = note.Timing;
				}
				if (note is Arc arc && TryGetScreenEndPosition(arc, out Vector2 screenPos))
				{
					float dx = mouseX - screenPos.x;
					float dy = mouseY - screenPos.y;
					float distanceToArcEnd = dy * dy + dx * dx;
					if (minDistance > distanceToArcEnd)
					{
						minDistance = distanceToArcEnd;
						timing = arc.EndTiming;
					}
				}
			}
	
			List<Note> dragTaps = new List<Note>();
			List<Note> dragHolds = new List<Note>();
			List<Arc> dragArcStart = new List<Arc>();
			List<Arc> dragArcEnd = new List<Arc>();
			List<ArcTap> dragArcTaps = new List<ArcTap>();
	
			foreach (Note note in selection)
			{
				if (TryGetDistance(note, mousePos, out float distance)
					&& Mathf.Abs(distance - minDistance) <= dragPosCombineThreshold
					&& Mathf.Abs(note.Timing - timing) <= 1)
				{
					if (note is Tap)
					{
						dragTaps.Add(note);
					}
					else if (note is Hold)
					{
						dragHolds.Add(note);
					}
					else if (note is Arc arc)
					{
						dragArcStart.Add(arc);
					}
					else if (note is ArcTap arcTap)
					{
						dragArcTaps.Add(arcTap);
					}
				}
	
				if (note is Arc arcEnd && TryGetScreenEndPosition(arcEnd, out Vector2 endScreenPos))
				{
					float dx = mouseX - endScreenPos.x;
					float dy = mouseY - endScreenPos.y;
					float endDistance = dy * dy + dx * dx;
					if (Mathf.Abs(endDistance - minDistance) <= dragPosCombineThreshold
						&& Mathf.Abs(arcEnd.EndTiming - timing) <= 1)
					{
						dragArcEnd.Add(arcEnd);
					}
				}
			}
	
			if (dragArcStart.Count > 0 || dragArcEnd.Count > 0)
			{
				await DragArcs(timing, dragArcStart, dragArcEnd, confirm, cancel);
			}
			else if (dragTaps.Count > 0)
			{
				if (Settings.SnapFloorNoteWithGrid.Value)
				{
					await DragFloatLanes(timing, dragTaps, confirm, cancel);
				}
				else
				{
					await DragLanes(dragTaps, confirm, cancel);
				}
			}
			else if (dragHolds.Count > 0)
			{
				if (Settings.SnapFloorNoteWithGrid.Value)
				{
					await DragFloatLanes(timing, dragHolds, confirm, cancel);
				}
				else
				{
					await DragLanes(dragHolds, confirm, cancel);
				}
			}
			else if (dragArcTaps.Count > 0)
			{
				await DragArctaps(timing, dragArcTaps, confirm, cancel, cycleSkyNoteMode);
			}
		}
	
		private async UniTask DragArcs(int timing, List<Arc> dragArcStart, List<Arc> dragArcEnd, SubAction confirm, SubAction cancel)
		{
			List<(ArcEvent, ArcEvent)> events = new List<(ArcEvent, ArcEvent)>();
			for (int i = 0; i < dragArcStart.Count; i++)
			{
				Arc arc = dragArcStart[i];
				ArcEvent clone = arc.Clone();
				if (clone is Arc clonedArc)
				{
					events.Add((arc, clone));
					dragArcStart[i] = clonedArc;
				}
			}
			for (int i = 0; i < dragArcEnd.Count; i++)
			{
				Arc arc = dragArcEnd[i];
				ArcEvent clone = arc.Clone();
				if (clone is Arc clonedArc)
				{
					events.Add((arc, clone));
					dragArcEnd[i] = clonedArc;
				}
			}
	
			EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.Drag.Position"), null, null, events);
	
			(bool wasSuccessful, Vector2 _) result = await Services.Cursor.RequestVerticalSelection(
				confirm,
				cancel,
				timing,
				pos =>
				{
					foreach (Arc arc in dragArcStart)
					{
						arc.XStart = pos.x;
						arc.YStart = pos.y;
					}
					foreach (Arc arc in dragArcEnd)
					{
						arc.XEnd = pos.x;
						arc.YEnd = pos.y;
					}
					command.Execute();
				});
	
			if (result.wasSuccessful)
			{
				Services.History.AddCommand(command);
			}
			else
			{
				command.Undo();
			}
		}
	
		private async UniTask DragLanes(List<Note> dragNotes, SubAction confirm, SubAction cancel)
		{
			List<(ArcEvent, ArcEvent)> events = new List<(ArcEvent, ArcEvent)>();
			for (int i = 0; i < dragNotes.Count; i++)
			{
				Note note = dragNotes[i];
				ArcEvent clone = note.Clone();
				if (clone is Note clonedNote)
				{
					events.Add((note, clone));
					dragNotes[i] = clonedNote;
				}
			}
	
			EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.Drag.Position"), null, null, events);
	
			(bool wasSuccessful, int _) result = await Services.Cursor.RequestLaneSelection(
				confirm,
				cancel,
				lane =>
				{
					foreach (Note note in dragNotes)
					{
						if (note is Tap tap)
						{
							tap.Lane = lane;
						}
						else if (note is Hold hold)
						{
							hold.Lane = lane;
						}
					}
					command.Execute();
				});
	
			if (result.wasSuccessful)
			{
				Services.History.AddCommand(command);
			}
			else
			{
				command.Undo();
			}
		}
	
		private async UniTask DragFloatLanes(int timing, List<Note> dragNotes, SubAction confirm, SubAction cancel)
		{
			List<(ArcEvent, ArcEvent)> events = new List<(ArcEvent, ArcEvent)>();
			for (int i = 0; i < dragNotes.Count; i++)
			{
				Note note = dragNotes[i];
				ArcEvent clone = note.Clone();
				if (clone is Note clonedNote)
				{
					events.Add((note, clone));
					dragNotes[i] = clonedNote;
				}
			}
	
			EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.Drag.Position"), null, null, events);
	
			(bool wasSuccessful, Vector2 _) result = await Services.Cursor.RequestVerticalSelection(
				confirm,
				cancel,
				timing,
				position =>
				{
					float lane = ArcFormula.ArcXToLane(position.x);
					foreach (Note note in dragNotes)
					{
						if (note is Tap tap)
						{
							tap.Lane = lane;
						}
						else if (note is Hold hold)
						{
							hold.Lane = lane;
						}
					}
					command.Execute();
				});
	
			if (result.wasSuccessful)
			{
				Services.History.AddCommand(command);
			}
			else
			{
				command.Undo();
			}
		}
	
		/// <summary>Moves the given arc taps to a new vertical position under SnapToExisting, Free, or Connected parent-arc mode.</summary>
		private async UniTask DragArctaps(int timing, List<ArcTap> dragArctap, SubAction confirm, SubAction cancel, SubAction cycleMode)
		{
			PositionArctapMode mode = PositionArctapMode.SnapToExisting;
			List<Arc> oldParentArcs = new List<Arc>();
			Vector2 oldPosition = Vector2.zero;
			List<(ArcEvent, ArcEvent)> events = new List<(ArcEvent, ArcEvent)>();
	
			for (int i = 0; i < dragArctap.Count; i++)
			{
				ArcTap arcTap = dragArctap[i];
				ArcEvent clone = arcTap.Clone();
				if (clone is ArcTap clonedArcTap)
				{
					events.Add((arcTap, clone));
					dragArctap[i] = clonedArcTap;
				}
				if (!oldParentArcs.Contains(arcTap.Arc))
				{
					oldParentArcs.Add(arcTap.Arc);
					oldPosition = new Vector2(arcTap.Arc.ArcXAt(timing), arcTap.Arc.ArcYAt(timing));
				}
			}
	
			List<Arc> snappableArcs = Services.Gameplay.Chart
				.GetAll<Arc>()
				.Where(arc => arc.IsTrace && arc.Timing <= timing && timing <= arc.EndTiming)
				.ToList();
	
			Arc freeArc = new Arc();
			freeArc.Timing = timing;
			freeArc.EndTiming = timing + 1;
			freeArc.LineType = Values.CreateArcTypeMode.Value;
			freeArc.Color = Values.CreateArcColorMode.Value;
			freeArc.Sfx = "none";
			freeArc.IsTrace = true;
			freeArc.TimingGroup = Values.EditingTimingGroup.Value;
	
			EventCommand command = new EventCommand(string.Empty, null, null, events);
			ArcEvent[] freeArcEvents = new ArcEvent[] { freeArc };
			EventCommand addcmd = new EventCommand(string.Empty, freeArcEvents, null, null);
	
			void UpdateNotes(Vector2 pos)
			{
				if (mode == PositionArctapMode.SnapToExisting)
				{
					Arc closest = snappableArcs[0];
					float minDistance = float.MaxValue;
					foreach (Arc arc in snappableArcs)
					{
						float dx = arc.ArcXAt(timing) - pos.x;
						float dy = arc.ArcYAt(timing) - pos.y;
						float distance = dy * dy + dx * dx;
						if (minDistance > distance)
						{
							minDistance = distance;
							closest = arc;
						}
					}
					foreach (ArcTap arcTap in dragArctap)
					{
						arcTap.Arc = closest;
						if (arcTap.TimingGroup != closest.TimingGroup)
						{
							arcTap.TimingGroup = closest.TimingGroup;
						}
					}
				}
				else
				{
					if (mode == PositionArctapMode.Free)
					{
						freeArc.XStart = pos.x;
						freeArc.XEnd = pos.x;
						freeArc.YStart = pos.y;
						freeArc.YEnd = pos.y;
						foreach (ArcTap arcTap in dragArctap)
						{
							arcTap.Arc = freeArc;
							if (arcTap.TimingGroup != freeArc.TimingGroup)
							{
								arcTap.TimingGroup = freeArc.TimingGroup;
							}
						}
					}
					else if (mode == PositionArctapMode.Connected)
					{
						freeArc.XStart = pos.x;
						freeArc.XEnd = oldPosition.x;
						freeArc.YStart = pos.y;
						freeArc.YEnd = oldPosition.y;
						foreach (ArcTap arcTap in dragArctap)
						{
							arcTap.Arc = freeArc;
							arcTap.Timing = timing;
							if (arcTap.TimingGroup != freeArc.TimingGroup)
							{
								arcTap.TimingGroup = freeArc.TimingGroup;
							}
						}
					}
					Services.Gameplay.Chart.UpdateEvents(freeArcEvents);
				}
			}
	
			Action<Vector2> update = pos =>
			{
				if (cycleMode.WasExecuted)
				{
					switch (mode)
					{
						case PositionArctapMode.SnapToExisting:
							addcmd.Execute();
							mode = PositionArctapMode.Free;
							break;
						case PositionArctapMode.Free:
							mode = PositionArctapMode.Connected;
							break;
						case PositionArctapMode.Connected:
							addcmd.Undo();
							mode = PositionArctapMode.SnapToExisting;
							break;
						default:
						{
							PositionArctapMode oldMode = mode;
							mode = PositionArctapMode.SnapToExisting;
							if (oldMode != PositionArctapMode.SnapToExisting)
							{
								addcmd.Undo();
							}
							break;
						}
					}
				}
				UpdateNotes(pos);
				command.Execute();
			};
	
			(bool wasSuccessful, Vector2 point) result = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing, update);
			if (result.wasSuccessful)
			{
				if (mode != PositionArctapMode.SnapToExisting)
				{
					_ = new ArcEvent[] { freeArc };
				}
	
				UpdateNotes(result.point);
	
				List<ArcEvent> toRemove = null;
				foreach (Arc arc in oldParentArcs)
				{
					if (arc == null)
					{
						continue;
					}
					if (arc.Timing < arc.EndTiming - 1)
					{
						continue;
					}
					if (arc.XStart != arc.XEnd)
					{
						continue;
					}
					if (arc.YStart != arc.YEnd)
					{
						continue;
					}
					if (Services.Gameplay.Chart.GetAll<ArcTap>().Where(arcTap => arcTap.Arc == arc).Count() == 0)
					{
						if (toRemove == null)
						{
							toRemove = new List<ArcEvent>();
						}
						toRemove.Add(arc);
					}
				}
	
				EventCommand removeCommand = new EventCommand(string.Empty, null, toRemove, null);
				command.Execute();
				removeCommand.Execute();
				Services.History.AddCommandWithoutExecuting(
					new CombinedCommand(
						I18n.S("Compose.Notify.History.Drag.Position"),
						new ICommand[] { command, addcmd, removeCommand }));
			}
			else
			{
				command.Undo();
			}
		}
	
		private void Awake()
		{
			Services.Selection.OnSelectionChange += OnSelectionChange;
			gameplayData.OnChartEdit += OnChartEdit;
		}
	
		private void OnDestroy()
		{
			Services.Selection.OnSelectionChange -= OnSelectionChange;
			gameplayData.OnChartEdit -= OnChartEdit;
		}
	
		private void OnChartEdit()
		{
			OnSelectionChange(Services.Selection.SelectedNotes);
		}
	
		private void OnSelectionChange(HashSet<Note> selection)
		{
			if (selection.Count != 1)
			{
				targetShort = null;
				targetLong = null;
				shortMarker.gameObject.SetActive(false);
				longMarker.gameObject.SetActive(false);
				return;
			}
	
			Note note = selection.First();
			if (note is LongNote longNote)
			{
				longMarker.gameObject.SetActive(true);
				shortMarker.gameObject.SetActive(false);
				targetLong = longNote;
				targetShort = null;
				longMarker.SetTiming(longNote.Timing, longNote.EndTiming);
			}
			else
			{
				shortMarker.gameObject.SetActive(true);
				longMarker.gameObject.SetActive(false);
				targetShort = note;
				targetLong = null;
				shortMarker.SetTiming(targetShort.Timing);
			}
		}
	
		/// <summary>Computes the squared screen-space distance from the mouse to a note, returning false when the note lies off-screen.</summary>
		private bool TryGetDistance(Note note, Vector2 mousePos, out float distance)
		{
			if (note is Hold hold)
			{
				int chartTiming = Services.Gameplay.Audio.ChartTiming;
				double floorPosition = note.TimingGroupInstance.GetFloorPosition(chartTiming);
				float startZ = note.ZPos(floorPosition);
				float endZ = hold.EndZPos(floorPosition);
				if ((startZ < -100f && endZ < -100f) || (startZ > 53.5f && endZ > 53.5f))
				{
					distance = float.MaxValue;
					return false;
				}
	
				float startX = ArcFormula.LaneToWorldX(hold.Lane);
				float endX = ArcFormula.LaneToWorldX(hold.Lane);
				Camera camera = Services.Gameplay.Camera.GameplayCamera;
				Vector3 start = camera.WorldToScreenPoint(new Vector3(startX, 0f, startZ));
				Camera camera2 = Services.Gameplay.Camera.GameplayCamera;
				Vector3 end = camera2.WorldToScreenPoint(new Vector3(endX, 0f, endZ));
				Line line = new Line
				{
					Start = new Vector2(start.x, start.y),
					End = new Vector2(end.x, end.y)
				};
				Vector2 closest = VerticalGridHelper.ClosestPointToLine(line, mousePos);
				float dx = mousePos.x - closest.x;
				float dy = mousePos.y - closest.y;
				distance = dy * dy + dx * dx;
				return true;
			}
	
			if (TryGetScreenPosition(note, out Vector2 screenPos))
			{
				float dx = mousePos.x - screenPos.x;
				float dy = mousePos.y - screenPos.y;
				distance = dy * dy + dx * dx;
				return true;
			}
	
			distance = float.MaxValue;
			return false;
		}
	
		private bool TryGetDistanceToArcEnd(Arc arc, Vector2 mousePos, out float distance)
		{
			if (TryGetScreenEndPosition(arc, out Vector2 screenPos))
			{
				float dx = mousePos.x - screenPos.x;
				float dy = mousePos.y - screenPos.y;
				distance = dy * dy + dx * dx;
				return true;
			}
	
			distance = float.MaxValue;
			return false;
		}
	
		private bool TryGetScreenPosition(Note note, out Vector2 screenPos)
		{
			screenPos = default;
			int chartTiming = Services.Gameplay.Audio.ChartTiming;
			double floorPosition = note.TimingGroupInstance.GetFloorPosition(chartTiming);
			float z = note.ZPos(floorPosition);
			if (z < -100f || z > 53.5f)
			{
				return false;
			}
	
			float x;
			float y;
			if (note is ArcTap arcTap)
			{
				x = arcTap.WorldX;
				y = arcTap.WorldY;
			}
			else if (note is Tap tap)
			{
				x = ArcFormula.LaneToWorldX(tap.Lane);
				y = 0f;
			}
			else if (note is Arc arc)
			{
				x = arc.WorldXAt(arc.Timing);
				y = arc.WorldYAt(arc.Timing);
			}
			else
			{
				return false;
			}
	
			Vector3 position = Services.Gameplay.Camera.GameplayCamera.WorldToScreenPoint(new Vector3(x, y, z));
			screenPos = new Vector2(position.x, position.y);
			return true;
		}
	
		private bool TryGetScreenEndPosition(Arc note, out Vector2 screenPos)
		{
			screenPos = default;
			int chartTiming = Services.Gameplay.Audio.ChartTiming;
			double floorPosition = note.TimingGroupInstance.GetFloorPosition(chartTiming);
			float z = note.EndZPos(floorPosition);
			if (z < -100f || z > 53.5f)
			{
				return false;
			}
	
			int endTiming = note.EndTiming + 1;
			float x = note.WorldXAt(endTiming);
			float y = note.WorldYAt(endTiming);
			Vector3 position = Services.Gameplay.Camera.GameplayCamera.WorldToScreenPoint(new Vector3(x, y, z));
			screenPos = new Vector2(position.x, position.y);
			return true;
		}
	
		private IEnumerable<Note> GetSelection()
		{
			HashSet<Note> selectedNotes = Services.Selection.SelectedNotes;
			if (selectedNotes != null && selectedNotes.Count > 0)
			{
				return Services.Selection.SelectedNotes;
			}
			return Services.Gameplay.Chart.GetRenderingNotes();
		}
	
		private PositionArctapMode CycleArctapMode(PositionArctapMode mode)
		{
			return mode switch
			{
				PositionArctapMode.Free => PositionArctapMode.Connected,
				PositionArctapMode.SnapToExisting => PositionArctapMode.Free,
				_ => PositionArctapMode.SnapToExisting,
			};
		}
	
		public Dragging()
		{
			snappableArcs = new List<(Arc, Vector2)>();
			pairedArcs = new List<Arc>(32);
			pairedArcTaps = new List<ArcTap>(32);
			pairings = new List<(Arc, ArcTap, float)>(32);
		}
	}
	
}