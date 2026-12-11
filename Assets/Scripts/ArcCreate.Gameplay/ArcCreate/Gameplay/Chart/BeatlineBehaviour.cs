using UnityEngine;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Pooled MonoBehaviour wrapper that renders a single beatline sprite and exposes its color for BeatlineDisplay to drive each frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
	public class BeatlineBehaviour : MonoBehaviour
	{
		[SerializeField]
		private SpriteRenderer spriteRenderer;
	
		public void SetColor(Color color)
		{
			spriteRenderer.color = color;
		}
	}
	
}