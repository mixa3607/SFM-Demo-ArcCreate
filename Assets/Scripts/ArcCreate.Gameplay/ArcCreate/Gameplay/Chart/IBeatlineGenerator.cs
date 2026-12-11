using System.Collections.Generic;

namespace ArcCreate.Gameplay.Chart
{
	/// <summary>Generates the Beatline positions for a timing group; implemented by GameplayBeatlineGenerator and consumed by BeatlineDisplay.LoadFromTimingGroup.</summary>
	public interface IBeatlineGenerator
	{
		/// <summary>Yields every beatline for the timing group between the chart start and the given audio length in milliseconds.</summary>
		IEnumerable<Beatline> Generate(TimingGroup tg, int audioLength);
	}
	
}