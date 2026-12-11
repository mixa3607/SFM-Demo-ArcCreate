using System;
using UnityEngine;

namespace ArcCreate.Compose.EventsEditor
{
	/// <summary>Serializable camera preset that CameraViews.Select applies to the gameplay editor camera.</summary>
	[Serializable]
	public struct CameraViewProperty
	{
		/// <summary>Localization key resolved through I18n.S for the picker label and current-view text.</summary>
		public string Name;
	
		public bool Orthographic;
	
		/// <summary>Half vertical view size in world units; only meaningful when Orthographic is true.</summary>
		public float OrthographicSize;
	
		/// <summary>Editor camera position in world space assigned to Services.Gameplay.Camera.EditorCameraPosition.</summary>
		public Vector3 Position;
	
		/// <summary>Editor camera Euler rotation in degrees assigned to Services.Gameplay.Camera.EditorCameraRotation.</summary>
		public Vector3 Rotation;
	}
	
}