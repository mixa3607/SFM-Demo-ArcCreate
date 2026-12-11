using System;
using System.Collections.Generic;
using System.Linq;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Resolves serialized scenecontrol units into typed instances and caches them by index so later units can reference earlier ones by id.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	public class ScenecontrolDeserialization
	{
		private readonly Scene scene;
	
		private readonly PostProcessing postProcessing;
	
		private readonly List<SerializedUnit> serializedUnits;
	
		private readonly ISerializableUnit[] deserialized;
	
		private EnabledFeatures features;
	
		public List<ISerializableUnit> Result => deserialized.ToList();
	
		public ScenecontrolDeserialization(Scene scene, PostProcessing postProcessing, List<SerializedUnit> serializedUnits)
		{
			this.serializedUnits = serializedUnits;
			this.scene = scene;
			this.postProcessing = postProcessing;
			deserialized = new ISerializableUnit[serializedUnits.Count];
			for (int i = 0; i < serializedUnits.Count; i++)
			{
				ISerializableUnit serializableUnit = deserialized[i];
				if (serializableUnit == null)
				{
					SerializedUnit serializedUnit = this.serializedUnits[i];
					serializableUnit = GetUnitFromType(serializedUnit.Type);
					serializableUnit.DeserializeProperties(serializedUnit.Properties, features, this);
					if (serializableUnit is ScenecontrolVersioning versioning)
					{
						features = versioning.Features;
					}
				}
				deserialized[i] = serializableUnit;
			}
		}
	
		/// <summary>Lazily deserializes and caches the unit at the given index, updating the active feature flags when the unit is a versioning entry.</summary>
		public ISerializableUnit GetUnitFromId(int id)
		{
			ISerializableUnit serializableUnit = deserialized[id];
			if (serializableUnit == null)
			{
				SerializedUnit serializedUnit = serializedUnits[id];
				serializableUnit = GetUnitFromType(serializedUnit.Type);
				serializableUnit.DeserializeProperties(serializedUnit.Properties, features, this);
				if (serializableUnit is ScenecontrolVersioning versioning)
				{
					features = versioning.Features;
				}
			}
			return serializableUnit;
		}
	
		public T GetUnitFromId<T>(object idObject) where T : class, ISerializableUnit
		{
			if (idObject != null)
			{
				int id = Convert.ToInt32(idObject);
				return GetUnitFromId(id) as T;
			}
			return null;
		}
	
		/// <summary>Maps a serialized type name to a channel, trigger or controller instance, falling back to scene and post-processing controller factories and throwing if unresolved.</summary>
		public ISerializableUnit GetUnitFromType(string type)
		{
			switch (type)
			{
			case "channel.string.key":
				return new KeyStringChannel();
			case "channel.noise":
				return new NoiseChannel();
			case "channel.trigger.set":
				return new SettingTriggerChannel();
			case "trigger.judgement":
				return new JudgementTrigger();
			case "versioning":
				return new ScenecontrolVersioning(EnabledFeatures.None);
			case "channel.fft":
				return new FFTChannel();
			case "channel.context.floorposition":
				return new FloorPositionChannel();
			case "channel.text.value":
				return new ValueToTextChannel();
			case "channel.const":
				return new ConstantChannel();
			case "channel.random":
				return new RandomChannel();
			case "channel.cos":
				return new CosChannel();
			case "channel.trigger.stack":
				return new StackingTriggerChannel();
			case "channel.text.constant":
				return new ConstantTextChannel();
			case "channel.condition":
				return new ConditionalChannel();
			case "channel.context.globaloffset":
				return new GlobalOffsetChannel();
			case "channel.text.key":
				return new KeyTextChannel();
			case "channel.clamp":
				return new ClampChannel();
			case "channel.sum":
				return new SumChannel();
			case "channel.saw":
				return new SawChannel();
			case "channel.context.bpm":
				return new BPMChannel();
			case "channel.exp":
				return new ExpChannel();
			case "trigger.observe":
				return new ObserveTrigger();
			case "channel.context.screenheight":
				return new ScreenHeightChannel();
			case "channel.text.concat":
				return new ConcatTextChannel();
			case "channel.key":
				return new KeyChannel();
			case "channel.context.currentscore":
				return new CurrentScoreChannel();
			case "channel.min":
				return new MinChannel();
			case "channel.trigger.loop":
				return new LoopingTriggerChannel();
			case "channel.context.divisor":
				return new DivisorChannel();
			case "channel.max":
				return new MaxChannel();
			case "channel.sine":
				return new SineChannel();
			case "channel.context.screenwidth":
				return new ScreenWidthChannel();
			case "channel.trigger.accumulate":
				return new AccumulatingTriggerChannel();
			case "channel.product":
				return new ProductChannel();
			case "channel.context.currenttiming":
				return new CurrentTimingChannel();
			case "channel.inverse":
				return new InverseChannel();
			case "channel.context.droprate":
				return new DropRateChannel();
			case "channel.context.is16by9":
				return new ScreenIs16By9Channel();
			case "channel.modulo":
				return new ModuloChannel();
			case "channel.context.currentcombo":
				return new CurrentComboChannel();
			case "channel.negate":
				return new NegateChannel();
			case "context":
				return Services.Scenecontrol.Context;
			}
			Controller controller = scene.CreateFromTypeName(type);
			if (controller != null)
			{
				return controller;
			}
			ISceneController sceneController = postProcessing.CreateFromTypeName(type);
			if (sceneController != null)
			{
				return sceneController;
			}
			throw new Exception("Could not resolve object type " + type);
		}
	}
	
}