using System.Collections.Generic;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Flat serialized representation of one scenecontrol unit, produced by ScenecontrolSerialization and reconstructed by ScenecontrolDeserialization.</summary>
	public struct SerializedUnit
	{
		/// <summary>Discriminant string (e.g. "channel.sum", "trigger.observe") used to pick the concrete ISerializableUnit on deserialization.</summary>
		public string Type;
	
		/// <summary>Opaque property values consumed by ISerializableUnit.DeserializeProperties after the unit is instantiated from Type.</summary>
		public List<object> Properties;
	}
	
}