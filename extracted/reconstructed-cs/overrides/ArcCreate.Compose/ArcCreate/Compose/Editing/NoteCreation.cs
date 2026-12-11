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

namespace ArcCreate.Compose.Editing;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-54-28-237Z-5102eaec", Notes = 0)]
[EditorScope("NoteCreation")]
public class NoteCreation : MonoBehaviour
{
	[SerializeField]
	private Transform previewTap;

	[SerializeField]
	private Transform previewHold;

	[SerializeField]
	private Transform previewArcTap;

	[SerializeField]
	private Transform previewArc;

	[SerializeField]
	private Transform previewTrace;

	private readonly HashSet<Arc> selectedArcs = new HashSet<Arc>();

	private bool AllowCreatingNoteBackwards => Settings.AllowCreatingNotesBackward.Value;

	[WhitelistScopes(new Type[]
	{
		typeof(TimelineService),
		typeof(GridService),
		typeof(CursorService),
		typeof(NotePallete),
		typeof(Mirror)
	})]
	[NotePallete.RequirePallete]
	[RequireGameplayLoaded]
	[KeybindHint("Cancel", Priority = 999998)]
	[KeybindHint("Confirm", Priority = 999999)]
	[KeybindHint(null, Priority = 5000)]
	[KeybindHint("ToggleFreeSky", Priority = 1000000)]
	[SubAction("Cancel", false, new string[] { "<esc>" })]
	[SubAction("ToggleFreeSky", false, new string[] { "<s>" })]
	[SubAction("Confirm", false, new string[] { "<mouse1>" })]
	[EditorAction("Start", false, new string[] { "<mouse1>" })]
	public async UniTask StartCreatingNote(EditorAction action)
	{
		int selectionSize = Services.Selection.SelectedNotes.Count;
		await UniTask.NextFrame();
		await UniTask.NextFrame();
		if (Services.Selection.SelectedNotes.Count == selectionSize && Services.Cursor.IsHittingLane)
		{
			CreateNoteMode mode = Values.CreateNoteMode.Value;
			if (mode == CreateNoteMode.ArcTap || selectionSize == 0)
			{
				SubAction confirm = action.GetSubAction("Confirm");
				SubAction cancel = action.GetSubAction("Cancel");
				SubAction toggleFreeSky = action.GetSubAction("ToggleFreeSky");
				switch (mode)
				{
				case CreateNoteMode.Tap:
					if (!Settings.SnapFloorNoteWithGrid.Value)
					{
						CreateTap();
					}
					else
					{
						toggleFreeSky.ForceDisabled = true;
						await CreateDecimalTap(confirm, cancel);
					}
					break;
				case CreateNoteMode.Hold:
					toggleFreeSky.ForceDisabled = true;
					if (Settings.SnapFloorNoteWithGrid.Value)
					{
						await CreateDecimalHold(confirm, cancel);
					}
					else
					{
						await CreateHold(confirm, cancel);
					}
					break;
				case CreateNoteMode.Arc:
					toggleFreeSky.ForceDisabled = true;
					await CreateArc(isArc: true, confirm, cancel);
					break;
				case CreateNoteMode.Trace:
					toggleFreeSky.ForceDisabled = true;
					await CreateArc(isArc: false, confirm, cancel);
					break;
				case CreateNoteMode.ArcTap:
					await CreateArcTap(toggleFreeSky, confirm, cancel);
					break;
				}
				Values.CreateNoteMode.Value = mode;
			}
		}
	}

	private void CreateTap()
	{
		int timing = Services.Cursor.CursorTiming;
		int lane = Services.Cursor.CursorLane;
		if (Settings.BlockOverlapNoteCreation.Value && HasOverlap(timing, lane))
		{
			Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Creation.Overlap"));
			return;
		}
		Tap tap = new Tap
		{
			Timing = timing,
			Lane = lane,
			TimingGroup = Values.EditingTimingGroup.Value
		};
		Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.CreateNote.Tap"), new ArcEvent[] { tap }));
	}

