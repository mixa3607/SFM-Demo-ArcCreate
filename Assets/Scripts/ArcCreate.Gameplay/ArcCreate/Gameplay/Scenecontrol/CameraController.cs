using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Lua-scriptable scene controller whose camera channels are evaluated by Controller.UpdateController and pushed to Services.Camera through the external setters so scripted values never feed back into the gameplay camera's own events.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyDoc("Controller for the scene's camera")]
	[MoonSharpUserData]
	public class CameraController : Controller, ICameraController, IController, IPositionController
	{
		private ValueChannel fieldOfView;
	
		private ValueChannel tiltFactor;
	
		private ValueChannel translationX;
	
		private ValueChannel translationY;
	
		private ValueChannel translationZ;
	
		private ValueChannel rotationX;
	
		private ValueChannel rotationY;
	
		private ValueChannel rotationZ;
	
		private ValueChannel scaleX;
	
		private ValueChannel scaleY;
	
		private ValueChannel scaleZ;
	
		[EmmyDoc("Channel for the camera's field of view. Value of this channel is added to the camera's internal field of view value (Default is 0)")]
		public ValueChannel FieldOfView
		{
			get
			{
				return fieldOfView;
			}
			set
			{
				fieldOfView = value;
				EnableCameraModule = true;
			}
		}
	
		[EmmyDoc("Channel for the camera's tilt factor. Camera tilting rotation is multipled with the value of this channel (Default is 1)")]
		public ValueChannel TiltFactor
		{
			get
			{
				return tiltFactor;
			}
			set
			{
				tiltFactor = value;
				EnableCameraModule = true;
			}
		}
	
		public ValueChannel TranslationX
		{
			get
			{
				return translationX;
			}
			set
			{
				translationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationY
		{
			get
			{
				return translationY;
			}
			set
			{
				translationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel TranslationZ
		{
			get
			{
				return translationZ;
			}
			set
			{
				translationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationX
		{
			get
			{
				return rotationX;
			}
			set
			{
				rotationX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationY
		{
			get
			{
				return rotationY;
			}
			set
			{
				rotationY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel RotationZ
		{
			get
			{
				return rotationZ;
			}
			set
			{
				rotationZ = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleX
		{
			get
			{
				return scaleX;
			}
			set
			{
				scaleX = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleY
		{
			get
			{
				return scaleY;
			}
			set
			{
				scaleY = value;
				EnablePositionModule = true;
			}
		}
	
		public ValueChannel ScaleZ
		{
			get
			{
				return scaleZ;
			}
			set
			{
				scaleZ = value;
				EnablePositionModule = true;
			}
		}
	
		[MoonSharpHidden]
		public float DefaultFieldOfView => 0f;
	
		[MoonSharpHidden]
		public Vector3 DefaultTranslation => Vector3.zero;
	
		[MoonSharpHidden]
		public Quaternion DefaultRotation => Quaternion.identity;
	
		[MoonSharpHidden]
		public Vector3 DefaultScale => Vector3.one;
	
		public bool EnableCameraModule { get; set; }
	
		public bool EnablePositionModule { get; set; }
	
		/// <summary>Applies the evaluated field-of-view offset and tilt multiplier to the gameplay camera via its external property setter.</summary>
		[MoonSharpHidden]
		public void UpdateCamera(float fieldOfView, float tiltFactor)
		{
			Services.Camera.SetPropertiesExternal(fieldOfView, tiltFactor);
		}
	
		/// <summary>Applies the evaluated translation and rotation to the gameplay camera via its external transform setter; the scale argument is accepted for the shared IPositionController contract but intentionally ignored.</summary>
		[MoonSharpHidden]
		public void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			Services.Camera.SetTransformExternal(translation, rotation);
		}
	
		public CameraController()
		{
			IsPersistent = true;
		}
	}
	
}