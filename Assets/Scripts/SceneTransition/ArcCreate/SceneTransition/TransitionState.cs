namespace ArcCreate.SceneTransition
{
	/// <summary>Lifecycle phase of a scene switch driven by SceneTransitionManager, from Idle through show/load/hide back to Idle.</summary>
	public enum TransitionState
	{
		Idle,
		/// <summary>The target scene is active and the transition cover is being hidden.</summary>
		Ending,
		/// <summary>The transition cover is being shown before the new scene loads.</summary>
		Starting,
		/// <summary>The cover is shown and the target scene is loading in the background.</summary>
		Waiting,
		ReadyToEnd
	}
	
}