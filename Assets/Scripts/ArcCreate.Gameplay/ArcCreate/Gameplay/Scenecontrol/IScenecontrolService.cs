using System.Collections.Generic;
using ArcCreate.Gameplay.Chart;
using ArcCreate.Gameplay.Data;
using TMPro;

namespace ArcCreate.Gameplay.Scenecontrol
{
	/// <summary>Owns the chart's scenecontrol events, dispatches per-frame updates to the referenced scene controllers, and exposes font/scene lookups used by scenecontrol expressions.</summary>
	public interface IScenecontrolService : IScenecontrolControl
	{
		List<ScenecontrolEvent> Events { get; }
	
		void Load(List<ScenecontrolEvent> scenecontrols);
	
		void UpdateScenecontrol(int currentTiming);
	
		/// <summary>Returns events whose timing lies in the inclusive [from, to] range via a binary search for the lower bound.</summary>
		IEnumerable<ScenecontrolEvent> FindByTiming(int from, int to);
	
		/// <summary>Returns events whose timing lies in the inclusive [from, to] range by scanning the event list linearly.</summary>
		IEnumerable<ScenecontrolEvent> FindWithinRange(int from, int to);
	
		void Add(IEnumerable<ScenecontrolEvent> events);
	
		void Remove(IEnumerable<ScenecontrolEvent> events);
	
		void Change(IEnumerable<ScenecontrolEvent> events);
	
		void RemoveTimingGroup(TimingGroup group);
	
		void InsertTimingGroup(TimingGroup group);
	
		void Clear();
	
		/// <summary>Registers a controller so its UpdateController/CleanController is driven by the service, ignoring duplicates.</summary>
		void AddReferencedController(ISceneController controller);
	
		/// <summary>Resolves a TMP font by display name or asset name, falling back to the service's default font when unmatched.</summary>
		TMP_FontAsset GetFont(string font);
	}
	
}