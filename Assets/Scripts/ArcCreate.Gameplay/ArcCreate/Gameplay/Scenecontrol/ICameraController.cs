namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Contract for scene controllers that drive the game camera's field of view and tilt; resolved channel values are pushed to the camera via UpdateCamera.</summary>
	public interface ICameraController : IController
	{
		/// <summary>Whether the camera module is active; assigning FieldOfView or TiltFactor turns it on.</summary>
		bool EnableCameraModule { get; set; }
	
		/// <summary>Channel whose value is added to the camera's default field of view.</summary>
		ValueChannel FieldOfView { get; set; }
	
		/// <summary>Channel whose value multiplies the camera's tilt rotation.</summary>
		ValueChannel TiltFactor { get; set; }
	
		/// <summary>Baseline field of view (0) used before the FieldOfView channel offset is applied.</summary>
		float DefaultFieldOfView { get; }
	
		/// <summary>Pushes the resolved field-of-view offset and tilt factor to the game camera for the current frame.</summary>
		void UpdateCamera(float fieldOfView, float tilt);
	}
	
}