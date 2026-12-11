using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class ScreenWidthChannel : ValueChannel
{
	public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
	{
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		return null;
	}

	public override float ValueAt(int timing)
	{
		return Services.Camera.GameplayCamera.pixelWidth;
	}

	protected override IEnumerable<ValueChannel> GetChildrenChannels()
	{
		yield break;
	}

	public ScreenWidthChannel()
	{
	}
}
