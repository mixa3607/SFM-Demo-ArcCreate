namespace ArcCreate.Gameplay.InputFeedback
{
	/// <summary>Exposes per-frame and per-hit visual feedback for player input, implemented by InputFeedbackService and consumed by the gameplay services.</summary>
	public interface IInputFeedbackService
	{
		/// <summary>Drives the feedback visuals each frame: fades active lane flashes and recycles pooled floatline effects.</summary>
		void UpdateInputFeedback();
	
		/// <summary>Flashes the feedback sprite for the given lane at its world X position; lanes outside the playable range are ignored.</summary>
		void LaneFeedback(int lane);
	
		/// <summary>Spawns a pooled floatline glow at the given vertical Y (clamped to the sky input height), skipping values below the minimum feedback threshold.</summary>
		void FloatlineFeedback(float verticalY);
	}
	
}