	private async UniTask CreateHold(SubAction confirm, SubAction cancel)
	{
		int timing = Services.Cursor.CursorTiming;
		int lane = Services.Cursor.CursorLane;
		if (Settings.BlockOverlapNoteCreation.Value && HasOverlap(timing, lane))
		{
			Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Creation.Overlap"));
			return;
		}
		Hold hold = new Hold
		{
			Timing = timing,
			EndTiming = timing + 1,
			Lane = lane,
			TimingGroup = Values.EditingTimingGroup.Value
		};
		IEnumerable<ArcEvent> events = new ArcEvent[] { hold };
		EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.CreateNote.Hold"), events);
		command.Execute();
		using (new NoteModifyTarget(new List<Note> { hold }))
		{
			previewHold.gameObject.SetActive(false);
			var (success, endTiming) = await Services.Cursor.RequestTimingSelection(confirm, cancel, delegate(int t)
			{
				hold.Timing = Math.Min(timing, t);
				hold.EndTiming = Math.Max(timing, t);
				Services.Gameplay.Chart.UpdateEvents(events);
			}, (int t) => t != timing && (AllowCreatingNoteBackwards || t > timing));
			previewHold.gameObject.SetActive(false);
			Services.Cursor.EnableLaneCursor = true;
			if (success)
			{
				hold.Timing = Math.Min(timing, endTiming);
				hold.EndTiming = Math.Max(timing, endTiming);
				Services.History.AddCommandWithoutExecuting(command);
			}
			else
			{
				command.Undo();
			}
		}
	}

