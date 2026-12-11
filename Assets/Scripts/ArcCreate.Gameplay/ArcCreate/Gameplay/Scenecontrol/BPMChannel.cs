using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Scenecontrol value channel that reports the BPM of a timing group at a given timing point.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class BPMChannel : ValueChannel
	{
		/// <summary>Timing group whose BPM timeline this channel samples.</summary>
		private TimingGroup group;
	
		public BPMChannel()
		{
		}
	
		public BPMChannel(int tg)
		{
			group = Services.Chart.GetTimingGroup(tg);
		}
	
		/// <summary>Resolves the timing group from the first serialized property, which stores its group number.</summary>
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			group = Services.Chart.GetTimingGroup((int)(long)properties[0]);
		}
	
		/// <summary>Persists only the timing group number so the channel can be rebound on load.</summary>
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object> { group.GroupNumber };
		}
	
		/// <summary>Returns the timing group's BPM at the supplied chart timing.</summary>
		public override float ValueAt(int timing)
		{
			return group.GetBpm(timing);
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}