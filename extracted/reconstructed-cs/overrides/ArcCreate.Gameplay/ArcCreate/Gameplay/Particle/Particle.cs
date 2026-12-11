using UnityEngine;

namespace ArcCreate.Gameplay.Particle;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T19-40-37-795Z-03c6d177", Notes = 0)]
[RequireComponent(typeof(ParticleSystem))]
public class Particle : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer sprite;

	private ParticleSystem ps;

	private ParticleSystemRenderer render;

	private Transform cachedTransform;

	public Transform Transform => cachedTransform;

	public void Play()
	{
		ps.Play();
		if (sprite != null)
		{
			sprite.enabled = true;
		}
	}

	public void Emit(Vector3 position)
	{
		ParticleSystem.EmitParams emitParams = default;
		emitParams.position = ps.transform.InverseTransformPoint(position);
		emitParams.applyShapeToPosition = true;
		ps.Emit(emitParams, 1);
	}

	public void Stop()
	{
		ps.Stop();
		ps.Clear();
		if (sprite != null)
		{
			sprite.enabled = false;
		}
	}

	public void ApplyMaterial(Material material)
	{
		render.sharedMaterial = material;
	}

	public void ApplyColor(Color color1, Color color2)
	{
		ParticleSystem.MainModule main = ps.main;
		main.startColor = new ParticleSystem.MinMaxGradient(color1, color2);
		if (sprite != null)
		{
			color2.a = 1f;
			sprite.color = color2;
		}
	}

	private void Awake()
	{
		ps = GetComponent<ParticleSystem>();
		render = GetComponent<ParticleSystemRenderer>();
		cachedTransform = transform;
	}
}
