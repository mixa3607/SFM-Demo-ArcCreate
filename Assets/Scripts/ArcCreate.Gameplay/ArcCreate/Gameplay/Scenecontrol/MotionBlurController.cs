using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Drives the motion blur post-processing effect's shutter angle and sample count from scenecontrol ValueChannels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class MotionBlurController : PostProcessingController<MotionBlur>
	{
		public ValueChannel ShutterAngle { get; set; }
	
		public ValueChannel SampleCount { get; set; }
	
		public float DefaultShutterAngle { get; set; }
	
		public float DefaultSampleCount { get; set; }
	
		public override void EnableEffect(string[] effects)
		{
			TargetEffect.enabled.Override(true);
			for (int i = 0; i < effects.Length; i++)
			{
				switch (effects[i].ToLower())
				{
				case "shutterangle":
					TargetEffect.shutterAngle.overrideState = true;
					break;
				case "samplecount":
					TargetEffect.sampleCount.overrideState = true;
					break;
				}
			}
		}
	
		public override void UpdateController(int timing)
		{
			TargetEffect.shutterAngle.value = ShutterAngle.ValueAt(timing);
			TargetEffect.sampleCount.value = (int)SampleCount.ValueAt(timing);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(TargetEffect.enabled.value);
			properties.Add(TargetEffect.shutterAngle.overrideState);
			properties.Add(TargetEffect.sampleCount.overrideState);
			properties.Add(serialization.AddUnitAndGetId(ShutterAngle));
			properties.Add(serialization.AddUnitAndGetId(SampleCount));
			return properties;
		}
	
		/// <summary>Restores effect state from the serialized property bag, disabling the effect when advanced graphics are turned off.</summary>
		public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			bool enabled = (bool)properties[0];
			TargetEffect.enabled.Override(enabled && !Settings.DisableAdvancedGraphics.Value);
			TargetEffect.shutterAngle.overrideState = (bool)properties[1];
			TargetEffect.sampleCount.overrideState = (bool)properties[2];
			ShutterAngle = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
			SampleCount = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
		}
	
		protected override void SetupDefault()
		{
			DefaultShutterAngle = TargetEffect.shutterAngle.value;
			DefaultSampleCount = TargetEffect.sampleCount.value;
		}
	
		protected override void Reset()
		{
			ShutterAngle = new ConstantChannel(DefaultShutterAngle);
			SampleCount = new ConstantChannel(DefaultSampleCount);
			TargetEffect.shutterAngle.overrideState = false;
			TargetEffect.sampleCount.overrideState = false;
		}
	}
	
}