using ArcCreate.Gameplay.Data;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>A named scenecontrol command handler invoked by ScenecontrolLuaEnvironment for each matching ScenecontrolEvent.</summary>
	public interface IScenecontrolType
	{
		/// <summary>Applies the scenecontrol's effect by scheduling channel keys for the event's timing and arguments.</summary>
		void ExecuteCommand(ScenecontrolEvent ev);
	}
	
}