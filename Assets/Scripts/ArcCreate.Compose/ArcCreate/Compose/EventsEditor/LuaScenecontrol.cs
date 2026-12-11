using MoonSharp.Interpreter;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>MoonSharp userdata wrapper passed to Lua scenecontrol handlers, mirroring a ScenecontrolEvent's timing, timing group, type name, and arguments.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-49-01-609Z-6f69c850", Notes = 0)]
	[MoonSharpUserData]
	internal class LuaScenecontrol
	{
		public int Timing { get; set; }
	
		public int TimingGroup { get; set; }
	
		/// <summary>Handler arguments padded with empty strings up to the scenecontrol type's declared argument count.</summary>
		public object[] Args { get; set; }
	
		/// <summary>Scenecontrol event's typename string, exposed to Lua as the command kind.</summary>
		public string Type { get; set; }
	}
	
}