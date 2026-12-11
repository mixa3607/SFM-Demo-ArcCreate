using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Unity component that owns the scene's post-processing effect controllers and hands them to scenecontrol scripts and the scenecontrol deserializer.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmySingleton]
	[MoonSharpUserData]
	public class PostProcessing : MonoBehaviour
	{
		[SerializeField]
		private AutoExposureController autoExposure;
	
		[SerializeField]
		private BloomController bloom;
	
		[SerializeField]
		private ChromaticAberrationController chromaticAberration;
	
		[SerializeField]
		private ColorGradingController colorGrading;
	
		[SerializeField]
		private DepthOfFieldController depthOfField;
	
		[SerializeField]
		private GrainController grain;
	
		[SerializeField]
		private LensDistortionController lensDistortion;
	
		[SerializeField]
		private MotionBlurController motionBlur;
	
		[SerializeField]
		private VignetteController vignette;
	
		[SerializeField]
		private PostProcessLayer layer;
	
		[SerializeField]
		private PostProcessVolume volume;
	
		public AutoExposureController AutoExposure
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(autoExposure);
				EnablePostProcess();
				return autoExposure;
			}
		}
	
		public BloomController Bloom
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(bloom);
				EnablePostProcess();
				return bloom;
			}
		}
	
		public ChromaticAberrationController ChromaticAberration
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(chromaticAberration);
				EnablePostProcess();
				return chromaticAberration;
			}
		}
	
		public ColorGradingController ColorGrading
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(colorGrading);
				EnablePostProcess();
				return colorGrading;
			}
		}
	
		public DepthOfFieldController DepthOfField
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(depthOfField);
				EnablePostProcess();
				return depthOfField;
			}
		}
	
		public GrainController Grain
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(grain);
				EnablePostProcess();
				return grain;
			}
		}
	
		public LensDistortionController LensDistortion
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(lensDistortion);
				EnablePostProcess();
				return lensDistortion;
			}
		}
	
		public MotionBlurController MotionBlur
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(motionBlur);
				EnablePostProcess();
				return motionBlur;
			}
		}
	
		public VignetteController Vignette
		{
			get
			{
				Services.Scenecontrol.AddReferencedController(vignette);
				EnablePostProcess();
				return vignette;
			}
		}
	
		/// <summary>Resolves a serialized effect key such as "bloom" to its controller, registers it as referenced, and returns null for unknown keys.</summary>
		[MoonSharpHidden]
		public ISceneController CreateFromTypeName(string type)
		{
			switch (type)
			{
				case "autoExposure":
					Services.Scenecontrol.AddReferencedController(autoExposure);
					EnablePostProcess();
					return autoExposure;
				case "bloom":
					Services.Scenecontrol.AddReferencedController(bloom);
					EnablePostProcess();
					return bloom;
				case "chromaticAberration":
					Services.Scenecontrol.AddReferencedController(chromaticAberration);
					EnablePostProcess();
					return chromaticAberration;
				case "colorGrading":
					Services.Scenecontrol.AddReferencedController(colorGrading);
					EnablePostProcess();
					return colorGrading;
				case "depthOfField":
					Services.Scenecontrol.AddReferencedController(depthOfField);
					EnablePostProcess();
					return depthOfField;
				case "grain":
					Services.Scenecontrol.AddReferencedController(grain);
					EnablePostProcess();
					return grain;
				case "lensDistortion":
					Services.Scenecontrol.AddReferencedController(lensDistortion);
					EnablePostProcess();
					return lensDistortion;
				case "motionBlur":
					Services.Scenecontrol.AddReferencedController(motionBlur);
					EnablePostProcess();
					return motionBlur;
				case "vignette":
					Services.Scenecontrol.AddReferencedController(vignette);
					EnablePostProcess();
					return vignette;
				default:
					return null;
			}
		}
	
		/// <summary>Enables the post-process layer and volume unless advanced graphics are disabled in settings.</summary>
		[MoonSharpHidden]
		public void EnablePostProcess()
		{
			layer.enabled = !Settings.DisableAdvancedGraphics.Value;
			volume.enabled = !Settings.DisableAdvancedGraphics.Value;
		}
	
		[MoonSharpHidden]
		public void DisablePostProcess()
		{
			layer.enabled = false;
			volume.enabled = false;
		}
	
		/// <summary>Assigns each controller its serialized type key so exports and deserialization can map it back.</summary>
		private void Awake()
		{
			autoExposure.SerializedType = "autoExposure";
			bloom.SerializedType = "bloom";
			chromaticAberration.SerializedType = "chromaticAberration";
			colorGrading.SerializedType = "colorGrading";
			depthOfField.SerializedType = "depthOfField";
			grain.SerializedType = "grain";
			lensDistortion.SerializedType = "lensDistortion";
			motionBlur.SerializedType = "motionBlur";
			vignette.SerializedType = "vignette";
		}
	}
	
}