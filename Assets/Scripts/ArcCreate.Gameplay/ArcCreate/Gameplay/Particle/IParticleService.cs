using ArcCreate.Gameplay.Data;
using ArcCreate.Gameplay.Judgement;
using UnityEngine;

namespace ArcCreate.Gameplay.Particle
{
	/// <summary>Contract for spawning judgement/arc/hold particles and applying their skins, implemented by ParticleService and resolved through Services.</summary>
	public interface IParticleService
	{
		/// <summary>Drives the early/late text fade and returns long-note particles whose expiry has passed to their pools.</summary>
		void UpdateParticles();
	
		/// <summary>Returns early on a miss, otherwise emits the tap or SFX tap particle at the camera-projected position so it draws in front of gameplay.</summary>
		void PlayTapParticle(Vector3 worldPosition, JudgementResult result, bool isSFX);
	
		/// <summary>Filters by the judgement display settings, emits the matching MAX/PERFECT/GOOD/MISS text particle, and shows the EARLY/LATE indicator or the millisecond offset.</summary>
		void PlayTextParticle(Vector3 worldPosition, JudgementResult result, Option<int> offset);
	
		/// <summary>Spawns or refreshes an arc particle keyed by color id when the classic arc particle setting is on, and by the note reference otherwise.</summary>
		void PlayArcParticle(int colorId, LongNote reference, Vector3 worldPosition);
	
		/// <summary>Gets or refreshes the hold particle bound to the note and extends its expiry by the persist duration.</summary>
		void PlayHoldParticle(LongNote reference, Vector3 worldPosition);
	
		void SetTapParticleSkin(Texture particleTexture);
	
		void SetTapSfxParticleSkin(Texture sfxParticleTexture);
	
		/// <summary>Applies the hold/classic-arc particle colors and gradients, then rebuilds both pools and clears their active schedules.</summary>
		void SetHoldParticleSkin(Color colorMin, Color colorMax, Gradient fromGradient, Gradient toGradient, Color colorGrid);
	}
	
}