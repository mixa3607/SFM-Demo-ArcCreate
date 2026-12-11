using System.Collections.Generic;
using MoonSharp.Interpreter;

namespace ArcCreate.Gameplay.Scenecontrol
{
    /// <summary>Read-only leaf channel that always evaluates to the current gameplay drop rate setting; created by Context.DropRate for use in scenecontrol expressions.</summary>
    [Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T17-51-59-025Z-f720e296", Notes = 0)]
    [MoonSharpUserData]
    public class DropRateChannel : ValueChannel
    {
        public override void DeserializeProperties(List<object> properties, ScenecontrolDeserialization deserialization)
        {
        }

        /// <summary>Leaf channel with no owned state, so nothing is emitted; returns null by contract.</summary>
        public override List<object> SerializeProperties(ScenecontrolSerialization serialization)
        {
            return null;
        }

        public override float ValueAt(int timing)
        {
            IntSetting dropRate = Settings.DropRate;
            return dropRate.Value;
        }

        /// <summary>Leaf channel with no child channels to traverse for name lookup.</summary>
        protected override IEnumerable<ValueChannel> GetChildrenChannels()
        {
            yield break;
        }
    }
}
