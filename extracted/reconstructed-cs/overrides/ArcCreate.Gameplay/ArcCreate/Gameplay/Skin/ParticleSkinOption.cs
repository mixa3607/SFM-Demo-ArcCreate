using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[CreateAssetMenu(fileName = "Particle", menuName = "Skin Option/Particle")]
public class ParticleSkinOption : ScriptableObject
{
	public string Name;

	[SerializeField]
	private Texture particleSkin;

	[SerializeField]
	private Texture sfxParticleSkin;

	public Color HoldEffectColorMin;

	public Color HoldEffectColorMax;

	public Color HoldEffectColorGrid;

	public Gradient HoldEffectFromGradient;

	public Gradient HoldEffectToGradient;

	public ExternalTexture ParticleSkin { get; private set; }

	public ExternalTexture SfxParticleSkin { get; private set; }

	internal void RegisterExternalSkin()
	{
		ParticleSkin = new ExternalTexture(particleSkin, "Particles");
		SfxParticleSkin = new ExternalTexture(sfxParticleSkin, "Particles");
	}

	internal async UniTask LoadExternalSkin()
	{
		await ParticleSkin.Load();
		await SfxParticleSkin.Load();
	}

	internal void UnloadExternalSkin()
	{
		ParticleSkin.Unload();
		SfxParticleSkin.Unload();
	}
}
