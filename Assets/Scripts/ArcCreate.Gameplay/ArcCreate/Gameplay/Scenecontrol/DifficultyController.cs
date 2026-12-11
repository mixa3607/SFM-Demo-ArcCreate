using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Text controller for difficulty text. Mostly used to update objects internally by ArcCreate")]
	[MoonSharpUserData]
	public class DifficultyController : TextController
	{
		[SerializeField]
		private GameplayData gameplayData;
	
		[MoonSharpHidden]
		public override void Reset()
		{
			base.Reset();
			Text = TextChannelBuilder.Constant(gameplayData.DifficultyName.Value);
			EnableTextModule = true;
		}
	}
	
}