using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Drives the post-processing volume's depth-of-field focus distance and focal length from animatable ValueChannels.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class DepthOfFieldController : PostProcessingController<DepthOfField>
	{
		public ValueChannel FocusDistance { get; set; }
	
		public ValueChannel Aperture { get; set; }
	
		public ValueChannel FocalLength { get; set; }
	
		public float DefaultFocusDistance { get; set; }
	
		public float DefaultAperture { get; set; }
	
		public float DefaultFocalLength { get; set; }
	
		public override void EnableEffect(string[] effects)
		{
			TargetEffect.enabled.Override(true);
			if (0 >= effects.Length)
			{
				return;
			}
			for (int i = 0; i < effects.Length; i++)
			{
				switch (effects[i].ToLower())
				{
				case "focusdistance":
				case "aperture":
					TargetEffect.focusDistance.overrideState = true;
					break;
				case "focallength":
					TargetEffect.focalLength.overrideState = true;
					break;
				}
			}
		}
	
		public override void UpdateController(int timing)
		{
			TargetEffect.focusDistance.value = FocusDistance.ValueAt(timing);
			TargetEffect.focalLength.value = FocalLength.ValueAt(timing);
		}
	
		/// <summary>Emits enabled/override flags followed by channel unit ids; the index order must match DeserializeProperties.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(TargetEffect.enabled.value);
			properties.Add(TargetEffect.focusDistance.overrideState);
			properties.Add(TargetEffect.focusDistance.overrideState);
			properties.Add(TargetEffect.focalLength.overrideState);
			properties.Add(serialization.AddUnitAndGetId(FocusDistance));
			properties.Add(serialization.AddUnitAndGetId(Aperture));
			properties.Add(serialization.AddUnitAndGetId(FocalLength));
			return properties;
		}
	
		public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			TargetEffect.enabled.Override((bool)properties[0] && !Settings.DisableAdvancedGraphics.Value);
			TargetEffect.focusDistance.overrideState = (bool)properties[1];
			TargetEffect.focusDistance.overrideState = (bool)properties[2];
			TargetEffect.focalLength.overrideState = (bool)properties[3];
			FocusDistance = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
			Aperture = deserialization.GetUnitFromId<ValueChannel>(properties[5]);
			FocalLength = deserialization.GetUnitFromId<ValueChannel>(properties[6]);
		}
	
		protected override void SetupDefault()
		{
			DefaultFocusDistance = TargetEffect.focusDistance.value;
			DefaultAperture = TargetEffect.aperture.value;
			DefaultFocalLength = TargetEffect.focalLength.value;
		}
	
		/// <summary>Restores each channel to its captured default and disables all depth-of-field overrides.</summary>
		protected override void Reset()
		{
			FocusDistance = new ConstantChannel(DefaultFocusDistance);
			Aperture = new ConstantChannel(DefaultAperture);
			FocalLength = new ConstantChannel(DefaultFocalLength);
			TargetEffect.focusDistance.overrideState = false;
			TargetEffect.aperture.overrideState = false;
			TargetEffect.focalLength.overrideState = false;
		}
	}
	
}