using System.Collections.Generic;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
[MoonSharpUserData]
public class BloomController : PostProcessingController<Bloom>
{
	public ValueChannel Intensity { get; set; }

	public ValueChannel Threshold { get; set; }

	public ValueChannel SoftKnee { get; set; }

	public ValueChannel Clamp { get; set; }

	public ValueChannel Diffusion { get; set; }

	public ValueChannel AnamorphicRatio { get; set; }

	public ValueChannel ColorR { get; set; }

	public ValueChannel ColorG { get; set; }

	public ValueChannel ColorB { get; set; }

	public ValueChannel ColorA { get; set; }

	public ValueChannel ColorH { get; set; }

	public ValueChannel ColorS { get; set; }

	public ValueChannel ColorV { get; set; }

	public float DefaultIntensity { get; set; }

	public float DefaultThreshold { get; set; }

	public float DefaultSoftKnee { get; set; }

	public float DefaultClamp { get; set; }

	public float DefaultDiffusion { get; set; }

	public float DefaultAnamorphicRatio { get; set; }

	public float DefaultColorR { get; set; }

	public float DefaultColorG { get; set; }

	public float DefaultColorB { get; set; }

	public float DefaultColorA { get; set; }

	public float DefaultColorH { get; set; }

	public float DefaultColorS { get; set; }

	public float DefaultColorV { get; set; }

	public bool DefaultFastMode { get; set; }

	public override void EnableEffect(string[] effects)
	{
		TargetEffect.enabled.Override(true);
		for (int i = 0; i < effects.Length; i++)
		{
			string effect = effects[i].ToLower();
			ParameterOverride parameterOverride;
			switch (effect)
			{
			case "intensity":
				parameterOverride = TargetEffect.intensity;
				break;
			case "threshold":
				parameterOverride = TargetEffect.threshold;
				break;
			case "softknee":
				parameterOverride = TargetEffect.softKnee;
				break;
			case "clamp":
				parameterOverride = TargetEffect.clamp;
				break;
			case "diffusion":
				parameterOverride = TargetEffect.diffusion;
				break;
			case "anamorphicratio":
				parameterOverride = TargetEffect.anamorphicRatio;
				break;
			case "color":
				parameterOverride = TargetEffect.color;
				break;
			default:
				continue;
			}
			parameterOverride.overrideState = true;
		}
	}

	public BloomController SetFastMode(bool fastMode)
	{
		TargetEffect.fastMode.Override(fastMode);
		return this;
	}

	public override void UpdateController(int timing)
	{
		float r = ColorR.ValueAt(timing);
		float g = ColorG.ValueAt(timing);
		float b = ColorB.ValueAt(timing);
		float a = ColorA.ValueAt(timing);
		RGBA rgba = new RGBA(r, g, b, a);
		HSVA hsva = Convert.RGBAToHSVA(rgba);
		float hOffset = ColorH.ValueAt(timing);
		float sOffset = ColorS.ValueAt(timing);
		float vOffset = ColorV.ValueAt(timing);
		float h = (hOffset + hsva.H) % 360f;
		float s = sOffset + hsva.S;
		if (s < 0f)
		{
			s = 0f;
		}
		else if (s > 1f)
		{
			s = 1f;
		}
		float v = vOffset + s;
		if (v < 0f)
		{
			v = 0f;
		}
		else if (v > 1f)
		{
			v = 1f;
		}
		TargetEffect.color.value = Convert.HSVAToRGBA(new HSVA(h, s, v, hsva.A)).ToColor();
		TargetEffect.intensity.value = Intensity.ValueAt(timing);
		TargetEffect.threshold.value = Threshold.ValueAt(timing);
		TargetEffect.softKnee.value = SoftKnee.ValueAt(timing);
		TargetEffect.clamp.value = Clamp.ValueAt(timing);
		TargetEffect.diffusion.value = Diffusion.ValueAt(timing);
		TargetEffect.anamorphicRatio.value = AnamorphicRatio.ValueAt(timing);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		list.Add(TargetEffect.enabled.value);
		list.Add(TargetEffect.intensity.overrideState);
		list.Add(TargetEffect.threshold.overrideState);
		list.Add(TargetEffect.softKnee.overrideState);
		list.Add(TargetEffect.clamp.overrideState);
		list.Add(TargetEffect.diffusion.overrideState);
		list.Add(TargetEffect.anamorphicRatio.overrideState);
		list.Add(TargetEffect.color.overrideState);
		list.Add(serialization.AddUnitAndGetId(Intensity));
		list.Add(serialization.AddUnitAndGetId(Threshold));
		list.Add(serialization.AddUnitAndGetId(SoftKnee));
		list.Add(serialization.AddUnitAndGetId(Clamp));
		list.Add(serialization.AddUnitAndGetId(Diffusion));
		list.Add(serialization.AddUnitAndGetId(AnamorphicRatio));
		list.Add(serialization.AddUnitAndGetId(ColorR));
		list.Add(serialization.AddUnitAndGetId(ColorG));
		list.Add(serialization.AddUnitAndGetId(ColorB));
		list.Add(serialization.AddUnitAndGetId(ColorA));
		list.Add(serialization.AddUnitAndGetId(ColorH));
		list.Add(serialization.AddUnitAndGetId(ColorS));
		list.Add(serialization.AddUnitAndGetId(ColorV));
		list.Add(TargetEffect.fastMode.value);
		return list;
	}

