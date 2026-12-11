using System;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Immutable payload a Trigger dispatches to its bound TriggerChannel, describing one eased value ramp to be evaluated from StartTiming over Duration.</summary>
	public struct TriggerValueDispatchEvent
	{
		public float Value;
	
		/// <summary>Interpolation invoked as Easing(from, to, progress) where progress is normalized elapsed time in [0, 1].</summary>
		public Func<float, float, float, float> Easing;
	
		/// <summary>Gameplay timing, in milliseconds, at which the ramp begins; channels use it to compute elapsed progress.</summary>
		public int StartTiming;
	
		/// <summary>Ramp length in milliseconds; Trigger.Dispatch clamps it to at least 1 to avoid division by zero.</summary>
		public int Duration;
	}
	
}