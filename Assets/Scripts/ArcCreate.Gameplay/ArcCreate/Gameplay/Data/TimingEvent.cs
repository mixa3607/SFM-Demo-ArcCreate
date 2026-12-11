namespace ArcCreate.Gameplay.Data
{
	/// <summary>BPM change event within a timing group; TimingGroup uses its Bpm, Divisor and FloorPosition to convert between timings and floor positions.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class TimingEvent : ArcEvent
	{
		/// <summary>Accumulated floor position at this event's timing, recomputed by TimingGroup whenever the timing list changes.</summary>
		public double FloorPosition { get; set; }
	
		/// <summary>Tempo in beats per minute active from this event until the next one; values above 10000 suppress beatlines.</summary>
		public float Bpm { get; set; }
	
		/// <summary>Beat subdivision used when generating beatlines (e.g. 4 for quarter beats).</summary>
		public float Divisor { get; set; }
	
		public override ArcEvent Clone()
		{
			TimingEvent timingEvent = new TimingEvent();
			timingEvent.Timing = Timing;
			timingEvent.Bpm = Bpm;
			timingEvent.Divisor = Divisor;
			timingEvent.TimingGroup = TimingGroup;
			return timingEvent;
		}
	
		public override void Assign(ArcEvent newValues)
		{
			base.Assign(newValues);
			TimingEvent timingEvent = (TimingEvent)newValues;
			Bpm = timingEvent.Bpm;
			Divisor = timingEvent.Divisor;
		}
	}
	
}