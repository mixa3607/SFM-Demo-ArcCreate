using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>ValueChannel that samples a timing group's cumulative floor position at a given timing, exposed to scenecontrol scripts via Context.FloorPosition.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class FloorPositionChannel : ValueChannel
	{
		/// <summary>Timing group resolved from Services.Chart; its GroupNumber is the sole serialized property.</summary>
		private TimingGroup group;
	
		public FloorPositionChannel()
		{
			base.Reset();
		}
	
		public FloorPositionChannel(int tg)
		{
			base.Reset();
			group = Services.Chart.GetTimingGroup(tg);
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			group = Services.Chart.GetTimingGroup((int)properties[0]);
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object> { group.GroupNumber };
		}
	
		/// <summary>Returns the timing group's floor position at the given timing, truncated from double to float.</summary>
		public override float ValueAt(int timing)
		{
			return (float)group.GetFloorPosition(timing);
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}