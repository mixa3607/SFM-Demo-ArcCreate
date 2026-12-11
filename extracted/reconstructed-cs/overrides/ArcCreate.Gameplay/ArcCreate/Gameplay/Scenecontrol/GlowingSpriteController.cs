using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
[EmmyDoc("Sprite controller for glowing objects. Mostly used to update objects internally by ArcCreate")]
public class GlowingSpriteController : SpriteController
{
	[SerializeField]
	private GlowingSprite glowingSprite;

	[MoonSharpHidden]
	public override void UpdateColor(Color color)
	{
		glowingSprite.Color = color;
	}

	public GlowingSpriteController()
	{
		IsPersistent = true;
	}
}
