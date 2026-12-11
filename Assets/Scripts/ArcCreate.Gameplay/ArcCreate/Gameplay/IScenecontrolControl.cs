using ArcCreate.ChartFormat;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Gameplay
{
	/// <summary>Exposes the scenecontrol scene, post-processing, and serialization entry points consumed by GameplayManager and implemented by ScenecontrolService.</summary>
	public interface IScenecontrolControl
	{
		/// <summary>Set once the scenecontrol scene has finished its asynchronous load tasks, gating gameplay updates.</summary>
		bool IsLoaded { get; }
	
		Scene Scene { get; }
	
		PostProcessing PostProcessing { get; }
	
		Context Context { get; }
	
		/// <summary>Directory used to resolve relative asset paths referenced by scenecontrol definitions.</summary>
		string ScenecontrolFolder { get; set; }
	
		/// <summary>Clears cached scene assets, disables post-processing, and cleans every referenced controller.</summary>
		void Clean();
	
		/// <summary>Serializes all referenced controllers to a JSON string, or null when none are registered.</summary>
		string Export();
	
		/// <summary>Deserializes scenecontrol units from JSON and registers each resulting controller.</summary>
		void Import(string json, IFileAccessWrapper fileAccess = null);
	
		/// <summary>Marks the control as not loaded and flips IsLoaded once the scene's pending load tasks complete.</summary>
		void WaitForSceneLoad();
	}
	
}