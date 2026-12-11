using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class HideGroupType : IBuiltInScenecontrolType, IScenecontrolType
{
	public string Typename => "hidegroup";

	public string[] ArgumentNames => new string[2] { "unused", "hide" };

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
