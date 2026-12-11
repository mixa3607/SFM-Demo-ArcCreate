using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ArcCreate.Compose.Components
{
	/// <summary>Forwards uGUI drag events as screen-space pointer positions, consumed by Window to reposition its RectTransform.</summary>
	[Sfm.Reconstruction(Model = "opencode-go/deepseek-v4.1-flash#high", Run = "2026-12-11T18-41-46-932Z-c865a3a1", Notes = 0)]
	public class WindowDragHandler : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler
	{
		public event Action<Vector2> OnBeginDrag;
	
		public event Action<Vector2> OnDrag;
	
		void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
		{
			if (OnBeginDrag != null)
			{
				OnBeginDrag(eventData.position);
			}
		}
	
		void IDragHandler.OnDrag(PointerEventData eventData)
		{
			if (OnDrag != null)
			{
				OnDrag(eventData.position);
			}
		}
	}
	
}