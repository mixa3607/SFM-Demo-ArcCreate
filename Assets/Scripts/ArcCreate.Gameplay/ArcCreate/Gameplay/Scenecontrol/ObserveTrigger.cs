using System.Collections.Generic;
using ArcCreate.Utility;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Trigger that polls a target ValueChannel and fires its dispatch when the target crosses either the upper or lower threshold.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ObserveTrigger : Trigger
	{
		private ValueChannel target;
	
		private ValueChannel above;
	
		private ValueChannel below;
	
		/// <summary>Previous poll's target-minus-upper-threshold difference, used to detect a rising zero crossing.</summary>
		private float lastDiffToAbove = float.MaxValue;
	
		/// <summary>Previous poll's target-minus-lower-threshold difference, used to detect a falling zero crossing.</summary>
		private float lastDiffToBelow = float.MinValue;
	
		public ObserveTrigger()
		{
		}
	
		public ObserveTrigger(ValueChannel target)
		{
			this.target = target;
			above = new ConstantChannel(float.MaxValue);
			below = new ConstantChannel(float.MinValue);
		}
	
		[EmmyDoc("Set the upper threshold value. The channel activates if the target channel's value go above the lower threshold")]
		public ObserveTrigger GoAbove(ValueChannel above)
		{
			this.above = above;
			return this;
		}
	
		[EmmyDoc("Set the lower threshold value. The channel activates if the target channel's value go below the lower threshold")]
		public ObserveTrigger GoBelow(ValueChannel below)
		{
			this.below = below;
			return this;
		}
	
		[EmmyDoc("Sets the value to send to the TriggerChannel bound to this trigger.")]
		public ObserveTrigger Dispatch(ValueChannel value, ValueChannel duration = null, [EmmyChoice(new string[]
		{
			"linear", "l", "inconstant", "inconst", "cnsti", "outconstant", "outconst", "cnsto", "inoutconstant", "inoutconst",
			"cnstb", "insine", "si", "outsine", "so", "inoutsine", "b", "inquadratic", "inquad", "2i",
			"outquadratic", "outquad", "2o", "inoutquadratic", "inoutquad", "2b", "incubic", "3i", "outcubic", "outcube",
			"3o", "inoutcubic", "inoutcube", "3b", "inquartic", "inquart", "4i", "outquartic", "outquart", "4o",
			"inoutquartic", "inoutquart", "4b", "inquintic", "inquint", "5i", "outquintic", "outquint", "5o", "inoutquintic",
			"inoutquint", "5b", "inexponential", "inexpo", "exi", "outexponential", "outexpo", "exo", "inoutexponential", "inoutexpo",
			"exb", "incircle", "incirc", "ci", "outcircle", "outcirc", "co", "inoutcircle", "inoutcirc", "cb",
			"inback", "bki", "outback", "bko", "inoutback", "bkb", "inelastic", "eli", "outelastic", "elo",
			"inoutelastic", "elb", "inbounce", "bni", "outbounce", "bno", "inoutbounce", "bnb"
		})] string easing = null)
		{
			ValueChannel resolvedDuration = duration ?? ValueChannel.ConstantOneChannel;
			TriggerDispatch = new TriggerValueDispatch
			{
				Value = value,
				Duration = resolvedDuration,
				Easing = Easing.FromString(easing),
				EasingString = easing
			};
			return this;
		}
	
		/// <summary>Samples the target against both thresholds each poll and dispatches exactly once when either boundary is crossed.</summary>
		public override void Poll(int timing)
		{
			float targetValue = target.ValueAt(timing);
			float aboveValue = above.ValueAt(timing);
			float targetValueForBelow = target.ValueAt(timing);
			float diffToAbove = targetValue - aboveValue;
			float belowValue = below.ValueAt(timing);
			float diffToBelow = targetValueForBelow - belowValue;
	
			if (lastDiffToAbove < 0f && diffToAbove >= 0f)
			{
				Dispatch(timing);
			}
	
			if (lastDiffToBelow > 0f && diffToBelow <= 0f)
			{
				Dispatch(timing);
			}
	
			lastDiffToAbove = diffToAbove;
			lastDiffToBelow = diffToBelow;
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object>
			{
				serialization.AddUnitAndGetId(target),
				serialization.AddUnitAndGetId(above),
				serialization.AddUnitAndGetId(below),
				serialization.AddUnitAndGetId(TriggerDispatch.Value),
				serialization.AddUnitAndGetId(TriggerDispatch.Duration),
				TriggerDispatch.EasingString
			};
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			target = deserialization.GetUnitFromId<ValueChannel>(properties[0]);
			above = deserialization.GetUnitFromId<ValueChannel>(properties[1]);
			below = deserialization.GetUnitFromId<ValueChannel>(properties[2]);
			ValueChannel value = deserialization.GetUnitFromId<ValueChannel>(properties[3]);
			ValueChannel duration = deserialization.GetUnitFromId<ValueChannel>(properties[4]);
			string easingString = (string)properties[5];
			TriggerDispatch = new TriggerValueDispatch
			{
				Value = value,
				Duration = duration,
				EasingString = easingString,
				Easing = Easing.FromString(easingString)
			};
		}
	}
	
}