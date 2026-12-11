using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Serializable scenecontrol controller driving the post-process Chromatic Aberration effect from an Intensity channel and a fast-mode flag.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ChromaticAberrationController : PostProcessingController<ChromaticAberration>
	{
		/// <summary>Channel supplying the effect intensity sampled each update; defaults to a constant from DefaultIntensity.</summary>
		public ValueChannel Intensity { get; set; }
	
		/// <summary>Captured intensity value restored when the controller is reset.</summary>
		public float DefaultIntensity { get; set; }
	
		/// <summary>Captured fast-mode value restored when the controller is reset.</summary>
		public bool DefaultFastMode { get; set; }
	
		public override void EnableEffect(string[] effects)
		{
			TargetEffect.enabled.Override(true);
			for (int i = 0; i < effects.Length; i++)
			{
				if (effects[i].ToLower() == "intensity")
				{
					TargetEffect.intensity.overrideState = true;
				}
			}
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> serializedProperties = new List<object>();
			serializedProperties.Add(TargetEffect.enabled.value);
			serializedProperties.Add(TargetEffect.intensity.overrideState);
			serializedProperties.Add(serialization.AddUnitAndGetId(Intensity));
			serializedProperties.Add(TargetEffect.fastMode.value);
			return serializedProperties;
		}
	
		public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			bool enabled = (bool)properties[0];
			TargetEffect.enabled.Override(enabled && !Settings.DisableAdvancedGraphics.Value);
			TargetEffect.intensity.overrideState = (bool)properties[1];
			Intensity = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
			TargetEffect.fastMode.Override((bool)properties[3]);
		}
	
		public ChromaticAberrationController SetFastMode(bool fastMode)
		{
			TargetEffect.fastMode.Override(fastMode);
			return this;
		}
	
		public override void UpdateController(int timing)
		{
			TargetEffect.intensity.value = Intensity.ValueAt(timing);
		}
	
		protected override void Reset()
		{
			Intensity = new ConstantChannel(DefaultIntensity);
			TargetEffect.intensity.overrideState = false;
			TargetEffect.fastMode.overrideState = false;
			TargetEffect.fastMode.value = DefaultFastMode;
		}
	
		protected override void SetupDefault()
		{
			DefaultIntensity = TargetEffect.intensity.value;
			DefaultFastMode = TargetEffect.fastMode.value;
		}
	}
	
}