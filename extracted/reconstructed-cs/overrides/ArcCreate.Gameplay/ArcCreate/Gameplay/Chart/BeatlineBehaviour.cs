using UnityEngine;

namespace ArcCreate.Gameplay.Chart;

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
