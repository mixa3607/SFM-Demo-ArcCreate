using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Base scene-control controller that binds a PostProcessVolume effect of type T and drives its parameters from timing-valued channels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[EmmyAlias("PostProcessingController")]
	[MoonSharpUserData]
	public abstract class PostProcessingController<T> : MonoBehaviour, IPostProcessing, ISceneController, ISerializableUnit where T : PostProcessEffectSettings
	{
		/// <summary>Volume whose profile is searched at startup for the effect settings instance of type T.</summary>
		[SerializeField]
		private PostProcessVolume volume;
	
		/// <summary>Effect settings resolved from the volume profile in Start; null before startup runs.</summary>
		[MoonSharpHidden]
		private T targetEffect;
	
		public string SerializedType { get; set; }
	
		protected T TargetEffect => targetEffect;
	
		/// <summary>Resolves the effect from the volume profile, disables it, then captures defaults and resets channels.</summary>
		[MoonSharpHidden]
		public void Start()
		{
			volume.profile.TryGetSettings<T>(out targetEffect);
			targetEffect.enabled.Override(false);
			SetupDefault();
			Reset();
		}
	
		public abstract void EnableEffect(string[] effects);
	
		/// <summary>Applies channel values at the given timing only while the effect's enabled override is active.</summary>
		[MoonSharpHidden]
		public void TryUpdate(int timing)
		{
			if (targetEffect.enabled.overrideState)
			{
				UpdateController(timing);
			}
		}
	
		[MoonSharpHidden]
		public abstract void UpdateController(int timing);
	
		/// <summary>Clears the enabled override and restores all channel values to their captured defaults.</summary>
		[MoonSharpHidden]
		public void CleanController()
		{
			targetEffect.enabled.Override(false);
			Reset();
		}
	
		[MoonSharpHidden]
		public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);
	
		[MoonSharpHidden]
		public abstract void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization);
	
		/// <summary>Captures the effect's current parameter values as defaults for later resets.</summary>
		protected abstract void SetupDefault();
	
		/// <summary>Rebuilds all channels as constants from the captured defaults and clears the effect's override states.</summary>
		protected abstract void Reset();
	}
	
}