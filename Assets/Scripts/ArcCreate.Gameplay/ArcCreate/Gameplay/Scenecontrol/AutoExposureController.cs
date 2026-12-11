using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>MoonSharp-exposed controller that drives the Unity PostProcess AutoExposure effect from ValueChannel tracks sampled at a chart timing.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	[MoonSharpUserData]
	public class AutoExposureController : PostProcessingController<AutoExposure>
	{
		public ValueChannel FilteringFrom { get; set; }
	
		public ValueChannel FilteringTo { get; set; }
	
		public ValueChannel MinLuminance { get; set; }
	
		public ValueChannel MaxLuminance { get; set; }
	
		public ValueChannel KeyValue { get; set; }
	
		public ValueChannel SpeedUp { get; set; }
	
		public ValueChannel SpeedDown { get; set; }
	
		public float DefaultFilteringFrom { get; set; }
	
		public float DefaultFilteringTo { get; set; }
	
		public float DefaultMinLuminance { get; set; }
	
		public float DefaultMaxLuminance { get; set; }
	
		public float DefaultKeyValue { get; set; }
	
		public EyeAdaptation DefaultEyeAdaptation { get; set; }
	
		public float DefaultSpeedUp { get; set; }
	
		public float DefaultSpeedDown { get; set; }
	
		/// <summary>Enables the effect and marks the named AutoExposure parameters (case-insensitive, e.g. "filtering", "minLuminance") as overridden.</summary>
		public override void EnableEffect(string[] effects)
		{
			TargetEffect.enabled.Override(true);
			if (effects.Length <= 0)
			{
				return;
			}
			for (int i = 0; i < effects.Length; i++)
			{
				ParameterOverride parameter;
				switch (effects[i].ToLower())
				{
				case "filtering":
					parameter = TargetEffect.filtering;
					break;
				case "minluminance":
					parameter = TargetEffect.minLuminance;
					break;
				case "maxluminance":
					parameter = TargetEffect.maxLuminance;
					break;
				case "keyvalue":
					parameter = TargetEffect.keyValue;
					break;
				case "speedup":
					parameter = TargetEffect.speedUp;
					break;
				case "speeddown":
					parameter = TargetEffect.speedDown;
					break;
				default:
					continue;
				}
				parameter.overrideState = true;
			}
		}
	
		public AutoExposureController SetEyeAdaptation(int mode)
		{
			TargetEffect.eyeAdaptation.Override((EyeAdaptation)mode);
			return this;
		}
	
		public override void UpdateController(int timing)
		{
			Vector2Parameter filtering = TargetEffect.filtering;
			filtering.value.x = FilteringFrom.ValueAt(timing);
			filtering.value.y = FilteringTo.ValueAt(timing);
			TargetEffect.minLuminance.value = MinLuminance.ValueAt(timing);
			TargetEffect.maxLuminance.value = MaxLuminance.ValueAt(timing);
			TargetEffect.keyValue.value = KeyValue.ValueAt(timing);
			TargetEffect.speedUp.value = SpeedUp.ValueAt(timing);
			TargetEffect.speedDown.value = SpeedDown.ValueAt(timing);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				TargetEffect.enabled.value,
				TargetEffect.filtering.overrideState,
				TargetEffect.minLuminance.overrideState,
				TargetEffect.maxLuminance.overrideState,
				TargetEffect.keyValue.overrideState,
				TargetEffect.speedUp.overrideState,
				TargetEffect.speedDown.overrideState,
				serialization.AddUnitAndGetId(FilteringFrom),
				serialization.AddUnitAndGetId(FilteringTo),
				serialization.AddUnitAndGetId(MinLuminance),
				serialization.AddUnitAndGetId(MaxLuminance),
				serialization.AddUnitAndGetId(KeyValue),
				serialization.AddUnitAndGetId(SpeedUp),
				serialization.AddUnitAndGetId(SpeedDown),
				(int)TargetEffect.eyeAdaptation.value
			};
		}
	
		/// <summary>Restores serialized overrides and channels; a serialized enabled flag is forced off when advanced graphics are disabled in Settings.</summary>
		public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			BoolParameter enabled = TargetEffect.enabled;
			bool enable = (bool)properties[0];
			if (enable)
			{
				enable = !Settings.DisableAdvancedGraphics.Value;
			}
			enabled.Override(enable);
	
			TargetEffect.filtering.overrideState = (bool)properties[1];
			TargetEffect.minLuminance.overrideState = (bool)properties[2];
			TargetEffect.maxLuminance.overrideState = (bool)properties[3];
			TargetEffect.keyValue.overrideState = (bool)properties[4];
			TargetEffect.speedUp.overrideState = (bool)properties[5];
			TargetEffect.speedDown.overrideState = (bool)properties[6];
	
			FilteringFrom = deserialization.GetUnitFromId<ValueChannel>(properties[7]);
			FilteringTo = deserialization.GetUnitFromId<ValueChannel>(properties[8]);
			MinLuminance = deserialization.GetUnitFromId<ValueChannel>(properties[9]);
			MaxLuminance = deserialization.GetUnitFromId<ValueChannel>(properties[10]);
			KeyValue = deserialization.GetUnitFromId<ValueChannel>(properties[11]);
			SpeedUp = deserialization.GetUnitFromId<ValueChannel>(properties[12]);
			SpeedDown = deserialization.GetUnitFromId<ValueChannel>(properties[13]);
	
			TargetEffect.eyeAdaptation.Override((EyeAdaptation)(long)properties[14]);
		}
	
		/// <summary>Captures the volume profile's authored values as defaults, which Reset reapplies via constant channels.</summary>
		protected override void SetupDefault()
		{
			DefaultFilteringFrom = TargetEffect.filtering.value.x;
			DefaultFilteringTo = TargetEffect.filtering.value.y;
			DefaultMinLuminance = TargetEffect.minLuminance.value;
			DefaultMaxLuminance = TargetEffect.maxLuminance.value;
			DefaultKeyValue = TargetEffect.keyValue.value;
			DefaultEyeAdaptation = TargetEffect.eyeAdaptation.value;
			DefaultSpeedUp = TargetEffect.speedUp.value;
			DefaultSpeedDown = TargetEffect.speedDown.value;
		}
	
		protected override void Reset()
		{
			FilteringFrom = new ConstantChannel(DefaultFilteringFrom);
			FilteringTo = new ConstantChannel(DefaultFilteringTo);
			MinLuminance = new ConstantChannel(DefaultMinLuminance);
			MaxLuminance = new ConstantChannel(DefaultMaxLuminance);
			KeyValue = new ConstantChannel(DefaultKeyValue);
			SpeedUp = new ConstantChannel(DefaultSpeedUp);
			SpeedDown = new ConstantChannel(DefaultSpeedDown);
	
			TargetEffect.filtering.overrideState = false;
			TargetEffect.minLuminance.overrideState = false;
			TargetEffect.maxLuminance.overrideState = false;
			TargetEffect.keyValue.overrideState = false;
			TargetEffect.eyeAdaptation.overrideState = false;
			TargetEffect.speedUp.overrideState = false;
			TargetEffect.speedDown.overrideState = false;
			TargetEffect.eyeAdaptation.value = DefaultEyeAdaptation;
		}
	}
	
}