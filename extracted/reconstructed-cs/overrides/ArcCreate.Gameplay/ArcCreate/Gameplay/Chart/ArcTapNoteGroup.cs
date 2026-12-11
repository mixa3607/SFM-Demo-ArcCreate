using System.Collections.Generic;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Chart;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class ArcTapNoteGroup : ShortNoteGroup<ArcTap>
{
	public override void SetupNotes()
	{
		foreach (ArcTap note in Notes)
		{
			SetupConnection(note);
		}
	}

	protected override void OnAdd(ArcTap note)
	{
		SetupConnection(note);
	}

	protected override void OnUpdate(ArcTap note)
	{
		SetupConnection(note);
	}

	protected override void OnRemove(ArcTap note)
	{
		RemoveConnection(note);
	}

	private void SetupConnection(ArcTap note)
	{
		RemoveConnection(note);
		foreach (Tap tap in Services.Chart.FindByTiming<Tap>(note.Timing - 1, note.Timing + 1))
		{
			note.ConnectedTaps.Add(tap);
			tap.ConnectedArcTaps.Add(note);
			tap.Rebuild();
		}
	}

	private void RemoveConnection(ArcTap note)
	{
		foreach (Tap tap in note.ConnectedTaps)
		{
			tap.ConnectedArcTaps.Remove(note);
			tap.Rebuild();
		}
		note.ConnectedTaps.Clear();
	}
}
