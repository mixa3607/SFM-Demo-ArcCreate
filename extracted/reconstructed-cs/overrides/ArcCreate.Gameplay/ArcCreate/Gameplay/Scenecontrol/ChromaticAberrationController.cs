using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
[MoonSharpUserData]
public class ChromaticAberrationController : PostProcessingController<ChromaticAberration>
{
	public ValueChannel Intensity { get; set; }

	public float DefaultIntensity { get; set; }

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
		List<object> list = new List<object>();
		list.Add(TargetEffect.enabled.value);
		list.Add(TargetEffect.intensity.overrideState);
		list.Add(serialization.AddUnitAndGetId(Intensity));
		list.Add(TargetEffect.fastMode.value);
		return list;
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
