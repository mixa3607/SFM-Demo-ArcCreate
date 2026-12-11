using System;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Payload carried by a Trigger describing the value, duration, and easing to apply when the trigger fires on its bound TriggerChannel.</summary>
	public struct TriggerValueDispatch
	{
		public ValueChannel Value;
	
		public Func<float, float, float, float> Easing;
	
		/// <summary>Channel evaluated at dispatch time to obtain the tween duration, clamped to at least 1 in Trigger.Dispatch.</summary>
		public ValueChannel Duration;
	
		/// <summary>Original easing alias string, retained so the dispatch can be serialized and rebuilt via Easing.FromString.</summary>
		public string EasingString;
	}
	
}