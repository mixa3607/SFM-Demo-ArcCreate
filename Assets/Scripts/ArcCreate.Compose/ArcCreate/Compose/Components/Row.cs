using System.Runtime.CompilerServices;
using UnityEngine;

namespace ArcCreate.Compose.Components
{
	/// <summary>Abstract base for a pooled, virtualized list row owned by a Table&lt;T&gt;; each instance is bound to at most one datum of type T at a time.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	[RequireComponent(typeof(RectTransform))]
	public abstract class Row<T> : MonoBehaviour
	{
		/// <summary>Cached RectTransform component, resolved lazily on first access to RectTransform.</summary>
		private RectTransform rect;
	
		public RectTransform RectTransform
		{
			get
			{
				if (rect == null)
				{
					rect = GetComponent<RectTransform>();
				}
				return rect;
			}
		}
	
		/// <summary>The datum currently displayed by this row, or null when the row is unused.</summary>
		public T Reference
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			protected set;
		}
	
		/// <summary>The owning table that pools this row and drives its binding and highlight state.</summary>
		public Table<T> Table
		{
			[CompilerGenerated]
			get;
			[CompilerGenerated]
			set;
		}
	
		public abstract bool Highlighted { get; set; }
	
		/// <summary>Binds the row to the given datum and refreshes its displayed fields.</summary>
		public abstract void SetReference(T datum);
	
		/// <summary>Clears the bound datum and resets the row's visual fields for reuse by the pool.</summary>
		public abstract void RemoveReference();
	
		/// <summary>Enables or disables all editable controls of the row when it is bound to a visible datum.</summary>
		public abstract void SetInteractable(bool interactable);
	}
	
}