namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol contract for the gameplay track, exposing per-lane alpha channels and custom-skin selection so track controllers can be driven and serialized uniformly by Controller.</summary>
	public interface ITrackController : IController
	{
		bool EnableTrackModule { get; set; }
	
		/// <summary>Left edge alpha channel evaluated in the 0-255 range, divided by 255 before being written to the track's shader.</summary>
		ValueChannel EdgeLAlpha { get; set; }
	
		ValueChannel EdgeRAlpha { get; set; }
	
		ValueChannel Lane1Alpha { get; set; }
	
		ValueChannel Lane2Alpha { get; set; }
	
		ValueChannel Lane3Alpha { get; set; }
	
		ValueChannel Lane4Alpha { get; set; }
	
		/// <summary>Custom track skin name, serialized with the controller and reapplied on load; ignored for the persistent original track.</summary>
		string CustomSkin { get; set; }
	
		/// <summary>Pushes the six normalized (0-1) lane alpha values into the track sprite material.</summary>
		void UpdateLane(float edgeL, float edgeR, float lane1, float lane2, float lane3, float lane4);
	
		/// <summary>Applies a custom track skin by name; only effective on copies of the original persistent track controller.</summary>
		void ApplySkin(string customSkin);
	}
	
}