using System.Collections.Generic;
using EmmySharp;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Abstract value channel that polls its bound triggers each call and derives its value from the dispatched trigger events; subclasses control how those events combine.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public abstract class TriggerChannel : ValueChannel
	{
		/// <summary>Triggers owned by this channel; each is bound back to this channel and polled on every ValueAt call.</summary>
		private Trigger[] triggers;
	
		/// <summary>Baseline value subclasses add to their dispatched value when computing the channel output.</summary>
		protected ValueChannel BaseValue { get; private set; }
	
		public TriggerChannel(Trigger[] triggers)
		{
			BaseValue = ValueChannel.ConstantZeroChannel;
			this.triggers = triggers;
			foreach (Trigger trigger in triggers)
			{
				trigger.BindToChannel(this);
			}
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			triggers = new Trigger[properties.Count];
			for (int i = 0; i < triggers.Length; i++)
			{
				Trigger trigger = deserialization.GetUnitFromId<Trigger>(properties[i]);
				triggers[i] = trigger;
				trigger.BindToChannel(this);
			}
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			List<object> triggerIds = new List<object>();
			foreach (Trigger trigger in triggers)
			{
				triggerIds.Add(serialization.AddUnitAndGetId(trigger));
			}
			return triggerIds;
		}
	
		[EmmyDoc("Sets the base value of this channel.")]
		public TriggerChannel SetBaseValue(ValueChannel value)
		{
			BaseValue = value;
			return this;
		}
	
		/// <summary>Polls every bound trigger at the given timing before letting the subclass calculate the resulting channel value.</summary>
		public override float ValueAt(int timing)
		{
			foreach (Trigger trigger in triggers)
			{
				trigger.Poll(timing);
			}
			return CalculateAfterPoll(timing);
		}
	
		[MoonSharpHidden]
		public abstract void Dispatch(TriggerValueDispatchEvent value);
	
		protected abstract float CalculateAfterPoll(int timing);
	}
	
}