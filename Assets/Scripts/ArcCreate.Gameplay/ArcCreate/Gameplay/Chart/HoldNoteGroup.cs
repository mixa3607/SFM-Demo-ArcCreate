using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Per-timing-group container for Hold notes, instantiated and loaded by TimingGroup; inherits all timing and floor-position range-tree lookup from LongNoteGroup and needs no extra per-note bookkeeping.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class HoldNoteGroup : LongNoteGroup<Hold>
	{
		public override void SetupNotes()
		{
		}
	
		protected override void OnAdd(Hold note)
		{
		}
	
		protected override void OnRemove(Hold note)
		{
		}
	
		protected override void OnUpdate(Hold note)
		{
		}
	}
	
}