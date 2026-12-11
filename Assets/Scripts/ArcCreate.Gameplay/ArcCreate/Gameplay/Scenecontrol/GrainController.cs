using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine.Rendering.PostProcessing;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Drives the Unity grain post-process effect from Intensity, Size, and LumContrib value channels exposed to SFM scenecontrol scripts.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class GrainController : PostProcessingController<Grain>
	{
		public ValueChannel Intensity { get; set; }
	
		public ValueChannel Size { get; set; }
	
		public ValueChannel LumContrib { get; set; }
	
		public bool DefaultColored { get; set; }
	
		public float DefaultIntensity { get; set; }
	
		public float DefaultSize { get; set; }
	
		/// <summary>LumContrib value captured at setup so the effect can be restored to its profile default on reset.</summary>
		public float DefaultLumContrib { get; set; }
	
		public override void EnableEffect(string[] effects)
		{
			TargetEffect.enabled.Override(true);
			for (int i = 0; i < effects.Length; i++)
			{
				switch (effects[i].ToLower())
				{
				case "intensity":
					TargetEffect.intensity.overrideState = true;
					break;
				case "size":
					TargetEffect.size.overrideState = true;
					break;
				case "lumcontrib":
					TargetEffect.lumContrib.overrideState = true;
					break;
				}
			}
		}
	
		public void SetColored(bool colored)
		{
			TargetEffect.colored.Override(colored);
		}
	
		public override void UpdateController(int timing)
		{
			TargetEffect.intensity.value = Intensity.ValueAt(timing);
			TargetEffect.size.value = Size.ValueAt(timing);
			TargetEffect.lumContrib.value = LumContrib.ValueAt(timing);
		}
	
		/// <summary>Writes enabled state, the three override flags, and channel unit ids in the fixed order that DeserializeProperties reads back.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(TargetEffect.enabled.value);
			properties.Add(TargetEffect.intensity.overrideState);
			properties.Add(TargetEffect.size.overrideState);
			properties.Add(TargetEffect.lumContrib.overrideState);
			properties.Add(serialization.AddUnitAndGetId(Intensity));
			properties.Add(serialization.AddUnitAndGetId(Size));
			properties.Add(serialization.AddUnitAndGetId(LumContrib));
			return properties;
		}
	
		public override void DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			TargetEffect.enabled.Override((bool)properties[0] && !Settings.DisableAdvancedGraphics.Value);
			TargetEffect.intensity.overrideState = (bool)properties[1];
			TargetEffect.size.overrideState = (bool)properties[2];
			TargetEffect.lumContrib.overrideState = (bool)properties[3];
			Intensity = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
			Size = deserialization.GetUnitFromId<ValueChannel>(properties[5]);
			LumContrib = deserialization.GetUnitFromId<ValueChannel>(properties[6]);
		}
	
		/// <summary>Snapshots the profile's colored and channel values before Reset replaces them with controllable defaults.</summary>
		protected override void SetupDefault()
		{
			DefaultColored = TargetEffect.colored.value;
			DefaultIntensity = TargetEffect.intensity.value;
			DefaultSize = TargetEffect.size.value;
			DefaultLumContrib = TargetEffect.lumContrib.value;
		}
	
		protected override void Reset()
		{
			Intensity = new ConstantChannel(DefaultIntensity);
			Size = new ConstantChannel(DefaultSize);
			LumContrib = new ConstantChannel(DefaultLumContrib);
			TargetEffect.colored.overrideState = false;
			TargetEffect.intensity.overrideState = false;
			TargetEffect.size.overrideState = false;
			TargetEffect.lumContrib.overrideState = false;
			TargetEffect.colored.value = DefaultColored;
		}
	
		public GrainController()
		{
		}
	}
	
}