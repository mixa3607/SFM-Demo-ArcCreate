using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>ValueChannel that returns the same constant value at every timing, also used as the zero/one constant channels of ValueChannel.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
	[MoonSharpUserData]
	public class ConstantChannel : ValueChannel
	{
		/// <summary>Constant value returned by ValueAt and persisted by the scenecontrol serializer.</summary>
		private float val;
	
		public ConstantChannel()
		{
			base.Reset();
		}
	
		public ConstantChannel(float value)
		{
			base.Reset();
			this.val = value;
		}
	
		public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
		{
			val = (float)(double)properties[0];
		}
	
		public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
		{
			return new List<object> { val };
		}
	
		public override float ValueAt(int timing)
		{
			return val;
		}
	
		protected override IEnumerable<ValueChannel> GetChildrenChannels()
		{
			yield break;
		}
	}
	
}