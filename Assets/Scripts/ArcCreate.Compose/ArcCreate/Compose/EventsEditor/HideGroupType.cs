using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Built-in "hidegroup" scenecontrol that animates note-group opacity via an internal key channel on the active note group.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class HideGroupType : IBuiltInScenecontrolType, IScenecontrolType
	{
		public string Typename => "hidegroup";
	
		/// <summary>Scenecontrol arguments; index 1 is the hide amount (0 = visible, 1 = fully hidden) and index 0 is unused.</summary>
		public string[] ArgumentNames => new string[2] { "unused", "hide" };
	
		/// <summary>Ensures an "internal" constant-eased channel exists on the target note group, then keys opacity to 1 - hide at the event timing.</summary>
		public void ExecuteCommand(ScenecontrolEvent ev)
		{
			int timing = ev.Timing;
			float hide = (float)ev.Arguments[1];
			IScenecontrolControl scenecontrol = Services.Gameplay.Scenecontrol;
			Scene scene = scenecontrol.Scene;
			NoteGroupController noteGroup = scene.GetNoteGroup(ev.TimingGroup);
			ValueChannel channel = noteGroup.Active.Find("internal");
			if (channel == null)
			{
				KeyChannel keyChannel = new KeyChannel();
				keyChannel = keyChannel.SetDefaultEasing("cnsti").AddKey(-999999, 1f);
				keyChannel.Name = "internal";
				noteGroup.Active = noteGroup.Active * keyChannel;
				channel = keyChannel;
			}
			((KeyChannel)channel).AddKey(timing, 1f - hide, null);
		}
	}
	
}