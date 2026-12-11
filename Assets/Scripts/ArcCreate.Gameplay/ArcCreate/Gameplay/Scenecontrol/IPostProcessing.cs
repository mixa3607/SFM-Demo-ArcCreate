namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scene-control contract for a post-processing effect that advances its animation each frame; implemented by PostProcessingController&lt;T&gt; and driven by the gameplay update loop.</summary>
	public interface IPostProcessing
	{
		/// <summary>Advances the effect to the given chart timing, typically only when the underlying PostProcessVolume setting is enabled.</summary>
		void TryUpdate(int timing);
	}
	
}