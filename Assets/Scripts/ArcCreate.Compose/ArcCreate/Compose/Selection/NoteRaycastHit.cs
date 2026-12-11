using ArcCreate.Gameplay.Data;
using UnityEngine;

namespace ArcCreate.Compose.Selection
{
	/// <summary>A single ray/note intersection produced by NoteRaycaster and consumed by SelectionService for cursor picking.</summary>
	public struct NoteRaycastHit
	{
		/// <summary>World-space intersection point; SelectionService uses its z to reject notes outside the visible depth range.</summary>
		public Vector3 HitPoint;
	
		/// <summary>Distance along the ray to the hit; SelectionService sorts ascending so the nearest note is picked first.</summary>
		public float HitDistance;
	
		/// <summary>The note whose collider triangles the ray intersected.</summary>
		public Note Note;
	}
	
}