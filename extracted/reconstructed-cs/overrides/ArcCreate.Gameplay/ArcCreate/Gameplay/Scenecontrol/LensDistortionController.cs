using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
[MoonSharpUserData]
public class LensDistortionController : PostProcessingController<LensDistortion>
{
	public ValueChannel Intensity { get; set; }

	public ValueChannel IntensityX { get; set; }

	public ValueChannel IntensityY { get; set; }

	public ValueChannel CenterX { get; set; }

	public ValueChannel CenterY { get; set; }

	public ValueChannel Scale { get; set; }

	public float DefaultIntensity { get; set; }

	public float DefaultIntensityX { get; set; }

	public float DefaultIntensityY { get; set; }

	public float DefaultCenterX { get; set; }

	public float DefaultCenterY { get; set; }

	public float DefaultScale { get; set; }

	public override void EnableEffect(string[] effects)
	{
		TargetEffect.enabled.Override(true);
		if (effects.Length <= 0)
		{
			return;
		}
		for (int i = 0; i < effects.Length; i++)
		{
			switch (effects[i].ToLower())
			{
			case "intensity":
				TargetEffect.intensity.overrideState = true;
				break;
			case "intensityx":
				TargetEffect.intensityX.overrideState = true;
				break;
			case "intensityy":
				TargetEffect.intensityY.overrideState = true;
				break;
			case "centerx":
				TargetEffect.centerX.overrideState = true;
				break;
			case "centery":
				TargetEffect.centerY.overrideState = true;
				break;
			case "scale":
				TargetEffect.scale.overrideState = true;
				break;
			}
		}
	}

	public override void UpdateController(int timing)
	{
		TargetEffect.intensity.value = Intensity.ValueAt(timing);
		TargetEffect.intensityX.value = IntensityX.ValueAt(timing);
		TargetEffect.intensityY.value = IntensityY.ValueAt(timing);
		TargetEffect.centerX.value = CenterX.ValueAt(timing);
		TargetEffect.centerY.value = CenterY.ValueAt(timing);
		TargetEffect.scale.value = Scale.ValueAt(timing);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		list.Add(TargetEffect.enabled.value);
		list.Add(TargetEffect.intensity.overrideState);
		list.Add(TargetEffect.intensityX.overrideState);
		list.Add(TargetEffect.intensityY.overrideState);
		list.Add(TargetEffect.centerX.overrideState);
		list.Add(TargetEffect.centerY.overrideState);
		list.Add(TargetEffect.scale.overrideState);
		list.Add(serialization.AddUnitAndGetId(Intensity));
		list.Add(serialization.AddUnitAndGetId(IntensityX));
		list.Add(serialization.AddUnitAndGetId(IntensityY));
		list.Add(serialization.AddUnitAndGetId(CenterX));
		list.Add(serialization.AddUnitAndGetId(CenterY));
		list.Add(serialization.AddUnitAndGetId(Scale));
		return list;
	}

	public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		TargetEffect.enabled.Override((bool)properties[0] && !Settings.DisableAdvancedGraphics.Value);
		TargetEffect.intensity.overrideState = (bool)properties[1];
		TargetEffect.intensityX.overrideState = (bool)properties[2];
		TargetEffect.intensityY.overrideState = (bool)properties[3];
		TargetEffect.centerX.overrideState = (bool)properties[4];
		TargetEffect.centerY.overrideState = (bool)properties[5];
		TargetEffect.scale.overrideState = (bool)properties[6];
		Intensity = deserialization.GetUnitFromId<ValueChannel>(properties[7]);
		IntensityX = deserialization.GetUnitFromId<ValueChannel>(properties[8]);
		IntensityY = deserialization.GetUnitFromId<ValueChannel>(properties[9]);
		CenterX = deserialization.GetUnitFromId<ValueChannel>(properties[10]);
		CenterY = deserialization.GetUnitFromId<ValueChannel>(properties[11]);
		Scale = deserialization.GetUnitFromId<ValueChannel>(properties[12]);
	}

	protected override void SetupDefault()
	{
		DefaultIntensity = TargetEffect.intensity.value;
		DefaultIntensityX = TargetEffect.intensityX.value;
		DefaultIntensityY = TargetEffect.intensityY.value;
		DefaultCenterX = TargetEffect.centerX.value;
		DefaultCenterY = TargetEffect.centerY.value;
		DefaultScale = TargetEffect.scale.value;
	}

	protected override void Reset()
	{
		Intensity = new ConstantChannel(DefaultIntensity);
		IntensityX = new ConstantChannel(DefaultIntensityX);
		IntensityY = new ConstantChannel(DefaultIntensityY);
		CenterX = new ConstantChannel(DefaultCenterX);
		CenterY = new ConstantChannel(DefaultCenterY);
		Scale = new ConstantChannel(DefaultScale);
		TargetEffect.intensity.overrideState = false;
		TargetEffect.intensityX.overrideState = false;
		TargetEffect.intensityY.overrideState = false;
		TargetEffect.centerX.overrideState = false;
		TargetEffect.centerY.overrideState = false;
		TargetEffect.scale.overrideState = false;
	}
}
