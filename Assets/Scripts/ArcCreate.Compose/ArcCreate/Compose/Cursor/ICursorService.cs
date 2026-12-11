using System;
using ArcCreate.Compose.Navigation;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ArcCreate.Compose.Cursor
{
	/// <summary>Exposes the lane/timing cursor state and interactive selection requests implemented by CursorService.</summary>
	public interface ICursorService
	{
		bool EnableLaneCursor { get; set; }
	
		bool IsHittingLane { get; }
	
		int CursorTiming { get; }
	
		int CursorLane { get; }
	
		Vector3 CursorWorldPosition { get; }
	
		bool IsCursorAboveViewport { get; }
	
		/// <summary>Enters timing-selection mode, invoking update on movement and constraint to reject invalid timings, and resolves to (confirmed, timing).</summary>
		UniTask<(bool, int)> RequestTimingSelection(SubAction confirm, SubAction cancel, Action<int> update = null, Func<int, bool> constraint = null);
	
		/// <summary>Enters lane-selection mode restricted to the valid lane range, and resolves to (confirmed, lane).</summary>
		UniTask<(bool, int)> RequestLaneSelection(SubAction confirm, SubAction cancel, Action<int> update = null, Func<int, bool> constraint = null);
	
		/// <summary>Displays the vertical selection plane at the given timing and resolves to (confirmed, world point).</summary>
		UniTask<(bool, Vector2)> RequestVerticalSelection(SubAction confirm, SubAction cancel, int showGridAtTiming, Action<Vector2> update = null, Func<Vector2, bool> constraint = null);
	
		/// <summary>Recomputes the cursor world position and hit state immediately from the current mouse position.</summary>
		void ForceUpdateLaneCursor();
	}
	
}