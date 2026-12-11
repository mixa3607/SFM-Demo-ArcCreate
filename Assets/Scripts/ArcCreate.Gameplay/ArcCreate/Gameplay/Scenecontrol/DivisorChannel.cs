using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Read-only scenecontrol value channel that samples a timing group's note divisor, constructed via Context.Divisor(timingGroup).</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class DivisorChannel : ValueChannel
	{
		/// <summary>Timing group whose divisor is sampled at the requested timing; also the value persisted on serialization.</summary>
		private TimingGroup group;
	
		public DivisorChannel()
		{
			base.Reset();
		}
	
		public DivisorChannel(int tg)
		{
			base.Reset();
			group = Services.Chart.GetTimingGroup(tg);
		}
	
		/// <summary>Restores the channel from the stored timing group number at property index 0.</summary>
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			group = Services.Chart.GetTimingGroup((int)(long)properties[0]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object> { group.GroupNumber };
		}
	
		public override float ValueAt(int timing)
		{
			return group.GetDivisor(timing);
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}