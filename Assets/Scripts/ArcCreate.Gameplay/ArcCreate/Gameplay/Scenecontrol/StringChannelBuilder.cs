using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Lua-exposed singleton factory (aliased as "StringChannel") used by Scenecontrol controllers to instantiate empty or constant KeyStringChannel instances.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	[EmmyDoc("Class for creating string channels")]
	[EmmySingleton]
	[EmmyAlias("StringChannel")]
	[MoonSharpUserData]
	public class StringChannelBuilder
	{
		[EmmyDoc("Creates an empty keyframe string channel")]
		public static KeyStringChannel Create()
		{
			return new KeyStringChannel();
		}
	
		[EmmyDoc("Creates constant string channel")]
		public static StringChannel Constant(string value)
		{
			KeyStringChannel channel = new KeyStringChannel();
			channel.AddKey(int.MinValue, value);
			return channel;
		}
	}
	
}