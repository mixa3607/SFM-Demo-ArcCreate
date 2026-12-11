using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Note group for lane taps that maintains bidirectional links to arc taps within a ±1ms timing window for connection-line rendering.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class TapNoteGroup : ShortNoteGroup<Tap>
	{
		public override void SetupNotes()
		{
			for (int i = 0; i < Notes.Count; i++)
			{
				SetupConnection(Notes[i]);
			}
		}
	
		protected override void OnAdd(Tap note)
		{
			SetupConnection(note);
		}
	
		protected override void OnUpdate(Tap note)
		{
			SetupConnection(note);
		}
	
		protected override void OnRemove(Tap note)
		{
			RemoveConnection(note);
		}
	
		/// <summary>Rebuilds the tap's arc-tap links by clearing existing connections, pairing with arc taps in the ±1ms window, then recalculating floor position.</summary>
		private void SetupConnection(Tap note)
		{
			RemoveConnection(note);
			foreach (ArcTap arcTap in Services.Chart.FindByTiming<ArcTap>(note.Timing - 1, note.Timing + 1))
			{
				note.ConnectedArcTaps.Add(arcTap);
				arcTap.ConnectedTaps.Add(note);
			}
			note.Rebuild();
		}
	
		private void RemoveConnection(Tap note)
		{
			foreach (ArcTap arcTap in note.ConnectedArcTaps)
			{
				arcTap.ConnectedTaps.Remove(note);
			}
			note.ConnectedArcTaps.Clear();
		}
	}
	
}