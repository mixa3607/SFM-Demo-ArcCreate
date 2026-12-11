using System.Collections.Generic;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol object that round-trips through ScenecontrolSerialization and ScenecontrolDeserialization, addressing referenced units by their integer id.</summary>
	public interface ISerializableUnit
	{
		/// <summary>Returns the ordered property payload; nested unit references are registered through ScenecontrolSerialization.AddUnitAndGetId so they serialize as ids.</summary>
		List<object> SerializeProperties(ScenecontrolSerialization serialization);
	
		/// <summary>Rebuilds state from the property payload, resolving referenced unit ids via ScenecontrolDeserialization and gating optional data by the active enabled features.</summary>
		void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization);
	}
	
}