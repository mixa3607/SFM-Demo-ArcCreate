using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Position controller for the beatlines sprite, exposing translation/rotation/scale channels that are consumed by Controller.UpdateController and mirrored on the X/Z axes when applied.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	[EmmyDoc("Controller for beatlines display")]
	public class BeatlinesController : Controller, IPositionController, IController
	{
		private ValueChannel translationX;
	
		private ValueChannel translationY;
	
		private ValueChannel translationZ;
	
		private ValueChannel rotationX;
	
		private ValueChannel rotationY;
	
		private ValueChannel rotationZ;
	
		private ValueChannel scaleX;
	
		private ValueChannel scaleY;
	
		private ValueChannel scaleZ;
	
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
	
		public Vector3 DefaultTranslation => Vector3.zero;
	
		public Quaternion DefaultRotation => Quaternion.identity;
	
		public Vector3 DefaultScale => Vector3.one;
	
		/// <summary>Set whenever any position channel is assigned, causing Controller to evaluate and apply the position channels each update.</summary>
		public bool EnablePositionModule { get; set; }
	
		/// <summary>Applies the sampled transform to the local transform, negating the X/Z translation and rotation components so beatlines mirror the playfield perspective.</summary>
		[MoonSharpHidden]
		public void UpdatePosition(Vector3 translation, Quaternion rotation, Vector3 scale)
		{
			translation.x *= -1f;
			rotation.x *= -1f;
			translation.z *= -1f;
			rotation.z *= -1f;
			base.transform.localPosition = translation;
			base.transform.localRotation = rotation;
			base.transform.localScale = scale;
		}
	}
	
}