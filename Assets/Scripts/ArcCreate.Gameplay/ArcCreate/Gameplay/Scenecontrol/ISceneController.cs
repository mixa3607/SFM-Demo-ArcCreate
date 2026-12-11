namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Contract for scene-controllable objects that ScenecontrolService ticks with chart timing and cleans when the scene is torn down or reset.</summary>
	public interface ISceneController : ISerializableUnit
	{
		/// <summary>Type discriminator written to scenecontrol save data so deserialization can reconstruct the concrete controller.</summary>
		string SerializedType { get; set; }
	
		/// <summary>Evaluates the active channel and every enabled module at the given chart timing and applies the resulting transform and visual state.</summary>
		void UpdateController(int timing);
	
		/// <summary>Destroys non-persistent controllers, or resets persistent ones back to their default channel values.</summary>
		void CleanController();
	}
	
}