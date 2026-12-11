using System.Collections.Generic;

namespace ArcCreate.Gameplay.Data;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
public class ScenecontrolEvent : ArcEvent
{
	public string Typename { get; set; }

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
