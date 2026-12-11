using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol;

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
		List<object> list = new List<object>();
		list.Add(TargetEffect.enabled.value);
		list.Add(TargetEffect.shutterAngle.overrideState);
		list.Add(TargetEffect.sampleCount.overrideState);
		list.Add(serialization.AddUnitAndGetId(ShutterAngle));
		list.Add(serialization.AddUnitAndGetId(SampleCount));
		return list;
	}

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
