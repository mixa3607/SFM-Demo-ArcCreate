using System;
using System.Collections.Generic;
using System.Linq;
using ArcCreate.Compose.History;
using ArcCreate.Compose.Navigation;
using ArcCreate.Compose.Selection;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.Editing
{
	/// <summary>Editor action bound to "d"/Delete that removes the selected notes via a single undoable EventCommand.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[EditorScope("Delete")]
	public class Delete
	{
		/// <summary>Collects the selection plus dependent arc taps into one EventCommand, also dropping a degenerate parent arc when its last tap is removed.</summary>
		[KeybindHint(null, Priority = 7000)]
		[EditorAction("Execute", true, new string[] { "d", "<del>" })]
		[SelectionService.RequireSelection]
		public void Execute()
		{
			List<ArcEvent> events = new List<ArcEvent>();
			foreach (Note note in Services.Selection.SelectedNotes)
			{
				events.Add(note);
	
				if (note is Arc arc)
				{
					events.AddRange(Services.Gameplay.Chart.GetAll<ArcTap>().Where(tap => tap.Arc == arc));
				}
	
				if (note is ArcTap arcTap && arcTap.Arc != null)
				{
					Arc parentArc = arcTap.Arc;
					if (parentArc.Timing >= parentArc.EndTiming - 1 && parentArc.XStart == parentArc.XEnd && parentArc.YStart == parentArc.YEnd)
					{
						IEnumerable<ArcTap> arcTaps = Services.Gameplay.Chart.GetAll<ArcTap>().Where(tap => tap.Arc == arcTap.Arc);
						if (arcTaps.Count() > 1)
						{
							events.AddRange(arcTaps);
							events.RemoveAt(events.Count - 1);
						}
						else
						{
							events.Add(arcTap.Arc);
							events.AddRange(arcTaps);
						}
					}
				}
			}
	
			string name = I18n.S("Compose.Notify.History.DeleteNotes");
			EventCommand command = new EventCommand(name, null, events);
			Services.History.AddCommand(command);
			Services.Selection.RemoveFromSelection(events);
		}
	}
	
}