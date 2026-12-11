namespace ArcCreate.Gameplay.Particle
{
	/// <summary>Pairs a pooled particle instance with the time it should be recycled; ParticleService keeps these in its playing-particle dictionaries and prunes expired entries each update.</summary>
	public struct ParticleSchedule
	{
		/// <summary>The pooled particle currently playing on behalf of this schedule entry.</summary>
		public Particle Particle;
	
		/// <summary>Time.time value at which ParticleService stops the particle and returns it to its pool; refreshed on every replay of a persistent arc/hold note.</summary>
		public float ExpireAt;
	}
	
}