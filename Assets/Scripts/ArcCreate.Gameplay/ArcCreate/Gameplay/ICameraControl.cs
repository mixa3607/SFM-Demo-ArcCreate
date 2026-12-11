using UnityEngine;

namespace ArcCreate.Gameplay
{
	/// <summary>Camera surface exposed through IGameplayControl.Camera; CameraService implements it to drive the gameplay and UI cameras and to persist editor-camera view settings.</summary>
	public interface ICameraControl
	{
		/// <summary>Cameras that render the gameplay scene; CameraService fills this with its gameplay and UI cameras in Awake for viewport and enable toggles.</summary>
		Camera[] RenderingCameras { get; }
	
		/// <summary>When true the gameplay camera follows EditorCameraPosition/EditorCameraRotation instead of chart camera events.</summary>
		bool IsEditorCamera { get; set; }
	
		/// <summary>Switches both the gameplay and UI cameras between orthographic and perspective projection.</summary>
		bool IsOrthographic { get; set; }
	
		/// <summary>Orthographic half-height applied to both the gameplay and UI cameras when IsOrthographic is set.</summary>
		float OrthographicSize { get; set; }
	
		/// <summary>Local position applied to the gameplay camera while IsEditorCamera is true.</summary>
		Vector3 EditorCameraPosition { get; set; }
	
		/// <summary>Euler rotation applied to the gameplay camera while IsEditorCamera is true.</summary>
		Vector3 EditorCameraRotation { get; set; }
	
		/// <summary>The camera that renders the chart and gameplay objects; CameraService maps this to its background camera.</summary>
		Camera GameplayCamera { get; }
	
		/// <summary>The overlay camera that renders UI on top of GameplayCamera; CameraService maps this to its overlay camera.</summary>
		Camera UICamera { get; }
	}
	
}