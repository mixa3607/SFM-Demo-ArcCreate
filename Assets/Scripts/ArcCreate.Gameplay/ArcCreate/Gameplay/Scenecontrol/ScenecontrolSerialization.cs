using System;
using System.Collections.Generic;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Assigns stable index ids to scene-control units and serializes each into a SerializedUnit list that ScenecontrolService.Export writes to JSON.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	public class ScenecontrolSerialization
	{
		/// <summary>Units in serialization order; a unit's index in this list is the id used by cross-referencing channel properties.</summary>
		private readonly List<ISerializableUnit> units = new List<ISerializableUnit>();
	
		/// <summary>Serialized output kept parallel to units; exposed through Result for JSON export.</summary>
		private readonly List<SerializedUnit> serializedUnits;
	
		/// <summary>Maps already-registered units to their id so shared unit references are serialized only once.</summary>
		private readonly Dictionary<ISerializableUnit, int> idLookup = new Dictionary<ISerializableUnit, int>();
	
		public List<SerializedUnit> Result => serializedUnits;
	
		public ScenecontrolSerialization()
		{
			ScenecontrolVersioning versioning = new ScenecontrolVersioning(EnabledFeatures.All);
			units.Add(versioning);
			idLookup.Add(versioning, 0);
			serializedUnits = new List<SerializedUnit>
			{
				new SerializedUnit
				{
					Type = GetTypeFromUnit(versioning),
					Properties = versioning.SerializeProperties(this)
				}
			};
		}
	
		/// <summary>Registers unit if unseen, appends its serialized entry, and returns its id, or null when unit is null.</summary>
		public int? AddUnitAndGetId(ISerializableUnit unit)
		{
			if (unit == null)
			{
				return null;
			}
	
			if (idLookup.TryGetValue(unit, out int id))
			{
				return id;
			}
	
			units.Add(unit);
			id = units.Count - 1;
			idLookup.Add(unit, id);
			serializedUnits.Add(default(SerializedUnit));
			serializedUnits[id] = new SerializedUnit
			{
				Type = GetTypeFromUnit(unit),
				Properties = unit.SerializeProperties(this)
			};
			return id;
		}
	
		/// <summary>Resolves the string type key (e.g. 'channel.sine') for a unit, falling back to ISceneController.SerializedType and throwing on unknown types.</summary>
		public string GetTypeFromUnit(ISerializableUnit unit)
		{
			if (unit is ScenecontrolVersioning)
			{
				return "versioning";
			}
			if (unit is Context)
			{
				return "context";
			}
			if (unit is KeyChannel)
			{
				return "channel.key";
			}
			if (unit is FFTChannel)
			{
				return "channel.fft";
			}
			if (unit is ClampChannel)
			{
				return "channel.clamp";
			}
			if (unit is ConditionalChannel)
			{
				return "channel.condition";
			}
			if (unit is ConstantChannel)
			{
				return "channel.const";
			}
			if (unit is CosChannel)
			{
				return "channel.cos";
			}
			if (unit is ExpChannel)
			{
				return "channel.exp";
			}
			if (unit is InverseChannel)
			{
				return "channel.inverse";
			}
			if (unit is MaxChannel)
			{
				return "channel.max";
			}
			if (unit is MinChannel)
			{
				return "channel.min";
			}
			if (unit is NegateChannel)
			{
				return "channel.negate";
			}
			if (unit is NoiseChannel)
			{
				return "channel.noise";
			}
			if (unit is ProductChannel)
			{
				return "channel.product";
			}
			if (unit is ModuloChannel)
			{
				return "channel.modulo";
			}
			if (unit is RandomChannel)
			{
				return "channel.random";
			}
			if (unit is SawChannel)
			{
				return "channel.saw";
			}
			if (unit is SineChannel)
			{
				return "channel.sine";
			}
			if (unit is SumChannel)
			{
				return "channel.sum";
			}
			if (unit is AccumulatingTriggerChannel)
			{
				return "channel.trigger.accumulate";
			}
			if (unit is LoopingTriggerChannel)
			{
				return "channel.trigger.loop";
			}
			if (unit is StackingTriggerChannel)
			{
				return "channel.trigger.stack";
			}
			if (unit is SettingTriggerChannel)
			{
				return "channel.trigger.set";
			}
			if (unit is KeyStringChannel)
			{
				return "channel.string.key";
			}
			if (unit is ConstantTextChannel)
			{
				return "channel.text.constant";
			}
			if (unit is KeyTextChannel)
			{
				return "channel.text.key";
			}
			if (unit is ConcatTextChannel)
			{
				return "channel.text.concat";
			}
			if (unit is ValueToTextChannel)
			{
				return "channel.text.value";
			}
			if (unit is DropRateChannel)
			{
				return "channel.context.droprate";
			}
			if (unit is GlobalOffsetChannel)
			{
				return "channel.context.globaloffset";
			}
			if (unit is CurrentScoreChannel)
			{
				return "channel.context.currentscore";
			}
			if (unit is CurrentComboChannel)
			{
				return "channel.context.currentcombo";
			}
			if (unit is CurrentTimingChannel)
			{
				return "channel.context.currenttiming";
			}
			if (unit is ScreenWidthChannel)
			{
				return "channel.context.screenwidth";
			}
			if (unit is ScreenHeightChannel)
			{
				return "channel.context.screenheight";
			}
			if (unit is ScreenIs16By9Channel)
			{
				return "channel.context.is16by9";
			}
			if (unit is BPMChannel)
			{
				return "channel.context.bpm";
			}
			if (unit is DivisorChannel)
			{
				return "channel.context.divisor";
			}
			if (unit is FloorPositionChannel)
			{
				return "channel.context.floorposition";
			}
			if (unit is JudgementTrigger)
			{
				return "trigger.judgement";
			}
			if (unit is ObserveTrigger)
			{
				return "trigger.observe";
			}
	
			string serializedType = (unit as ISceneController)?.SerializedType;
			if (!string.IsNullOrEmpty(serializedType))
			{
				return serializedType;
			}
			throw new Exception("Could not get type of object: " + unit.GetType().Name);
		}
	}
	
}