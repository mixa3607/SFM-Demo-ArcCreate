using System;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Flags for optional scenecontrol feature sets recorded per chart; gates which note-group properties are serialized/deserialized by Controller and ISerializableUnit.</summary>
	[Flags]
	public enum EnabledFeatures : long
	{
		None = 0L,
		/// <summary>Enables the five judge size/offset channels on note-group controllers during deserialization.</summary>
		JudgeManipulation = 1L,
		/// <summary>Enables the drop-rate channel and enable flag on note-group controllers during deserialization.</summary>
		DropRateManipulation = 2L,
		All = JudgeManipulation | DropRateManipulation
	}
	
}