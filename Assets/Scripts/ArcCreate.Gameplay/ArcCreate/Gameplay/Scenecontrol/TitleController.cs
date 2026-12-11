using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Persistent text controller for the HUD title, resetting its text to a constant channel built from GameplayData.Title.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	[EmmyDoc("Controller for the HUD's title text")]
	public class TitleController : TextController
	{
		/// <summary>Gameplay data whose Title value supplies the HUD title text on each reset.</summary>
		[SerializeField]
		private GameplayData gameplayData;
	
		[MoonSharpHidden]
		public override void Reset()
		{
			base.Reset();
			Text = TextChannelBuilder.Constant(gameplayData.Title.Value);
			EnableTextModule = true;
		}
	
		public TitleController()
		{
			IsPersistent = true;
		}
	}
	
}