using System.Collections.Generic;
using MoonSharp.Interpreter;
using UnityEngine;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Abstract scenecontrol trigger that subclasses poll each frame and emit value/duration/easing events to the TriggerChannel it is bound to.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public abstract class Trigger : ISerializableUnit
	{
		/// <summary>Channel this trigger was registered with; receives every event emitted via Dispatch.</summary>
		private TriggerChannel channel;
	
		/// <summary>Value, duration, easing function, and easing string used when this trigger fires.</summary>
		[MoonSharpHidden]
		public TriggerValueDispatch TriggerDispatch { get; set; }
	
		/// <summary>Called by TriggerChannel on construction or deserialization to route this trigger's dispatches to that channel.</summary>
		[MoonSharpHidden]
		public void BindToChannel(TriggerChannel channel)
		{
			this.channel = channel;
		}
	
		[MoonSharpHidden]
		public abstract void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization);
	
		void ISerializableUnit.DeserializeProperties(List<object> properties, EnabledFeatures features, ScenecontrolDeserialization deserialization)
		{
			DeserializeProperties(properties, deserialization);
		}
	
		/// <summary>Invoked each frame by the bound channel's ValueAt to evaluate trigger conditions at the given timing.</summary>
		[MoonSharpHidden]
		public abstract void Poll(int timing);
	
		[MoonSharpHidden]
		public abstract List<object> SerializeProperties(ScenecontrolSerialization serialization);
	
		/// <summary>Sends the configured value/duration/easing to the bound channel, clamping duration to at least 1 timing unit.</summary>
		[MoonSharpHidden]
		protected virtual void Dispatch(int timing)
		{
			TriggerValueDispatch triggerDispatch = TriggerDispatch;
			TriggerValueDispatchEvent value = new TriggerValueDispatchEvent
			{
				Value = triggerDispatch.Value.ValueAt(timing),
				Easing = triggerDispatch.Easing,
				StartTiming = timing,
				Duration = (int)Mathf.Max(1f, triggerDispatch.Duration.ValueAt(timing))
			};
			channel.Dispatch(value);
		}
	}
	
}