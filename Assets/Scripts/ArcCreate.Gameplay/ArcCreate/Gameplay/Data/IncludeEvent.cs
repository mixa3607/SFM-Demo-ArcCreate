namespace ArcCreate.Gameplay.Data
{
	/// <summary>Chart event that includes another chart file, stored in the owning timing group's reference events by ArcChart.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class IncludeEvent : ArcEvent
	{
		/// <summary>Path of the chart file to include, copied from the raw include event during chart loading.</summary>
		public string File { get; set; }
	
		public override ArcEvent Clone()
		{
			return new IncludeEvent
			{
				Timing = Timing,
				TimingGroup = TimingGroup,
				File = File
			};
		}
	}
	
}