using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	[EmmySingleton]
	[EmmyDoc("Class for creating text channels")]
	[EmmyAlias("TextChannel")]
	public class TextChannelBuilder
	{
		[EmmyDoc("Creates an empty keyframe text channel")]
		public static KeyTextChannel Create()
		{
			return new KeyTextChannel();
		}
	
		[EmmyDoc("Creates a constant text channel")]
		public static TextChannel Constant(string value)
		{
			return new ConstantTextChannel(value);
		}
	
		[EmmyDoc("Creates a text channel that display a value. Beware of floating point precision")]
		public static TextChannel FromValue(ValueChannel channel, int maxLength = 10, int precision = 0)
		{
			return new ValueToTextChannel(channel, maxLength, precision);
		}
	}
	
}