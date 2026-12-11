using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Trigger channel that instantly adopts the most recent trigger event's value, ignoring easing and duration.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class SettingTriggerChannel : TriggerChannel
	{
		/// <summary>Latest value dispatched by a trigger, held constant until the next dispatch or reset.</summary>
		private float currentValue;
	
		public SettingTriggerChannel()
			: base(new Trigger[0])
		{
		}
	
		public SettingTriggerChannel(Trigger[] triggers)
			: base(triggers)
		{
		}
	
		/// <summary>Captures the event's value directly so the channel jumps to it without interpolation.</summary>
		public override void Dispatch(TriggerValueDispatchEvent value)
		{
			currentValue = value.Value;
		}
	
		public override void Reset()
		{
			currentValue = 0f;
		}
	
		protected override float CalculateAfterPoll(int timing)
		{
			return currentValue;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}