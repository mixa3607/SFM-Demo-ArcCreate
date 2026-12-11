using ArcCreate.Gameplay.Chart;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Base class for all chart events; stores beat timing and tracks which timing group the event belongs to, including a pending move from its previous group.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public abstract class ArcEvent
	{
		private int timingGroup = int.MinValue;
	
		public int Timing { get; set; }
	
		/// <summary>Group the event was assigned to before an edit moved it; int.MinValue means no group change is pending.</summary>
		public int TimingGroupChangedFrom { get; internal set; } = int.MinValue;
	
		/// <summary>Index of the timing group the event currently belongs to; assigning it records the previous group once so ChartService can relocate the event.</summary>
		public int TimingGroup
		{
			get
			{
				return timingGroup;
			}
			set
			{
				if (TimingGroupChangedFrom == int.MinValue)
				{
					TimingGroupChangedFrom = timingGroup;
				}
				timingGroup = value;
			}
		}
	
		/// <summary>Resolves the live TimingGroup object for this event's group index through Services.Chart.</summary>
		public TimingGroup TimingGroupInstance => Services.Chart.GetTimingGroup(timingGroup);
	
		/// <summary>Whether the owning timing group's properties suppress player judgment input for this event.</summary>
		public bool NoInput => TimingGroupInstance.GroupProperties.NoInput;
	
		/// <summary>True while the event has an unapplied move to a different timing group, as consumed by ChartService.UpdateEvents.</summary>
		public bool TimingGroupChanged
		{
			get
			{
				if (TimingGroupChangedFrom == int.MinValue)
				{
					return false;
				}
				return TimingGroupChangedFrom != timingGroup;
			}
		}
	
		/// <summary>Clears the recorded previous group once ChartService has finished relocating the event.</summary>
		public void ResetTimingGroupChangedFrom()
		{
			TimingGroupChangedFrom = int.MinValue;
		}
	
		public abstract ArcEvent Clone();
	
		/// <summary>Copies timing and timing-group state from another event, recording the original group so a pending move is detected.</summary>
		public virtual void Assign(ArcEvent newValues)
		{
			Timing = newValues.Timing;
			int newTimingGroup = newValues.timingGroup;
			if (TimingGroupChangedFrom == int.MinValue)
			{
				TimingGroupChangedFrom = timingGroup;
			}
			timingGroup = newTimingGroup;
		}
	}
	
}