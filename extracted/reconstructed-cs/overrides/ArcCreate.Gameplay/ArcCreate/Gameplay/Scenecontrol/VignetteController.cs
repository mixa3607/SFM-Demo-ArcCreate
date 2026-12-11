using System.Collections.Generic;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol;

[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
[MoonSharpUserData]
public class VignetteController : PostProcessingController<Vignette>
{
	public ValueChannel ColorR { get; set; }

	public ValueChannel ColorG { get; set; }

	public ValueChannel ColorB { get; set; }

	public ValueChannel ColorA { get; set; }

	public ValueChannel ColorH { get; set; }

	public ValueChannel ColorS { get; set; }

	public ValueChannel ColorV { get; set; }

	public ValueChannel CenterX { get; set; }

	public ValueChannel CenterY { get; set; }

	public ValueChannel Intensity { get; set; }

	public ValueChannel Smoothness { get; set; }

	public ValueChannel Roundness { get; set; }

	public float DefaultColorR { get; set; }

	public float DefaultColorG { get; set; }

	public float DefaultColorB { get; set; }

	public float DefaultColorA { get; set; }

	public float DefaultColorH { get; set; }

	public float DefaultColorS { get; set; }

	public float DefaultColorV { get; set; }

	public float DefaultCenterX { get; set; }

	public float DefaultCenterY { get; set; }

	public float DefaultIntensity { get; set; }

	public float DefaultSmoothness { get; set; }

	public float DefaultRoundness { get; set; }

	public bool DefaultRounded { get; set; }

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
			case "color":
				TargetEffect.color.overrideState = true;
				break;
			case "center":
				TargetEffect.center.overrideState = true;
				break;
			case "intensity":
				TargetEffect.intensity.overrideState = true;
				break;
			case "smoothness":
				TargetEffect.smoothness.overrideState = true;
				break;
			case "roundness":
				TargetEffect.roundness.overrideState = true;
				break;
			}
		}
	}

	public void SetRounded(bool rounded)
	{
		TargetEffect.rounded.Override(rounded);
	}

	public override void UpdateController(int timing)
	{
		RGBA rgba = new RGBA(
			ColorR.ValueAt(timing),
			ColorG.ValueAt(timing),
			ColorB.ValueAt(timing),
			ColorA.ValueAt(timing));
		float hOffset = ColorH.ValueAt(timing);
		float sOffset = ColorS.ValueAt(timing);
		float vOffset = ColorV.ValueAt(timing);

		HSVA hsva = Convert.RGBAToHSVA(rgba);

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

		float v = vOffset + hsva.V;
		if (v < 0f)
		{
			v = 0f;
		}
		else if (v > 1f)
		{
			v = 1f;
		}

		RGBA result = Convert.HSVAToRGBA(new HSVA
		{
			H = h,
			S = s,
			V = v,
			A = hsva.A
		});

		Vignette vignette = TargetEffect;
		vignette.color.value = result.ToColor();
		vignette.center.value = new Vector2(CenterX.ValueAt(timing), CenterY.ValueAt(timing));
		vignette.intensity.value = Intensity.ValueAt(timing);
		vignette.smoothness.value = Smoothness.ValueAt(timing);
		vignette.roundness.value = Roundness.ValueAt(timing);
	}

	public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
	{
		List<object> list = new List<object>();
		Vignette vignette = TargetEffect;

		list.Add(vignette.enabled.value);
		list.Add(vignette.color.overrideState);
		list.Add(vignette.center.overrideState);
		list.Add(vignette.intensity.overrideState);
		list.Add(vignette.smoothness.overrideState);
		list.Add(vignette.roundness.overrideState);
		list.Add(serialization.AddUnitAndGetId(ColorR));
		list.Add(serialization.AddUnitAndGetId(ColorG));
		list.Add(serialization.AddUnitAndGetId(ColorB));
		list.Add(serialization.AddUnitAndGetId(ColorA));
		list.Add(serialization.AddUnitAndGetId(ColorH));
		list.Add(serialization.AddUnitAndGetId(ColorS));
		list.Add(serialization.AddUnitAndGetId(ColorV));
		list.Add(serialization.AddUnitAndGetId(CenterX));
		list.Add(serialization.AddUnitAndGetId(CenterY));
		list.Add(serialization.AddUnitAndGetId(Intensity));
		list.Add(serialization.AddUnitAndGetId(Smoothness));
		list.Add(serialization.AddUnitAndGetId(Roundness));
		list.Add(vignette.rounded.value);

		return list;
	}

	public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
	{
		Vignette vignette = TargetEffect;

		vignette.enabled.Override((bool)properties[0] && !Settings.DisableAdvancedGraphics.Value);
		vignette.color.overrideState = (bool)properties[1];
		vignette.center.overrideState = (bool)properties[2];
		vignette.intensity.overrideState = (bool)properties[3];
		vignette.smoothness.overrideState = (bool)properties[4];
		vignette.roundness.overrideState = (bool)properties[5];
		ColorR = deserialization.GetUnitFromId<ValueChannel>(properties[6]);
		ColorG = deserialization.GetUnitFromId<ValueChannel>(properties[7]);
		ColorB = deserialization.GetUnitFromId<ValueChannel>(properties[8]);
		ColorA = deserialization.GetUnitFromId<ValueChannel>(properties[9]);
		ColorH = deserialization.GetUnitFromId<ValueChannel>(properties[10]);
		ColorS = deserialization.GetUnitFromId<ValueChannel>(properties[11]);
		ColorV = deserialization.GetUnitFromId<ValueChannel>(properties[12]);
		CenterX = deserialization.GetUnitFromId<ValueChannel>(properties[13]);
		CenterY = deserialization.GetUnitFromId<ValueChannel>(properties[14]);
		Intensity = deserialization.GetUnitFromId<ValueChannel>(properties[15]);
		Smoothness = deserialization.GetUnitFromId<ValueChannel>(properties[16]);
		Roundness = deserialization.GetUnitFromId<ValueChannel>(properties[17]);
		vignette.rounded.Override((bool)properties[18]);
	}

	protected override void SetupDefault()
	{
		Vignette vignette = TargetEffect;

		DefaultColorR = vignette.color.value.r * 255f;
		DefaultColorG = vignette.color.value.g * 255f;
		DefaultColorB = vignette.color.value.b * 255f;
		float a = vignette.color.value.a;
		DefaultColorH = 0f;
		DefaultColorS = 1f;
		DefaultColorV = 1f;
		DefaultColorA = a * 255f;

		DefaultCenterX = vignette.center.value.x;
		DefaultCenterY = vignette.center.value.y;
		DefaultIntensity = vignette.intensity.value;
		DefaultSmoothness = vignette.smoothness.value;
		DefaultRoundness = vignette.roundness.value;
		DefaultRounded = vignette.rounded.value;
	}

	protected override void Reset()
	{
		ColorR = new ConstantChannel(DefaultColorR);
		ColorG = new ConstantChannel(DefaultColorG);
		ColorB = new ConstantChannel(DefaultColorB);
		ColorA = new ConstantChannel(DefaultColorA);
		ColorH = new ConstantChannel(DefaultColorH);
		ColorS = new ConstantChannel(DefaultColorS);
		ColorV = new ConstantChannel(DefaultColorV);
		CenterX = new ConstantChannel(DefaultCenterX);
		CenterY = new ConstantChannel(DefaultCenterY);
		Intensity = new ConstantChannel(DefaultIntensity);
		Smoothness = new ConstantChannel(DefaultSmoothness);
		Roundness = new ConstantChannel(DefaultRoundness);

		Vignette vignette = TargetEffect;
		vignette.color.overrideState = false;
		vignette.center.overrideState = false;
		vignette.intensity.overrideState = false;
		vignette.smoothness.overrideState = false;
		vignette.roundness.overrideState = false;
		vignette.rounded.overrideState = false;
		vignette.rounded.value = DefaultRounded;
	}
}
