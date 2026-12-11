using System;

namespace ArcCreate.Gameplay.Data
{
	/// <summary>Contract for notes that span a duration, exposing their end timing and end chart position for judgement and rendering.</summary>
	public interface ILongNote : INote, IComparable<INote>
	{
		/// <summary>Chart timing at which the long note's tail ends.</summary>
		int EndTiming { get; }
	
		/// <summary>Floor position of the long note's tail, used to compute the hold mesh and clipping.</summary>
		double EndFloorPosition { get; }
	}
	
}