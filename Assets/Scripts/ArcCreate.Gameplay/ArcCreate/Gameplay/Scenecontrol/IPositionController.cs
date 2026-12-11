using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Supplies animated translation, rotation, and scale channels that Controller samples per timing and applies through UpdatePosition.</summary>
	public interface IPositionController : IController
	{
		/// <summary>When false, Controller skips position sampling and leaves the transform untouched.</summary>
		bool EnablePositionModule { get; set; }
	
		ValueChannel TranslationX { get; set; }
	
		ValueChannel TranslationY { get; set; }
	
		ValueChannel TranslationZ { get; set; }
	
		ValueChannel RotationX { get; set; }
	
		ValueChannel RotationY { get; set; }
	
		ValueChannel RotationZ { get; set; }
	
		ValueChannel ScaleX { get; set; }
	
		ValueChannel ScaleY { get; set; }
	
		ValueChannel ScaleZ { get; set; }
	
		Vector3 DefaultTranslation { get; }
	
		Quaternion DefaultRotation { get; }
	
		Vector3 DefaultScale { get; }
	
		/// <summary>Applies the sampled translation, rotation, and scale to the controller's transform.</summary>
		void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale);
	}
	
}