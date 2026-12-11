using System.Collections.Generic;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol wrapper for the Post Processing Vignette effect, exposing its color/center/intensity/smoothness/roundness channels and serializing its overrides.</summary>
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
	
		/// <summary>Samples the color channels at the given timing, applies HSV offsets with hue wrapping and saturation/value clamped to 0..1, then writes the result to the effect.</summary>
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
	
		/// <summary>Serializes effect override flags and channel ids in the fixed order expected by DeserializeProperties.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> serializedProperties = new List<object>();
			Vignette vignette = TargetEffect;
	
			serializedProperties.Add(vignette.enabled.value);
			serializedProperties.Add(vignette.color.overrideState);
			serializedProperties.Add(vignette.center.overrideState);
			serializedProperties.Add(vignette.intensity.overrideState);
			serializedProperties.Add(vignette.smoothness.overrideState);
			serializedProperties.Add(vignette.roundness.overrideState);
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorR));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorG));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorB));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorA));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorH));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorS));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorV));
			serializedProperties.Add(serialization.AddUnitAndGetId(CenterX));
			serializedProperties.Add(serialization.AddUnitAndGetId(CenterY));
			serializedProperties.Add(serialization.AddUnitAndGetId(Intensity));
			serializedProperties.Add(serialization.AddUnitAndGetId(Smoothness));
			serializedProperties.Add(serialization.AddUnitAndGetId(Roundness));
			serializedProperties.Add(vignette.rounded.value);
	
			return serializedProperties;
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
	
		/// <summary>Captures the effect's initial values as defaults, storing color components scaled by 255 and resetting HSVA defaults to hue 0 with full saturation/value.</summary>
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
	
}