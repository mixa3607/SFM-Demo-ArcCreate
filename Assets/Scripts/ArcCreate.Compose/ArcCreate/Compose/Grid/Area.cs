using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Describes a filled polygon panel drawn on the vertical grid by VerticalGrid.GenerateAreas.</summary>
	public struct Area
	{
		/// <summary>Fill color applied to the generated area mesh via a MaterialPropertyBlock.</summary>
		public Color Color;
	
		/// <summary>World-space polygon vertices (at least three, z = 0) produced by LuaVerticalGridSettings.DrawArea.</summary>
		public Vector3[] Points;
	}
	
}