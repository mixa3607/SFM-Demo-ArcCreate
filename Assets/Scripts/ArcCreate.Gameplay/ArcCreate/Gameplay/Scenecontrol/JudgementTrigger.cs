using System;
using System.Collections.Generic;
using ArcCreate.Gameplay.Judgement;
using ArcCreate.Utility;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol trigger that dispatches its bound channel once per matching judgement result (Max, Perfect/Good/Miss early or late) recorded during the current frame.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-07-53-137Z-f93affff", Notes = 0)]
	[MoonSharpUserData]
	public class JudgementTrigger : Trigger
	{
		private bool triggerOnMax;
	
		private bool triggerOnPerfectEarly;
	
		private bool triggerOnPerfectLate;
	
		private bool triggerOnGoodEarly;
	
		private bool triggerOnGoodLate;
	
		private bool triggerOnMissEarly;
	
		private bool triggerOnMissLate;
	
		[EmmyDoc("Sets the channel to listen to Max judge event")]
		public JudgementTrigger OnMax()
		{
			triggerOnMax = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Perfect judge event")]
		public JudgementTrigger OnPerfect()
		{
			triggerOnPerfectEarly = true;
			triggerOnPerfectLate = true;
			triggerOnMax = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Early Perfect judge event")]
		public JudgementTrigger OnPerfectEarly()
		{
			triggerOnPerfectEarly = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Late Perfect judge event")]
		public JudgementTrigger OnPerfectLate()
		{
			triggerOnPerfectLate = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Good judge event")]
		public JudgementTrigger OnGood()
		{
			triggerOnGoodEarly = true;
			triggerOnGoodLate = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Early Good judge event")]
		public JudgementTrigger OnGoodEarly()
		{
			triggerOnGoodEarly = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Late Good judge event")]
		public JudgementTrigger OnGoodLate()
		{
			triggerOnGoodLate = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Miss judge event")]
		public JudgementTrigger OnMiss()
		{
			triggerOnMissEarly = true;
			triggerOnMissLate = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Early Miss judge event")]
		public JudgementTrigger OnMissEarly()
		{
			triggerOnMissEarly = true;
			return this;
		}
	
		[EmmyDoc("Sets the channel to listen to Late Miss judge event")]
		public JudgementTrigger OnMissLate()
		{
			triggerOnMissLate = true;
			return this;
		}
	
		[EmmyDoc("Sets the value to send to the TriggerChannel bound to this trigger.")]
		public JudgementTrigger Dispatch(ValueChannel value, ValueChannel duration = null, [EmmyChoice(new string[]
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
			ValueChannel actualDuration = ((duration != null) ? duration : ValueChannel.ConstantOneChannel);
			Func<float, float, float, float> easingFunc = Easing.FromString(easing);
			TriggerValueDispatch dispatch = TriggerDispatch;
			dispatch.Value = value;
			dispatch.Duration = actualDuration;
			dispatch.EasingString = easing;
			dispatch.Easing = easingFunc;
			TriggerDispatch = dispatch;
			return this;
		}
	
		/// <summary>Scans this frame's judgements from IScoreService and dispatches once for each result whose early/late flag is enabled.</summary>
		public override void Poll(int timing)
		{
			List<JudgementResult> judgementsThisFrame = Services.Score.GetJudgementsThisFrame();
			for (int i = 0; i < judgementsThisFrame.Count; i++)
			{
				switch (judgementsThisFrame[i])
				{
				case JudgementResult.MissEarly:
					if (triggerOnMissEarly)
					{
						Dispatch(timing);
					}
					break;
				case JudgementResult.GoodEarly:
					if (triggerOnGoodEarly)
					{
						Dispatch(timing);
					}
					break;
				case JudgementResult.PerfectEarly:
					if (triggerOnPerfectEarly)
					{
						Dispatch(timing);
					}
					break;
				case JudgementResult.Max:
					if (triggerOnMax)
					{
						Dispatch(timing);
					}
					break;
				case JudgementResult.PerfectLate:
					if (triggerOnPerfectLate)
					{
						Dispatch(timing);
					}
					break;
				case JudgementResult.GoodLate:
					if (triggerOnGoodLate)
					{
						Dispatch(timing);
					}
					break;
				case JudgementResult.MissLate:
					if (triggerOnMissLate)
					{
						Dispatch(timing);
					}
					break;
				}
			}
		}
	
		/// <summary>Serializes the seven early/late flags followed by the dispatch value id, duration id and easing string; DeserializeProperties expects this exact order.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> properties = new List<object>();
			properties.Add(triggerOnMax);
			properties.Add(triggerOnPerfectEarly);
			properties.Add(triggerOnPerfectLate);
			properties.Add(triggerOnGoodEarly);
			properties.Add(triggerOnGoodLate);
			properties.Add(triggerOnMissEarly);
			properties.Add(triggerOnMissLate);
			TriggerValueDispatch dispatch = TriggerDispatch;
			properties.Add(serialization.AddUnitAndGetId(dispatch.Value));
			properties.Add(serialization.AddUnitAndGetId(dispatch.Duration));
			properties.Add(dispatch.EasingString);
			return properties;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			triggerOnMax = (bool)properties[0];
			triggerOnPerfectEarly = (bool)properties[1];
			triggerOnPerfectLate = (bool)properties[2];
			triggerOnGoodEarly = (bool)properties[3];
			triggerOnGoodLate = (bool)properties[4];
			triggerOnMissEarly = (bool)properties[5];
			triggerOnMissLate = (bool)properties[6];
			ValueChannel value = deserialization.GetUnitFromId<ValueChannel>(properties[7]);
			ValueChannel duration = deserialization.GetUnitFromId<ValueChannel>(properties[8]);
			string easingString = (string)properties[9];
			Func<float, float, float, float> easingFunc = Easing.FromString(easingString);
			TriggerValueDispatch dispatch = TriggerDispatch;
			dispatch.Value = value;
			dispatch.Duration = duration;
			dispatch.EasingString = easingString;
			dispatch.Easing = easingFunc;
			TriggerDispatch = dispatch;
		}
	}
	
}