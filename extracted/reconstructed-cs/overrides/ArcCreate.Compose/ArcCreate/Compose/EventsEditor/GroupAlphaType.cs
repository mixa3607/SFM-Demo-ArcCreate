using System;
using ArcCreate.Gameplay;
using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Scenecontrol;

namespace ArcCreate.Compose.EventsEditor;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
public class GroupAlphaType : IBuiltInScenecontrolType, IScenecontrolType
{
	public string Typename => "groupalpha";

	public string[] ArgumentNames => new string[2] { "duration", "alpha" };

	public void ExecuteCommand(ScenecontrolEvent ev)
	{
		int timing = ev.Timing;
		int duration = (int)Math.Round((double)(float)ev.Arguments[0]);
		float alpha = (float)ev.Arguments[1];

		Scene scene = Services.Gameplay.Scenecontrol.Scene;
		NoteGroupController noteGroup = scene.GetNoteGroup(ev.TimingGroup);
		ValueChannel valueChannel = noteGroup.ColorA.Find("internal");
		if (valueChannel == null)
		{
			KeyChannel keyChannel = new KeyChannel();
			valueChannel = keyChannel.SetDefaultEasing("l").AddKey(-999999, 1f);
			valueChannel.Name = "internal";
			noteGroup.ColorA = noteGroup.ColorA * valueChannel;
		}

		KeyChannel alphaChannel = (KeyChannel)valueChannel;
		float value = alphaChannel.ValueAt(timing);
		alphaChannel.AddKey(timing, value);
		alphaChannel.AddKey(timing + duration, alpha / 255f);
	}
}
