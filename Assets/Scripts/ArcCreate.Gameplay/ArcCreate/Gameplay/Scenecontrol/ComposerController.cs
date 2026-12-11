using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>HUD text controller whose content is the chart's composer metadata, sourced from GameplayData.Composer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	[EmmyDoc("Text controller for composer text. Mostly used to update objects internally by ArcCreate")]
	public class ComposerController : TextController
	{
		/// <summary>ScriptableObject supplying the chart's Composer string, which Reset binds into the text channel.</summary>
		[SerializeField]
		private GameplayData gameplayData;
	
		/// <summary>Restores base channels, then rebinds Text to a constant channel holding the current chart's composer value.</summary>
		[MoonSharpHidden]
		public override void Reset()
		{
			base.Reset();
			Text = TextChannelBuilder.Constant(gameplayData.Composer.Value);
		}
	}
	
}