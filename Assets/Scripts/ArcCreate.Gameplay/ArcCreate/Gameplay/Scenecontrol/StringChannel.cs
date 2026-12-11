using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	[EmmyDoc("Channel defining a string value at any given input timing value")]
	[MoonSharpUserData]
	public abstract class StringChannel : ISerializableUnit
	{
		public abstract string ValueAt(int timing);
	
		[MoonSharpHidden]
		public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);
	
		[MoonSharpHidden]
		public abstract void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization);
	
		void ISerializableUnit.DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			DeserializeProperties(properties, deserialization);
		}
	}
	
}