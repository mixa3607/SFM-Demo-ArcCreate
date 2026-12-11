using UnityEngine;

namespace ArcCreate.Compose.Grid
{
	/// <summary>Line definition consumed by VerticalGrid, describing a grid segment and whether it acts as a snap target.</summary>
	public struct Line
	{
		public Vector2 Start;
	
		public Vector2 End;
	
		public Color Color;
	
		/// <summary>Whether this line is a snap target; VerticalGrid renders non-interactable lines as decorative only.</summary>
		public bool Interactable;
	}
	
}