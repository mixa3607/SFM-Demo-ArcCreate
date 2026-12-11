using System.Collections.Generic;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Serializable unit that persists the game's enabled feature flags as the first scenecontrol property.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	internal class ScenecontrolVersioning : ISerializableUnit
	{
		private EnabledFeatures features;
	
		public EnabledFeatures Features => features;
	
		public ScenecontrolVersioning(EnabledFeatures features)
		{
			this.features = features;
		}
	
		/// <summary>Restores the feature flags from the first serialized property, ignoring the passed-in fallback features.</summary>
		public void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			this.features = (EnabledFeatures)(long)properties[0];
		}
	
		public List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> serializedProperties = new List<object>();
			serializedProperties.Add((long)features);
			return serializedProperties;
		}
	}
	
}