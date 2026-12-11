using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmySingleton]
	[EmmyDoc("Class for creating different triggers")]
	[EmmyAlias("Trigger")]
	[MoonSharpUserData]
	public class TriggerBuilder
	{
		[EmmyDoc("Creates a trigger that activates on judgement events")]
		public static JudgementTrigger Judgement()
		{
			return new JudgementTrigger();
		}
	
		[EmmyDoc("Creates a trigger that activates based on the value of a ValueChannel")]
		public static ObserveTrigger Observe(ValueChannel channel)
		{
			return new ObserveTrigger(channel);
		}
	}
	
}