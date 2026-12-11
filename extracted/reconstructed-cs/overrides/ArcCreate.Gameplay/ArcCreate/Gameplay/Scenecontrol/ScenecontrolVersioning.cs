using System.Collections.Generic;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
internal class ScenecontrolVersioning : ISerializableUnit
{
	private EnabledFeatures features;

	public EnabledFeatures Features => features;

	public ScenecontrolVersioning(EnabledFeatures features)
	{
		this.features = features;
	}

	public void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		this.features = (EnabledFeatures)(long)properties[0];
	}

	public List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		list.Add((long)features);
		return list;
	}
}