	private async UniTask CreateDecimalTap(SubAction confirm, SubAction cancel)
	{
		int timing = Services.Cursor.CursorTiming;
		Tap tap = new Tap
		{
			Timing = timing,
			Lane = int.MinValue,
			TimingGroup = Values.EditingTimingGroup.Value
		};
		IEnumerable<ArcEvent> events = new ArcEvent[] { tap };
		using (new NoteModifyTarget(new List<Note> { tap }))
		{
			var (success, point) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing, delegate(Vector2 p)
			{
				previewTap.transform.localPosition = new Vector3(ArcFormula.ArcXToWorld(p.x), 0f, 0f);
			});
			previewTap.gameObject.SetActive(false);
			if (success)
			{
				tap.Lane = ArcFormula.ArcXToLane(point.x);
				Services.History.AddCommand(new EventCommand(I18n.S("Compose.Notify.History.CreateNote.Tap"), events));
			}
		}
	}

	private async UniTask CreateDecimalHold(SubAction confirm, SubAction cancel)
	{
		int timing = Services.Cursor.CursorTiming;
		int lane = Services.Cursor.CursorLane;
		Vector3 cursorWorldPosition = Services.Cursor.CursorWorldPosition;
		if (Settings.BlockOverlapNoteCreation.Value && HasOverlap(timing, lane))
		{
			Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Creation.Overlap"));
			return;
		}
		Hold hold = new Hold
		{
			Timing = timing,
			EndTiming = timing + 1,
			Lane = int.MinValue,
			TimingGroup = Values.EditingTimingGroup.Value
		};
		IEnumerable<ArcEvent> events = new ArcEvent[] { hold };
		EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.CreateNote.Hold"), events);
		using (new NoteModifyTarget(new List<Note> { hold }))
		{
			var (success, point) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing);
			previewHold.gameObject.SetActive(false);
			if (success)
			{
				hold.Lane = ArcFormula.ArcXToLane(point.x);
				command.Execute();
				var (success2, endTiming) = await Services.Cursor.RequestTimingSelection(confirm, cancel, delegate(int t)
				{
					hold.Timing = Math.Min(timing, t);
					hold.EndTiming = Math.Max(timing, t);
					Services.Gameplay.Chart.UpdateEvents(events);
				}, (int t) => t != timing && (AllowCreatingNoteBackwards || t > timing));
				Services.Cursor.EnableLaneCursor = true;
				if (success2)
				{
					hold.Timing = Math.Min(timing, endTiming);
					hold.EndTiming = Math.Max(timing, endTiming);
					Services.History.AddCommandWithoutExecuting(command);
				}
			}
		}
	}

	private async UniTask CreateArc(bool isArc, SubAction confirm, SubAction cancel)
	{
		int timing = Services.Cursor.CursorTiming;
		Arc arc = new Arc
		{
			Timing = timing,
			EndTiming = timing + 1,
			LineType = Values.CreateArcTypeMode.Value,
			Color = Values.CreateArcColorMode.Value,
			Sfx = "none",
			IsTrace = !isArc,
			TimingGroup = Values.EditingTimingGroup.Value
		};
		IEnumerable<ArcEvent> events = new ArcEvent[] { arc };
		EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.CreateNote.Arc"), events);
		command.Execute();
		using (new NoteModifyTarget(new List<Note> { arc }))
		{
			(isArc ? previewArc : previewTrace).gameObject.SetActive(false);
			var (success, point) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, arc.Timing, delegate(Vector2 p)
			{
				arc.XStart = p.x;
				arc.YStart = p.y;
				arc.XEnd = p.x;
				arc.YEnd = p.y;
				Services.Gameplay.Chart.UpdateEvents(events);
			});
			if (!success)
			{
				command.Undo();
				return;
			}
			arc.XStart = point.x;
			arc.YStart = point.y;
			var (success2, timing2) = await Services.Cursor.RequestTimingSelection(confirm, cancel, delegate(int t)
			{
				arc.Timing = Math.Min(timing, t);
				arc.EndTiming = Math.Max(timing, t);
				Services.Gameplay.Chart.UpdateEvents(events);
			}, (int t) => AllowCreatingNoteBackwards || t >= timing);
			if (!success2)
			{
				command.Undo();
				return;
			}
			arc.Timing = Math.Min(timing, timing2);
			arc.EndTiming = Math.Max(timing, timing2);
			var (success3, point2) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing2, delegate(Vector2 p)
			{
				if (timing > timing2)
				{
					arc.XStart = p.x;
					arc.YStart = p.y;
				}
				else
				{
					arc.XEnd = p.x;
					arc.YEnd = p.y;
				}
				Services.Gameplay.Chart.UpdateEvents(events);
			});
			(isArc ? previewArc : previewTrace).gameObject.SetActive(false);
			Services.Cursor.EnableLaneCursor = true;
			if (success3)
			{
				if (timing > timing2)
				{
					arc.XStart = point2.x;
					arc.YStart = point2.y;
				}
				else
				{
					arc.XEnd = point2.x;
					arc.YEnd = point2.y;
				}
				Services.History.AddCommandWithoutExecuting(command);
			}
			else
			{
				command.Undo();
			}
		}
	}

	private async UniTask CreateArcTap(SubAction toggleFreeSky, SubAction confirm, SubAction cancel)
	{
		bool blockOverlap = Settings.BlockOverlapNoteCreation.Value;
		int timing = Services.Cursor.CursorTiming;
		List<Arc> elligibleArcs = new List<Arc>();
		HashSet<Arc> selectedArcSet = Services.Gameplay.Chart.FindEventsWithinRange<ArcTap>(timing - 1, timing + 1, true).Select((ArcTap a) => a.Arc).ToHashSet();
		foreach (Note note in Services.Selection.SelectedNotes)
		{
			if (note is Arc arc && arc.Timing <= timing && timing <= arc.EndTiming && !selectedArcSet.Contains(arc))
			{
				elligibleArcs.Add(arc);
			}
		}
		bool arcsSelected = elligibleArcs.Count > 0;
		if (elligibleArcs.Count == 0)
		{
			foreach (Arc item in Services.Gameplay.Chart.GetAll<Arc>())
			{
				if (item.IsTrace && item.Timing <= timing && timing <= item.EndTiming && !selectedArcSet.Contains(item))
				{
					elligibleArcs.Add(item);
				}
			}
		}
		if (elligibleArcs.Count == 0)
		{
			toggleFreeSky.ForceDisabled = true;
			Arc arc = new Arc
			{
				Timing = timing,
				EndTiming = timing + 1,
				LineType = Values.CreateArcTypeMode.Value,
				Color = Values.CreateArcColorMode.Value,
				Sfx = "none",
				IsTrace = true,
				TimingGroup = Values.EditingTimingGroup.Value
			};
			ArcTap arctap = new ArcTap
			{
				Timing = timing,
				TimingGroup = Values.EditingTimingGroup.Value,
				Arc = arc
			};
			IEnumerable<ArcEvent> events = new ArcEvent[] { arctap, arc };
			EventCommand command = new EventCommand(I18n.S("Compose.Notify.History.CreateNote.ArcTap"), events);
			command.Execute();
			while (true)
			{
				var (success, point) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing, delegate(Vector2 p)
				{
					arc.XStart = p.x;
					arc.XEnd = p.x;
					arc.YStart = p.y;
					arc.YEnd = p.y;
					Services.Gameplay.Chart.UpdateEvents(events);
				});
				if (!success)
				{
					command.Undo();
					return;
				}
				if (blockOverlap && HasOverlap(timing, arctap))
				{
					Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Creation.Overlap"));
					continue;
				}
				arc.XStart = point.x;
				arc.XEnd = point.x;
				arc.YStart = point.y;
				arc.YEnd = point.y;
				Services.Gameplay.Chart.UpdateEvents(events);
				Services.History.AddCommandWithoutExecuting(command);
				return;
			}
		}
		toggleFreeSky.ForceDisabled = arcsSelected;
		Arc previewArcInstance = new Arc
		{
			Timing = timing,
			EndTiming = timing + 1,
			LineType = Values.CreateArcTypeMode.Value,
			Color = Values.CreateArcColorMode.Value,
			Sfx = "none",
			IsTrace = true,
			TimingGroup = Values.EditingTimingGroup.Value
		};
		ArcTap previewArcTapInstance = new ArcTap
		{
			Timing = timing,
			TimingGroup = elligibleArcs[0].TimingGroup,
			Arc = elligibleArcs[0]
		};
		IEnumerable<ArcEvent> events2 = new ArcEvent[] { previewArcTapInstance };
		EventCommand command2 = new EventCommand(I18n.S("Compose.Notify.History.CreateNote.ArcTap"), events2);
		bool freeSky = false;
		using (new NoteModifyTarget(new List<Note> { previewArcTapInstance }))
		{
			if (elligibleArcs.Count != 1 || !arcsSelected)
			{
				command2.Execute();
				while (true)
				{
					var (success, point) = await Services.Cursor.RequestVerticalSelection(confirm, cancel, timing, delegate(Vector2 p)
					{
						if (!arcsSelected && toggleFreeSky.WasExecuted)
						{
							freeSky = !freeSky;
						}
						if (!freeSky)
						{
							previewArcTapInstance.Arc = GetClosestArc(timing, elligibleArcs, p);
						}
						else
						{
							previewArcInstance.XStart = p.x;
							previewArcInstance.XEnd = p.x;
							previewArcInstance.YStart = p.y;
							previewArcInstance.YEnd = p.y;
							previewArcTapInstance.Arc = previewArcInstance;
						}
						Services.Gameplay.Chart.UpdateEvents(events2);
					});
					if (!success)
					{
						command2.Undo();
						break;
					}
					if (blockOverlap && HasOverlap(timing, previewArcTapInstance))
					{
						Services.Popups.Notify(Severity.Warning, I18n.S("Compose.Notify.Creation.Overlap"));
						continue;
					}
					if (!freeSky)
					{
						previewArcTapInstance.Arc = GetClosestArc(timing, elligibleArcs, point);
						Services.Gameplay.Chart.UpdateEvents(events2);
						Services.History.AddCommandWithoutExecuting(command2);
					}
					else
					{
						previewArcInstance.XStart = point.x;
						previewArcInstance.XEnd = point.x;
						previewArcInstance.YStart = point.y;
						previewArcInstance.YEnd = point.y;
						previewArcTapInstance.Arc = previewArcInstance;
						command2.Undo();
						events2 = new ArcEvent[] { previewArcInstance, previewArcTapInstance };
						command2 = new EventCommand(I18n.S("Compose.Notify.History.CreateNote.ArcTap"), events2);
						Services.History.AddCommand(command2);
					}
					break;
				}
			}
			else
			{
				Services.History.AddCommand(command2);
			}
		}
	}

	private Arc GetClosestArc(int timing, List<Arc> arcs, Vector2 arcPos)
	{
		Arc result = arcs[0];
		float minDistance = float.MaxValue;
		foreach (Arc arc in arcs)
		{
			float x = arc.ArcXAt(timing);
			float y = arc.ArcYAt(timing);
			float distance = (arcPos.y - y) * (arcPos.y - y) + (arcPos.x - x) * (arcPos.x - x);
			if (minDistance > distance)
			{
				minDistance = distance;
				result = arc;
			}
		}
		return result;
	}

	private void Awake()
	{
		Values.CreateNoteMode.OnValueChange += SwitchPreviewMode;
		Services.Selection.OnSelectionChange += OnSelectionChange;
	}

	private void OnDestroy()
	{
		Values.CreateNoteMode.OnValueChange -= SwitchPreviewMode;
		Services.Selection.OnSelectionChange -= OnSelectionChange;
	}

	private void SwitchPreviewMode(CreateNoteMode mode)
	{
		previewTap.gameObject.SetActive(mode == CreateNoteMode.Tap);
		previewHold.gameObject.SetActive(mode == CreateNoteMode.Hold);
		previewArc.gameObject.SetActive(mode == CreateNoteMode.Arc);
		previewArcTap.gameObject.SetActive(mode == CreateNoteMode.ArcTap);
		previewTrace.gameObject.SetActive(mode == CreateNoteMode.Trace);
	}

	private void OnSelectionChange(HashSet<Note> selection)
	{
		selectedArcs.Clear();
		foreach (Note note in selection)
		{
			if (note is Arc arc)
			{
				selectedArcs.Add(arc);
			}
		}
	}

	private bool HasOverlap(int timing, ArcTap creatingInstance)
	{
		float worldX = creatingInstance.WorldX;
		float worldY = creatingInstance.WorldY;
		foreach (Tap tap in Services.Gameplay.Chart.FindEventsWithinRange<Tap>(timing - 1, timing + 1, false))
		{
			if (!tap.TimingGroupInstance.GroupProperties.NoInput)
			{
				UnityEngine.Debug.Log(new Vector2(worldX, worldY).ToString() + " " + new Vector2(ArcFormula.LaneToWorldX(tap.Lane), 0f).ToString());
				if (AreOverlapping(new Vector2(worldX, worldY), new Vector2(ArcFormula.LaneToWorldX(tap.Lane), 0f)))
				{
					return true;
				}
			}
		}
		foreach (Hold hold in Services.Gameplay.Chart.FindEventsWithinRange<Hold>(timing - 1, timing + 1, false))
		{
			if (!hold.TimingGroupInstance.GroupProperties.NoInput && hold.Timing >= timing - 1 && hold.Timing <= timing + 1 && AreOverlapping(new Vector2(worldX, worldY), new Vector2(ArcFormula.LaneToWorldX(hold.Lane), 0f)))
			{
				return true;
			}
		}
		foreach (ArcTap arcTap in Services.Gameplay.Chart.FindEventsWithinRange<ArcTap>(timing - 1, timing + 1, false))
		{
			if (!arcTap.TimingGroupInstance.GroupProperties.NoInput && arcTap != creatingInstance && AreOverlapping(new Vector2(worldX, worldY), new Vector2(arcTap.WorldX, arcTap.WorldY)))
			{
				return true;
			}
		}
		return false;
	}

	private bool HasOverlap(int timing, int lane)
	{
		foreach (Tap tap in Services.Gameplay.Chart.FindEventsWithinRange<Tap>(timing - 1, timing + 1, false))
		{
			if (!tap.TimingGroupInstance.GroupProperties.NoInput && tap.Lane == (float)lane)
			{
				return true;
			}
		}
		foreach (Hold hold in Services.Gameplay.Chart.FindEventsWithinRange<Hold>(timing - 1, timing + 1, false))
		{
			if (!hold.TimingGroupInstance.GroupProperties.NoInput && hold.Lane == (float)lane && hold.Timing >= timing - 1 && hold.Timing <= timing + 1)
			{
				return true;
			}
		}
		foreach (ArcTap arcTap in Services.Gameplay.Chart.FindEventsWithinRange<ArcTap>(timing - 1, timing + 1, false))
		{
			if (!arcTap.TimingGroupInstance.GroupProperties.NoInput && AreOverlapping(new Vector2(arcTap.WorldX, arcTap.WorldY), new Vector2(ArcFormula.LaneToWorldX(lane), 0f)))
			{
				return true;
			}
		}
		return false;
	}

	private bool AreOverlapping(Vector2 v1, Vector2 v2)
	{
		float dx = v1.x - v2.x;
		float dy = v1.y - v2.y;
		return dy * dy + dx * dx <= 2f;
	}

	private void Update()
	{
		CreateNoteMode mode = Values.CreateNoteMode.Value;
		if (mode == CreateNoteMode.Idle)
		{
			return;
		}
		int cursorTiming = Services.Cursor.CursorTiming;
		int cursorLane = Services.Cursor.CursorLane;
		int timingGroup = Values.EditingTimingGroup.Value;
		Vector3 cursorWorldPosition = Services.Cursor.CursorWorldPosition;
		bool snapFloorNoteWithGrid = Settings.SnapFloorNoteWithGrid.Value;
		TimingGroup group = Services.Gameplay.Chart.GetTimingGroup(timingGroup);
		GroupProperties groupProperties = group.GroupProperties;
		float z = cursorWorldPosition.z;
		Vector3 fallDirection = groupProperties.FallDirection;
		Vector3 lanePosition = new Vector3(ArcFormula.LaneToWorldX(cursorLane) + z * fallDirection.x, z * fallDirection.y, z * fallDirection.z);
		Vector3 cursorPosition = new Vector3(cursorWorldPosition.x + z * fallDirection.x, z * fallDirection.y, z * fallDirection.z);
		Vector3 position = (snapFloorNoteWithGrid ? cursorPosition : lanePosition);
		Quaternion rotationIndividual = groupProperties.RotationIndividual;
		Vector3 scaleIndividual = groupProperties.ScaleIndividual;
		switch (mode)
		{
		case CreateNoteMode.Tap:
		{
			float tapSizeScalar = ArcFormula.CalculateTapSizeScalar(z);
			previewTap.localPosition = position;
			previewTap.localRotation = rotationIndividual;
			previewTap.localScale = new Vector3(scaleIndividual.x, tapSizeScalar * scaleIndividual.y, scaleIndividual.z);
			break;
		}
		case CreateNoteMode.Hold:
		{
			previewHold.localPosition = position;
			previewHold.localRotation = rotationIndividual;
			previewHold.localScale = new Vector3(scaleIndividual.x, scaleIndividual.y, scaleIndividual.z * 10f);
			break;
		}
		case CreateNoteMode.Arc:
		{
			Vector3 arcFallDirection = groupProperties.FallDirection;
			previewArc.localPosition = new Vector3(cursorWorldPosition.x + z * arcFallDirection.x, z * arcFallDirection.y + 1f, z * arcFallDirection.z);
			break;
		}
		case CreateNoteMode.Trace:
		{
			Vector3 traceFallDirection = groupProperties.FallDirection;
			previewTrace.localPosition = new Vector3(cursorWorldPosition.x + z * traceFallDirection.x, z * traceFallDirection.y + 1f, z * traceFallDirection.z);
			break;
		}
		case CreateNoteMode.ArcTap:
		{
			Arc arc = null;
			bool found = false;
			foreach (Arc selectedArc in selectedArcs)
			{
				if (selectedArc.Timing <= cursorTiming && cursorTiming <= selectedArc.EndTiming)
				{
					if (found)
					{
						arc = null;
						found = true;
						break;
					}
					arc = selectedArc;
					found = true;
				}
			}
			if (!found)
			{
				foreach (Arc anyArc in Services.Gameplay.Chart.GetAll<Arc>())
				{
					if (anyArc.IsTrace && anyArc.Timing <= cursorTiming && cursorTiming <= anyArc.EndTiming)
					{
						if (arc != null)
						{
							arc = null;
							break;
						}
						arc = anyArc;
					}
				}
			}
			if (arc == null)
			{
				previewArcTap.gameObject.SetActive(false);
				return;
			}
			previewArcTap.gameObject.SetActive(true);
			Vector3 arcTapFallDirection = groupProperties.FallDirection;
			previewArcTap.localPosition = new Vector3(arc.WorldXAt(cursorTiming) + z * arcTapFallDirection.x, arc.WorldYAt(cursorTiming) + z * arcTapFallDirection.y, z * arcTapFallDirection.z);
			previewArcTap.localRotation = rotationIndividual;
			previewArcTap.localScale = scaleIndividual;
			break;
		}
		}
	}
}
