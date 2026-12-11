using UnityEngine;

namespace ArcCreate.Gameplay.Audio
{
	/// <summary>Concrete audio service contract registered as Services.Audio, extending IAudioControl with the backing AudioSource, clip load state, and per-frame timing synchronization.</summary>
	public interface IAudioService : IAudioControl
	{
		/// <summary>The AudioSource whose clip and timeline drive audio timing for the chart.</summary>
		AudioSource AudioSource { get; }
	
		/// <summary>True once an AudioClip has been assigned to the underlying AudioSource.</summary>
		bool IsLoaded { get; }
	
		/// <summary>Called each frame to recompute audio timing from DSP or AudioSource time, update the timing slider, and report audio end near the clip's end.</summary>
		void UpdateTime();
	}
	
}