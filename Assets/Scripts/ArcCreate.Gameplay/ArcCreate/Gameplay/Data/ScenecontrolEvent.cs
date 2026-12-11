using System.Collections.Generic;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Timed scenecontrol command parsed from the chart, stored in ScenecontrolService's sorted event list and applied by its controllers.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ScenecontrolEvent : ArcEvent
	{
		/// <summary>Command name from the chart's scenecontrol statement, used by ScenecontrolService to resolve which controller handles the event.</summary>
		public string Typename { get; set; }
	
		/// <summary>Raw argument values for the command, kept as objects because each scenecontrol command expects a different argument shape.</summary>
		public List<object> Arguments { get; set; }
	
		public override ArcEvent Clone()
		{
			return new ScenecontrolEvent
			{
				Timing = Timing,
				Typename = Typename,
				Arguments = new List<object>(Arguments),
				TimingGroup = TimingGroup,
			};
		}
	
		public override void Assign(ArcEvent newValue)
		{
			base.Assign(newValue);
			ScenecontrolEvent scenecontrolEvent = newValue as ScenecontrolEvent;
			Typename = scenecontrolEvent.Typename;
			Arguments = scenecontrolEvent.Arguments;
		}
	}
	
}