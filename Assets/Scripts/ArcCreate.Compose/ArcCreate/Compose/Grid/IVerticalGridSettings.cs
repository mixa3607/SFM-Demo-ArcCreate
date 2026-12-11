using System.Collections.Generic;
using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Contract for the data a vertical grid slot exposes; implemented by the default grid and by Lua-scripted grids loaded via GridSettings.GetVerticalSettings.</summary>
	public interface IVerticalGridSettings
	{
		/// <summary>World-space rectangle the vertical grid's pointer interactions are restricted to.</summary>
		Rect ColliderArea { get; }
	
		/// <summary>Color used to tint the grid's background panel.</summary>
		Color PanelColor { get; }
	
		/// <summary>Maximum world-space distance within which a point is snapped onto a grid line.</summary>
		float SnapTolerance { get; }
	
		/// <summary>Horizontal spacing between adjacent grid lines, in arc-formula coordinates.</summary>
		float IncrementX { get; }
	
		/// <summary>Vertical spacing between adjacent grid lines, in arc-formula coordinates.</summary>
		float IncrementY { get; }
	
		List<Line> Lines { get; }
	
		/// <summary>Interactable grid regions, consumed alongside Lines when GridService loads a slot.</summary>
		List<Area> Areas { get; }
	}
	
}