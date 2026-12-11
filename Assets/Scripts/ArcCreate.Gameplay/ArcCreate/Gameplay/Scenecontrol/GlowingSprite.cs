using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Sprite renderer wrapper whose base color is set by GlowingSpriteController and whose output alpha is scaled per-frame by a glow factor.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class GlowingSprite : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer sprite;
	
		public Color Color { get; set; } = Color.white;
	
		/// <summary>Applies the glow by multiplying the base color's alpha with the given factor while preserving RGB.</summary>
		public void ApplyGlow(float alpha)
		{
			sprite.color = new Color(Color.r, Color.g, Color.b, alpha * Color.a);
		}
	}
	
}