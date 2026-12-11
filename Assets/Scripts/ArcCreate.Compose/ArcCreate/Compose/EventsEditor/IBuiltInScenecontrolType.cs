namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Contract for built-in scenecontrol commands registered by ScenecontrolLuaEnvironment, keyed by Typename and exposed to Lua via their ArgumentNames.</summary>
	public interface IBuiltInScenecontrolType : IScenecontrolType
	{
		/// <summary>Scenecontrol command name matching ScenecontrolEvent.Typename and used as the key in the scenecontrol type registry.</summary>
		string Typename { get; }
	
		/// <summary>Names of the command arguments, published through ScenecontrolTable.SetArgument for editor and Lua autocompletion.</summary>
		string[] ArgumentNames { get; }
	}
	
}