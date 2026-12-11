using ArcCreate.Utility.ExternalAssets;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Gameplay.Skin
{
	/// <summary>ScriptableObject asset holding tap/SFX particle textures and hold-effect color/gradient settings; loaded by SkinService and applied via Services.Particle when a particle option is selected.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[CreateAssetMenu(fileName = "Particle", menuName = "Skin Option/Particle")]
	public class ParticleSkinOption : ScriptableObject
	{
		public string Name;
	
		[SerializeField]
		private Texture particleSkin;
	
		[SerializeField]
		private Texture sfxParticleSkin;
	
		/// <summary>Lower-bound color of the hold particle effect, passed to Services.Particle.SetHoldParticleSkin.</summary>
		public Color HoldEffectColorMin;
	
		/// <summary>Upper-bound color of the hold particle effect, interpolated with HoldEffectColorMin.</summary>
		public Color HoldEffectColorMax;
	
		/// <summary>Grid-line color used when rendering the hold particle effect.</summary>
		public Color HoldEffectColorGrid;
	
		public Gradient HoldEffectFromGradient;
	
		public Gradient HoldEffectToGradient;
	
		/// <summary>External tap particle texture resolved from the "Particles" subdirectory by RegisterExternalSkin.</summary>
		public ExternalTexture ParticleSkin { get; private set; }
	
		/// <summary>External tap SFX particle texture resolved from the "Particles" subdirectory by RegisterExternalSkin.</summary>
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
	
}