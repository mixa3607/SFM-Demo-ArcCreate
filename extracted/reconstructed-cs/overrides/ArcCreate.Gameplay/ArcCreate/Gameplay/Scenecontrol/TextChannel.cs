using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
[EmmyDoc("Channel defining text at any given input value. Used for controlling TextController's text content")]
[MoonSharpUserData]
public abstract class TextChannel : ISerializableUnit
{
	public abstract int MaxLength { get; }

	[MoonSharpHidden]
	public abstract char[] ValueAt(int timing, out int length, out bool hasChanged);

	[MoonSharpHidden]
	public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);

	[MoonSharpHidden]
	public abstract void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization);

	void ISerializableUnit.DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		DeserializeProperties(properties, deserialization);
	}
}
