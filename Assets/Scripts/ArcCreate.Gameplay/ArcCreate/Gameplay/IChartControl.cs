using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;

namespace ArcCreate.Gameplay
{
	/// <summary>Chart query and mutation contract exposed to gameplay systems (via GameplayManager.Chart) and implemented by ChartService.</summary>
	public interface IChartControl
	{
		List<TimingGroup> TimingGroups { get; }
	
		/// <summary>Toggles segment-by-segment arc rebuilding; backed by the global Values.EnableArcRebuildSegment setting.</summary>
		bool EnableArcRebuildSegment { get; set; }
	
		int NoteCount { get; }
	
		/// <summary>Inserts events into their owning timing group (or camera/scenecontrol service) as an incremental chart edit.</summary>
		void AddEvents(IEnumerable<ArcEvent> events);
	
		void RemoveEvents(IEnumerable<ArcEvent> events);
	
		void UpdateEvents(IEnumerable<ArcEvent> events);
	
		TimingGroup GetTimingGroup(int tg);
	
		void RemoveTimingGroup(TimingGroup group);
	
		void InsertTimingGroup(TimingGroup group);
	
		IEnumerable<T> GetAll<T>() where T : ArcEvent;
	
		/// <summary>Enumerates events of type T touching [from, to); when overlapCompletely is true only events fully inside the range are returned, otherwise partial overlaps are included.</summary>
		IEnumerable<T> FindEventsWithinRange<T>(int from, int to, bool overlapCompletely = true) where T : ArcEvent;
	
		/// <summary>Yields notes belonging only to visible timing groups, for use by the render pass.</summary>
		IEnumerable<Note> GetRenderingNotes();
	
		void Clear();
	}
	
}