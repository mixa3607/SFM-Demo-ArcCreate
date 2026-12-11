using System.Collections.Generic;
using ArcCreate.Utility.Lua;
using MoonSharp.Interpreter;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Post-processing controller that drives a Unity ColorGrading effect from timing-evaluated ValueChannels, persisting the effect's override flags and channel unit IDs through ScenecontrolSerialization.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	[MoonSharpUserData]
	public class ColorGradingController : PostProcessingController<ColorGrading>
	{
		public ValueChannel Temperature { get; set; }
	
		public ValueChannel Tint { get; set; }
	
		public ValueChannel ColorR { get; set; }
	
		public ValueChannel ColorG { get; set; }
	
		public ValueChannel ColorB { get; set; }
	
		public ValueChannel ColorA { get; set; }
	
		public ValueChannel ColorH { get; set; }
	
		public ValueChannel ColorS { get; set; }
	
		public ValueChannel ColorV { get; set; }
	
		public ValueChannel Contrast { get; set; }
	
		public ValueChannel MixerRedOutRedIn { get; set; }
	
		public ValueChannel MixerRedOutBlueIn { get; set; }
	
		public ValueChannel MixerRedOutGreenIn { get; set; }
	
		public ValueChannel MixerGreenOutRedIn { get; set; }
	
		public ValueChannel MixerGreenOutBlueIn { get; set; }
	
		public ValueChannel MixerGreenOutGreenIn { get; set; }
	
		public ValueChannel MixerBlueOutRedIn { get; set; }
	
		public ValueChannel MixerBlueOutBlueIn { get; set; }
	
		public ValueChannel MixerBlueOutGreenIn { get; set; }
	
		public ValueChannel LiftX { get; set; }
	
		public ValueChannel LiftY { get; set; }
	
		public ValueChannel LiftZ { get; set; }
	
		public ValueChannel LiftW { get; set; }
	
		public ValueChannel GammaX { get; set; }
	
		public ValueChannel GammaY { get; set; }
	
		public ValueChannel GammaZ { get; set; }
	
		public ValueChannel GammaW { get; set; }
	
		public ValueChannel GainX { get; set; }
	
		public ValueChannel GainY { get; set; }
	
		public ValueChannel GainZ { get; set; }
	
		public ValueChannel GainW { get; set; }
	
		public float DefaultTemperature { get; set; }
	
		public float DefaultTint { get; set; }
	
		public float DefaultColorR { get; set; }
	
		public float DefaultColorG { get; set; }
	
		public float DefaultColorB { get; set; }
	
		public float DefaultColorA { get; set; }
	
		public float DefaultColorH { get; set; }
	
		public float DefaultColorS { get; set; }
	
		public float DefaultColorV { get; set; }
	
		public float DefaultContrast { get; set; }
	
		public float DefaultMixerRedOutRedIn { get; set; }
	
		public float DefaultMixerRedOutBlueIn { get; set; }
	
		public float DefaultMixerRedOutGreenIn { get; set; }
	
		public float DefaultMixerGreenOutRedIn { get; set; }
	
		public float DefaultMixerGreenOutBlueIn { get; set; }
	
		public float DefaultMixerGreenOutGreenIn { get; set; }
	
		public float DefaultMixerBlueOutRedIn { get; set; }
	
		public float DefaultMixerBlueOutBlueIn { get; set; }
	
		public float DefaultMixerBlueOutGreenIn { get; set; }
	
		public float DefaultLiftX { get; set; }
	
		public float DefaultLiftY { get; set; }
	
		public float DefaultLiftZ { get; set; }
	
		public float DefaultLiftW { get; set; }
	
		public float DefaultGammaX { get; set; }
	
		public float DefaultGammaY { get; set; }
	
		public float DefaultGammaZ { get; set; }
	
		public float DefaultGammaW { get; set; }
	
		public float DefaultGainX { get; set; }
	
		public float DefaultGainY { get; set; }
	
		public float DefaultGainZ { get; set; }
	
		public float DefaultGainW { get; set; }
	
		public override void EnableEffect(string[] effects)
		{
			TargetEffect.enabled.Override(true);
			if (effects.Length == 0)
			{
				return;
			}
			foreach (string effect in effects)
			{
				ParameterOverride parameterOverride = null;
				switch (effect.ToLower())
				{
				case "temperature":
					parameterOverride = TargetEffect.temperature;
					break;
				case "tint":
					parameterOverride = TargetEffect.tint;
					break;
				case "colorfilter":
					parameterOverride = TargetEffect.colorFilter;
					break;
				case "hueshift":
					parameterOverride = TargetEffect.hueShift;
					break;
				case "saturation":
					parameterOverride = TargetEffect.saturation;
					break;
				case "brightness":
					parameterOverride = TargetEffect.brightness;
					break;
				case "constrast":
					parameterOverride = TargetEffect.contrast;
					break;
				case "mixerredoutredin":
					parameterOverride = TargetEffect.mixerRedOutRedIn;
					break;
				case "mixerredoutbluein":
					parameterOverride = TargetEffect.mixerRedOutBlueIn;
					break;
				case "mixerredoutgreenin":
					parameterOverride = TargetEffect.mixerRedOutGreenIn;
					break;
				case "mixergreenoutredin":
					parameterOverride = TargetEffect.mixerGreenOutRedIn;
					break;
				case "mixergreenoutbluein":
					parameterOverride = TargetEffect.mixerGreenOutBlueIn;
					break;
				case "mixergreenoutgreenin":
					parameterOverride = TargetEffect.mixerGreenOutGreenIn;
					break;
				case "mixerblueoutredin":
					parameterOverride = TargetEffect.mixerBlueOutRedIn;
					break;
				case "mixerblueoutbluein":
					parameterOverride = TargetEffect.mixerBlueOutBlueIn;
					break;
				case "mixerblueoutgreenin":
					parameterOverride = TargetEffect.mixerBlueOutGreenIn;
					break;
				case "lift":
					parameterOverride = TargetEffect.lift;
					break;
				case "gamma":
					parameterOverride = TargetEffect.gamma;
					break;
				case "gain":
					parameterOverride = TargetEffect.gain;
					break;
				}
				parameterOverride.overrideState = true;
			}
		}
	
		/// <summary>Evaluates every channel at the given timing and applies it to the ColorGrading effect, converting hue (offset by 180), saturation, and brightness to Unity's -100..100 scale.</summary>
		public override void UpdateController(int timing)
		{
			float r = ColorR.ValueAt(timing);
			float g = ColorG.ValueAt(timing);
			float b = ColorB.ValueAt(timing);
			float a = ColorA.ValueAt(timing);
			Color color = new RGBA(r, g, b, a).ToColor();
			float liftX = LiftX.ValueAt(timing);
			float liftY = LiftY.ValueAt(timing);
			float liftZ = LiftZ.ValueAt(timing);
			float liftW = LiftW.ValueAt(timing);
			float gammaX = GammaX.ValueAt(timing);
			float gammaY = GammaY.ValueAt(timing);
			float gammaZ = GammaZ.ValueAt(timing);
			float gammaW = GammaW.ValueAt(timing);
			float gainX = GainX.ValueAt(timing);
			float gainY = GainY.ValueAt(timing);
			float gainZ = GainZ.ValueAt(timing);
			float gainW = GainW.ValueAt(timing);
			ColorGrading effect = TargetEffect;
			effect.temperature.value = Temperature.ValueAt(timing);
			effect.tint.value = Tint.ValueAt(timing);
			effect.colorFilter.value = color;
			effect.hueShift.value = ColorH.ValueAt(timing) - 180f;
			effect.saturation.value = ColorS.ValueAt(timing) * 100f;
			effect.brightness.value = ColorV.ValueAt(timing) * 100f;
			effect.mixerRedOutRedIn.value = MixerRedOutRedIn.ValueAt(timing);
			effect.mixerRedOutBlueIn.value = MixerRedOutBlueIn.ValueAt(timing);
			effect.mixerRedOutGreenIn.value = MixerRedOutGreenIn.ValueAt(timing);
			effect.mixerGreenOutRedIn.value = MixerGreenOutRedIn.ValueAt(timing);
			effect.mixerGreenOutBlueIn.value = MixerGreenOutBlueIn.ValueAt(timing);
			effect.mixerGreenOutGreenIn.value = MixerGreenOutGreenIn.ValueAt(timing);
			effect.mixerBlueOutRedIn.value = MixerBlueOutRedIn.ValueAt(timing);
			effect.mixerBlueOutBlueIn.value = MixerBlueOutBlueIn.ValueAt(timing);
			effect.mixerBlueOutGreenIn.value = MixerBlueOutGreenIn.ValueAt(timing);
			effect.lift.value.x = liftX;
			effect.lift.value.y = liftY;
			effect.lift.value.z = liftZ;
			effect.lift.value.w = liftW;
			effect.gamma.value.x = gammaX;
			effect.gamma.value.y = gammaY;
			effect.gamma.value.z = gammaZ;
			effect.gamma.value.w = gammaW;
			effect.gain.value.x = gainX;
			effect.gain.value.y = gainY;
			effect.gain.value.z = gainZ;
			effect.gain.value.w = gainW;
		}
	
		/// <summary>Emits the effect's enabled state and all override flags, followed by each channel's unit ID in the exact order consumed by DeserializeProperties.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> serializedProperties = new List<object>();
			ColorGrading effect = TargetEffect;
			serializedProperties.Add(effect.enabled.value);
			serializedProperties.Add(effect.temperature.overrideState);
			serializedProperties.Add(effect.tint.overrideState);
			serializedProperties.Add(effect.colorFilter.overrideState);
			serializedProperties.Add(effect.hueShift.overrideState);
			serializedProperties.Add(effect.saturation.overrideState);
			serializedProperties.Add(effect.brightness.overrideState);
			serializedProperties.Add(effect.contrast.overrideState);
			serializedProperties.Add(effect.mixerRedOutRedIn.overrideState);
			serializedProperties.Add(effect.mixerRedOutBlueIn.overrideState);
			serializedProperties.Add(effect.mixerRedOutGreenIn.overrideState);
			serializedProperties.Add(effect.mixerGreenOutRedIn.overrideState);
			serializedProperties.Add(effect.mixerGreenOutBlueIn.overrideState);
			serializedProperties.Add(effect.mixerGreenOutGreenIn.overrideState);
			serializedProperties.Add(effect.mixerBlueOutRedIn.overrideState);
			serializedProperties.Add(effect.mixerBlueOutBlueIn.overrideState);
			serializedProperties.Add(effect.mixerBlueOutGreenIn.overrideState);
			serializedProperties.Add(effect.lift.overrideState);
			serializedProperties.Add(effect.gamma.overrideState);
			serializedProperties.Add(effect.gain.overrideState);
			serializedProperties.Add(serialization.AddUnitAndGetId(Temperature));
			serializedProperties.Add(serialization.AddUnitAndGetId(Tint));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorR));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorG));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorB));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorA));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorH));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorS));
			serializedProperties.Add(serialization.AddUnitAndGetId(ColorV));
			serializedProperties.Add(serialization.AddUnitAndGetId(Contrast));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerRedOutRedIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerRedOutBlueIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerRedOutGreenIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerGreenOutRedIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerGreenOutBlueIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerGreenOutGreenIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerBlueOutRedIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerBlueOutBlueIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(MixerBlueOutGreenIn));
			serializedProperties.Add(serialization.AddUnitAndGetId(LiftX));
			serializedProperties.Add(serialization.AddUnitAndGetId(LiftY));
			serializedProperties.Add(serialization.AddUnitAndGetId(LiftZ));
			serializedProperties.Add(serialization.AddUnitAndGetId(LiftW));
			serializedProperties.Add(serialization.AddUnitAndGetId(GammaX));
			serializedProperties.Add(serialization.AddUnitAndGetId(GammaY));
			serializedProperties.Add(serialization.AddUnitAndGetId(GammaZ));
			serializedProperties.Add(serialization.AddUnitAndGetId(GammaW));
			serializedProperties.Add(serialization.AddUnitAndGetId(GainX));
			serializedProperties.Add(serialization.AddUnitAndGetId(GainY));
			serializedProperties.Add(serialization.AddUnitAndGetId(GainZ));
			serializedProperties.Add(serialization.AddUnitAndGetId(GainW));
			return serializedProperties;
		}
	
		public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			ColorGrading effect = TargetEffect;
			effect.enabled.Override((bool)properties[0] && !Settings.DisableAdvancedGraphics.Value);
			effect.temperature.overrideState = (bool)properties[1];
			effect.tint.overrideState = (bool)properties[2];
			effect.colorFilter.overrideState = (bool)properties[3];
			effect.hueShift.overrideState = (bool)properties[4];
			effect.saturation.overrideState = (bool)properties[5];
			effect.brightness.overrideState = (bool)properties[6];
			effect.contrast.overrideState = (bool)properties[7];
			effect.mixerRedOutRedIn.overrideState = (bool)properties[8];
			effect.mixerRedOutBlueIn.overrideState = (bool)properties[9];
			effect.mixerRedOutGreenIn.overrideState = (bool)properties[10];
			effect.mixerGreenOutRedIn.overrideState = (bool)properties[11];
			effect.mixerGreenOutBlueIn.overrideState = (bool)properties[12];
			effect.mixerGreenOutGreenIn.overrideState = (bool)properties[13];
			effect.mixerBlueOutRedIn.overrideState = (bool)properties[14];
			effect.mixerBlueOutBlueIn.overrideState = (bool)properties[15];
			effect.mixerBlueOutGreenIn.overrideState = (bool)properties[16];
			effect.lift.overrideState = (bool)properties[17];
			effect.gamma.overrideState = (bool)properties[18];
			effect.gain.overrideState = (bool)properties[19];
			Temperature = deserialization.GetUnitFromId<ValueChannel>(properties[20]);
			Tint = deserialization.GetUnitFromId<ValueChannel>(properties[21]);
			ColorR = deserialization.GetUnitFromId<ValueChannel>(properties[22]);
			ColorG = deserialization.GetUnitFromId<ValueChannel>(properties[23]);
			ColorB = deserialization.GetUnitFromId<ValueChannel>(properties[24]);
			ColorA = deserialization.GetUnitFromId<ValueChannel>(properties[25]);
			ColorH = deserialization.GetUnitFromId<ValueChannel>(properties[26]);
			ColorS = deserialization.GetUnitFromId<ValueChannel>(properties[27]);
			ColorV = deserialization.GetUnitFromId<ValueChannel>(properties[28]);
			Contrast = deserialization.GetUnitFromId<ValueChannel>(properties[29]);
			MixerRedOutRedIn = deserialization.GetUnitFromId<ValueChannel>(properties[30]);
			MixerRedOutBlueIn = deserialization.GetUnitFromId<ValueChannel>(properties[31]);
			MixerRedOutGreenIn = deserialization.GetUnitFromId<ValueChannel>(properties[32]);
			MixerGreenOutRedIn = deserialization.GetUnitFromId<ValueChannel>(properties[33]);
			MixerGreenOutBlueIn = deserialization.GetUnitFromId<ValueChannel>(properties[34]);
			MixerGreenOutGreenIn = deserialization.GetUnitFromId<ValueChannel>(properties[35]);
			MixerBlueOutRedIn = deserialization.GetUnitFromId<ValueChannel>(properties[36]);
			MixerBlueOutBlueIn = deserialization.GetUnitFromId<ValueChannel>(properties[37]);
			MixerBlueOutGreenIn = deserialization.GetUnitFromId<ValueChannel>(properties[38]);
			LiftX = deserialization.GetUnitFromId<ValueChannel>(properties[39]);
			LiftY = deserialization.GetUnitFromId<ValueChannel>(properties[40]);
			LiftZ = deserialization.GetUnitFromId<ValueChannel>(properties[41]);
			LiftW = deserialization.GetUnitFromId<ValueChannel>(properties[42]);
			GammaX = deserialization.GetUnitFromId<ValueChannel>(properties[43]);
			GammaY = deserialization.GetUnitFromId<ValueChannel>(properties[44]);
			GammaZ = deserialization.GetUnitFromId<ValueChannel>(properties[45]);
			GammaW = deserialization.GetUnitFromId<ValueChannel>(properties[46]);
			GainX = deserialization.GetUnitFromId<ValueChannel>(properties[47]);
			GainY = deserialization.GetUnitFromId<ValueChannel>(properties[48]);
			GainZ = deserialization.GetUnitFromId<ValueChannel>(properties[49]);
			GainW = deserialization.GetUnitFromId<ValueChannel>(properties[50]);
		}
	
		protected override void SetupDefault()
		{
			ColorGrading effect = TargetEffect;
			DefaultTemperature = effect.temperature.value;
			DefaultTint = effect.tint.value;
			DefaultColorR = effect.colorFilter.value.r * 255f;
			DefaultColorG = effect.colorFilter.value.g * 255f;
			DefaultColorB = effect.colorFilter.value.b * 255f;
			DefaultColorA = effect.colorFilter.value.a * 255f;
			DefaultColorH = effect.hueShift.value;
			DefaultColorS = effect.saturation.value;
			DefaultColorV = effect.brightness.value;
			DefaultContrast = effect.contrast.value;
			DefaultMixerRedOutRedIn = effect.mixerRedOutRedIn.value;
			DefaultMixerRedOutBlueIn = effect.mixerRedOutBlueIn.value;
			DefaultMixerRedOutGreenIn = effect.mixerRedOutGreenIn.value;
			DefaultMixerGreenOutRedIn = effect.mixerGreenOutRedIn.value;
			DefaultMixerGreenOutBlueIn = effect.mixerGreenOutBlueIn.value;
			DefaultMixerGreenOutGreenIn = effect.mixerGreenOutGreenIn.value;
			DefaultMixerBlueOutRedIn = effect.mixerBlueOutRedIn.value;
			DefaultMixerBlueOutBlueIn = effect.mixerBlueOutBlueIn.value;
			DefaultMixerBlueOutGreenIn = effect.mixerBlueOutGreenIn.value;
			DefaultLiftX = effect.lift.value.x;
			DefaultLiftY = effect.lift.value.y;
			DefaultLiftZ = effect.lift.value.z;
			DefaultLiftW = effect.lift.value.w;
			DefaultGammaX = effect.gamma.value.x;
			DefaultGammaY = effect.gamma.value.y;
			DefaultGammaZ = effect.gamma.value.z;
			DefaultGammaW = effect.gamma.value.w;
			DefaultGainX = effect.gain.value.x;
			DefaultGainY = effect.gain.value.y;
			DefaultGainZ = effect.gain.value.z;
			DefaultGainW = effect.gain.value.w;
		}
	
		protected override void Reset()
		{
			Temperature = new ConstantChannel(DefaultTemperature);
			Tint = new ConstantChannel(DefaultTint);
			ColorR = new ConstantChannel(DefaultColorR);
			ColorG = new ConstantChannel(DefaultColorG);
			ColorB = new ConstantChannel(DefaultColorB);
			ColorA = new ConstantChannel(DefaultColorA);
			ColorH = new ConstantChannel(DefaultColorH);
			ColorS = new ConstantChannel(DefaultColorS);
			ColorV = new ConstantChannel(DefaultColorV);
			Contrast = new ConstantChannel(DefaultContrast);
			MixerRedOutRedIn = new ConstantChannel(DefaultMixerRedOutRedIn);
			MixerRedOutBlueIn = new ConstantChannel(DefaultMixerRedOutBlueIn);
			MixerRedOutGreenIn = new ConstantChannel(DefaultMixerRedOutGreenIn);
			MixerGreenOutRedIn = new ConstantChannel(DefaultMixerGreenOutRedIn);
			MixerGreenOutBlueIn = new ConstantChannel(DefaultMixerGreenOutBlueIn);
			MixerGreenOutGreenIn = new ConstantChannel(DefaultMixerGreenOutGreenIn);
			MixerBlueOutRedIn = new ConstantChannel(DefaultMixerBlueOutRedIn);
			MixerBlueOutBlueIn = new ConstantChannel(DefaultMixerBlueOutBlueIn);
			MixerBlueOutGreenIn = new ConstantChannel(DefaultMixerBlueOutGreenIn);
			LiftX = new ConstantChannel(DefaultLiftX);
			LiftY = new ConstantChannel(DefaultLiftY);
			LiftZ = new ConstantChannel(DefaultLiftZ);
			LiftW = new ConstantChannel(DefaultLiftW);
			GammaX = new ConstantChannel(DefaultGammaX);
			GammaY = new ConstantChannel(DefaultGammaY);
			GammaZ = new ConstantChannel(DefaultGammaZ);
			GammaW = new ConstantChannel(DefaultGammaW);
			GainX = new ConstantChannel(DefaultGainX);
			GainY = new ConstantChannel(DefaultGainY);
			GainZ = new ConstantChannel(DefaultGainZ);
			GainW = new ConstantChannel(DefaultGainW);
			ColorGrading effect = TargetEffect;
			effect.temperature.overrideState = false;
			effect.tint.overrideState = false;
			effect.colorFilter.overrideState = false;
			effect.hueShift.overrideState = false;
			effect.saturation.overrideState = false;
			effect.brightness.overrideState = false;
			effect.contrast.overrideState = false;
			effect.mixerRedOutRedIn.overrideState = false;
			effect.mixerRedOutBlueIn.overrideState = false;
			effect.mixerRedOutGreenIn.overrideState = false;
			effect.mixerGreenOutRedIn.overrideState = false;
			effect.mixerGreenOutBlueIn.overrideState = false;
			effect.mixerGreenOutGreenIn.overrideState = false;
			effect.mixerBlueOutRedIn.overrideState = false;
			effect.mixerBlueOutBlueIn.overrideState = false;
			effect.mixerBlueOutGreenIn.overrideState = false;
			effect.lift.overrideState = false;
			effect.gamma.overrideState = false;
			effect.gain.overrideState = false;
			effect.masterCurve.overrideState = false;
			effect.redCurve.overrideState = false;
			effect.blueCurve.overrideState = false;
			effect.greenCurve.overrideState = false;
			effect.hueVsHueCurve.overrideState = false;
			effect.hueVsSatCurve.overrideState = false;
			effect.lumVsSatCurve.overrideState = false;
			effect.satVsSatCurve.overrideState = false;
		}
	}
	
}