	public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		bool forceEnable = false;
		if ((bool)properties[0])
		{
			forceEnable = !Settings.DisableAdvancedGraphics.Value;
		}
		TargetEffect.enabled.Override(forceEnable);
		TargetEffect.intensity.overrideState = (bool)properties[1];
		TargetEffect.threshold.overrideState = (bool)properties[2];
		TargetEffect.softKnee.overrideState = (bool)properties[3];
		TargetEffect.clamp.overrideState = (bool)properties[4];
		TargetEffect.diffusion.overrideState = (bool)properties[5];
		TargetEffect.anamorphicRatio.overrideState = (bool)properties[6];
		TargetEffect.color.overrideState = (bool)properties[7];
		Intensity = deserialization.GetUnitFromId<ValueChannel>(properties[8]);
		Threshold = deserialization.GetUnitFromId<ValueChannel>(properties[9]);
		SoftKnee = deserialization.GetUnitFromId<ValueChannel>(properties[10]);
		Clamp = deserialization.GetUnitFromId<ValueChannel>(properties[11]);
		Diffusion = deserialization.GetUnitFromId<ValueChannel>(properties[12]);
		AnamorphicRatio = deserialization.GetUnitFromId<ValueChannel>(properties[13]);
		ColorR = deserialization.GetUnitFromId<ValueChannel>(properties[14]);
		ColorG = deserialization.GetUnitFromId<ValueChannel>(properties[15]);
		ColorB = deserialization.GetUnitFromId<ValueChannel>(properties[16]);
		ColorA = deserialization.GetUnitFromId<ValueChannel>(properties[17]);
		ColorH = deserialization.GetUnitFromId<ValueChannel>(properties[18]);
		ColorS = deserialization.GetUnitFromId<ValueChannel>(properties[19]);
		ColorV = deserialization.GetUnitFromId<ValueChannel>(properties[20]);
		TargetEffect.fastMode.Override((bool)properties[21]);
	}

	protected override void SetupDefault()
	{
		DefaultIntensity = TargetEffect.intensity.value;
		DefaultThreshold = TargetEffect.threshold.value;
		DefaultSoftKnee = TargetEffect.softKnee.value;
		DefaultClamp = TargetEffect.clamp.value;
		DefaultDiffusion = TargetEffect.diffusion.value;
		DefaultAnamorphicRatio = TargetEffect.anamorphicRatio.value;
		DefaultColorR = TargetEffect.color.value.r;
		DefaultColorG = TargetEffect.color.value.g;
		DefaultColorB = TargetEffect.color.value.b;
		DefaultColorA = TargetEffect.color.value.a;
		DefaultColorH = 0f;
		DefaultColorS = 1f;
		DefaultColorV = 1f;
		DefaultFastMode = TargetEffect.fastMode.value;
	}

	protected override void Reset()
	{
		Intensity = new ConstantChannel(DefaultIntensity);
		Threshold = new ConstantChannel(DefaultThreshold);
		SoftKnee = new ConstantChannel(DefaultSoftKnee);
		Clamp = new ConstantChannel(DefaultClamp);
		Diffusion = new ConstantChannel(DefaultDiffusion);
		AnamorphicRatio = new ConstantChannel(DefaultAnamorphicRatio);
		ColorR = new ConstantChannel(DefaultColorR);
		ColorG = new ConstantChannel(DefaultColorG);
		ColorB = new ConstantChannel(DefaultColorB);
		ColorA = new ConstantChannel(DefaultColorA);
		ColorH = new ConstantChannel(DefaultColorH);
		ColorS = new ConstantChannel(DefaultColorS);
		ColorV = new ConstantChannel(DefaultColorV);
		TargetEffect.intensity.overrideState = false;
		TargetEffect.threshold.overrideState = false;
		TargetEffect.softKnee.overrideState = false;
		TargetEffect.clamp.overrideState = false;
		TargetEffect.diffusion.overrideState = false;
		TargetEffect.anamorphicRatio.overrideState = false;
		TargetEffect.color.overrideState = false;
		TargetEffect.fastMode.overrideState = false;
		TargetEffect.fastMode.value = DefaultFastMode;
	}
}
