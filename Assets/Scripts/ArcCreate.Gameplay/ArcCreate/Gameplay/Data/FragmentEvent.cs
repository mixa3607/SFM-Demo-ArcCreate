namespace ArcCreate.Gameplay.Data
{
	/// <summary>Timed chart event that references an external chart fragment file, inheriting timing and timing-group data from ArcEvent.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class FragmentEvent : ArcEvent
	{
		/// <summary>Path or identifier of the chart fragment file associated with this event.</summary>
		public string File { get; set; }
	
		public override ArcEvent Clone()
		{
			return new FragmentEvent
			{
				Timing = Timing,
				TimingGroup = TimingGroup,
				File = File,
			};
		}
	}
	
}